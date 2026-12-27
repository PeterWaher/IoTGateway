using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Threading;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Makes the libraries of the installer available, before any other code is executed. Most of them are stored in one compressed file, and
	/// are loaded when they are needed. See Setup.targets.
	/// </summary>
	internal static class ModuleInitializer
	{
		private const string librariesFileName = "Libraries.zip";
		private const string nativeFolderName = "Native/";
		private const uint LOAD_LIBRARY_SEARCH_SYSTEM32 = 0x800;
		private const uint MB_ICONERROR = 0x10;

		/// <summary>
		/// Native libraries used by WPF. A library has to be loaded before the libraries that use it.
		/// </summary>
		private static readonly string[] nativeLibraries =
		[
			"ijwhost.dll",
			"vcruntime140_cor3.dll",
			"D3DCompiler_47_cor3.dll",
			"PresentationNative_cor3.dll",
			"wpfgfx_cor3.dll",
			"PenImc_cor3.dll"
		];

		private static readonly Dictionary<string, Assembly?> assemblies = new(StringComparer.OrdinalIgnoreCase);
		private static readonly List<FileStream> lockedFiles = [];

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr LoadLibraryEx(string FileName, IntPtr File, uint Flags);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern int MessageBox(IntPtr Window, string Text, string Caption, uint Type);

		/// <summary>
		/// Called by the runtime, before any other code is executed. Only libraries that are part of the .NET runtime itself can be used in this
		/// method, as .NET looks for the libraries before it executes the method.
		/// </summary>
		[ModuleInitializer]
		internal static void Initialize()
		{
			AssemblyLoadContext.Default.Resolving += LoadAssembly;

			try
			{
				LoadNativeLibraries();
			}
			catch (Exception ex)
			{
				string Message = "The installer could not be opened. Make sure the folder for temporary files can be used, and try again.\r\n\r\n" + ex.Message;

				if (Environment.GetCommandLineArgs().Length > 1)
					Console.Error.WriteLine(Message);
				else
					MessageBox(IntPtr.Zero, Message, "Setup", MB_ICONERROR);

				Environment.Exit(1);
			}
		}

		private static ZipArchive? OpenLibraries()
		{
			Stream? File = EmbeddedFiles.Open(librariesFileName);
			return File is null ? null : new ZipArchive(File, ZipArchiveMode.Read);
		}

		private static MemoryStream Read(ZipArchiveEntry Entry)
		{
			MemoryStream Result = new((int)Entry.Length);

			using Stream Content = Entry.Open();
			Content.CopyTo(Result);
			Result.Position = 0;

			return Result;
		}

		/// <summary>
		/// Loads an assembly from the compressed file, if .NET does not find it.
		/// </summary>
		/// <param name="Context">Context the assembly is loaded into.</param>
		/// <param name="Name">Name of the assembly.</param>
		/// <returns>Assembly, or null if it is not part of the installer.</returns>
		private static Assembly? LoadAssembly(AssemblyLoadContext Context, AssemblyName Name)
		{
			string FileName = Name.Name + ".dll";

			lock (assemblies)
			{
				if (!assemblies.TryGetValue(FileName, out Assembly? Result))
				{
					using ZipArchive? Libraries = OpenLibraries();

					if (Libraries?.GetEntry(FileName) is ZipArchiveEntry Entry)
					{
						using MemoryStream Content = Read(Entry);
						Result = Context.LoadFromStream(Content);
					}
					else if (Libraries?.GetEntry(nativeFolderName + FileName) is ZipArchiveEntry MixedEntry)
						Result = Context.LoadFromAssemblyPath(Extract(MixedEntry));		// Contains both managed and native code.

					assemblies[FileName] = Result;
				}

				return Result;
			}
		}

		/// <summary>
		/// Loads the native libraries used by WPF.
		/// </summary>
		private static void LoadNativeLibraries()
		{
			using ZipArchive? Libraries = OpenLibraries();
			if (Libraries is null)
				return;		// The code is executed by the designer of Visual Studio.

			foreach (string FileName in nativeLibraries)
			{
				ZipArchiveEntry? Entry = Libraries.GetEntry(nativeFolderName + FileName);
				if (Entry is null)
					continue;		// Not used by this version of .NET.

				if (LoadLibraryEx(Extract(Entry), IntPtr.Zero, LOAD_LIBRARY_SEARCH_SYSTEM32) == IntPtr.Zero)
					throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}

		/// <summary>
		/// Extracts a library containing native code to a folder for temporary files, as Windows can only load such a library from a file. All
		/// installers using the same version of .NET share the files.
		/// </summary>
		/// <param name="Entry">Library in the compressed file.</param>
		/// <returns>Full path of the library.</returns>
		private static string Extract(ZipArchiveEntry Entry)
		{
			string Folder = Path.Combine(Path.GetTempPath(), "Waher.Setup", Environment.Version.ToString());
			string FileName = Path.Combine(Folder, Entry.Name);

			Directory.CreateDirectory(Folder);

			using MemoryStream Content = Read(Entry);
			lockedFiles.Add(OpenOrCreate(FileName, Content.GetBuffer().AsSpan(0, (int)Content.Length)));

			return FileName;
		}

		/// <summary>
		/// Opens a file, and creates it if this has not been done before. The installer may have administrator privileges, and other programs may
		/// have access to the folder. For this reason, the contents of the file is always checked, and the file is locked as long as the
		/// installer is open.
		/// </summary>
		/// <param name="FileName">Full path of the file.</param>
		/// <param name="Content">Contents of the file.</param>
		/// <returns>File that is open, and cannot be changed by others.</returns>
		private static FileStream OpenOrCreate(string FileName, ReadOnlySpan<byte> Content)
		{
			for (int Attempt = 1; ; Attempt++)
			{
				try
				{
					if (File.Exists(FileName))
					{
						FileStream Result = File.OpenRead(FileName);

						if (HasContent(Result, Content))
							return Result;

						Result.Dispose();
					}

					using FileStream Output = File.Create(FileName);
					Output.Write(Content);
				}
				catch (IOException) when (Attempt < 50)
				{
					Thread.Sleep(100);		// Another installer, opened at the same time, is extracting the file.
				}
			}
		}

		private static bool HasContent(FileStream File, ReadOnlySpan<byte> Content)
		{
			if (File.Length != Content.Length)
				return false;

			byte[] Existing = new byte[Content.Length];
			File.ReadExactly(Existing);

			return Content.SequenceEqual(Existing);
		}
	}
}
