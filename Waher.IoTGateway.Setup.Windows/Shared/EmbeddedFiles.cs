using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Gives access to the files stored as resources in the executable file of the installer, such as the packages to install. See
	/// Setup.targets.
	/// </summary>
	public static class EmbeddedFiles
	{
		private const int RT_RCDATA = 10;

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		private static extern IntPtr FindResource(IntPtr Module, string Name, IntPtr Type);

		[DllImport("kernel32.dll")]
		private static extern IntPtr LoadResource(IntPtr Module, IntPtr Resource);

		[DllImport("kernel32.dll")]
		private static extern IntPtr LockResource(IntPtr LoadedResource);

		[DllImport("kernel32.dll")]
		private static extern uint SizeofResource(IntPtr Module, IntPtr Resource);

		/// <summary>
		/// Opens a file.
		/// </summary>
		/// <param name="FileName">Name of the file.</param>
		/// <returns>Contents of the file, or null if there is no such file.</returns>
		public static Stream? Open(string FileName)
		{
			IntPtr Resource = FindResource(IntPtr.Zero, FileName, new IntPtr(RT_RCDATA));
			if (Resource == IntPtr.Zero)
				return null;

			uint Size = SizeofResource(IntPtr.Zero, Resource);
			IntPtr Data = LockResource(LoadResource(IntPtr.Zero, Resource));
			if (Data == IntPtr.Zero)
				return null;

			return new UnmanagedMemoryStream(new ResourceBuffer(Data, Size), 0, Size, FileAccess.Read);
		}

		/// <summary>
		/// Memory containing a resource. It is part of the executable file, and is available as long as the process exists.
		/// </summary>
		private class ResourceBuffer : SafeBuffer
		{
			public ResourceBuffer(IntPtr Data, uint Size)
				: base(false)
			{
				this.SetHandle(Data);
				this.Initialize(Size);
			}

			protected override bool ReleaseHandle()
			{
				return true;
			}
		}
	}
}
