using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
using Waher.Security.CallStack;

namespace Waher.Networking.XMPP.Contracts
{
	/// <summary>
	/// Recognizes when the object database reads sensitive properties, in order to save the objects containing them.
	/// </summary>
	internal static class DatabaseAccess
	{
		private static readonly Regex saveMethods = new Regex(@"^Waher[.]Persistence[.](Files[.]ObjectBTreeFile[+]<(SaveNewObject|UpdateObject)Locked>|MongoDB[.](MongoDBProvider[+]<(Insert|Update)>|Serialization[.]ObjectSerializer[+]<GetObjectId>))",
			RegexOptions.Compiled | RegexOptions.Singleline);

		/// <summary>
		/// Checks if a sensitive property is being read by the object database, in order to save the object. If the database had to
		/// wait before it could save the object, the code that asked for it is no longer available on the stack, and cannot be checked.
		///
		/// The database also calls code of others when it saves objects: Properties, lists and callback methods. The property must
		/// therefore be read directly by the serializer generated for the object, and nobody else can be on the stack.
		/// </summary>
		/// <returns>If the property is being read in order to save the object. If not, the caller has to be checked.</returns>
		internal static bool IsSavingObject()
		{
			Assembly Serializer = null;
			bool Saving = false;

			foreach (StackFrame StackFrame in new StackTrace(false).GetFrames())
			{
				FrameInformation Frame = new FrameInformation(StackFrame);

				if (Serializer is null)
				{
					if (Frame.Type == typeof(DatabaseAccess) ||
						Frame.Type == typeof(LegalIdentityState) ||
						Frame.Type == typeof(ContractSharedSecretState))
					{
						continue;
					}

					if (!Frame.Valid || !IsGeneratedSerializer(Frame))
						return false;

					Serializer = Frame.Assembly;
				}
				else if (Frame.Last || Frame.Assembly == typeof(object).Assembly || Frame.Assembly == Serializer)
					continue;
				else if (!Frame.Valid)
					return false;
				else if (saveMethods.IsMatch(Frame.TypeName))
					Saving = true;
				else if (!IsDatabase(Frame) && Frame.Assembly != typeof(DatabaseAccess).Assembly)
					return false;
			}

			return Saving;
		}

		private static bool IsGeneratedSerializer(FrameInformation Frame)
		{
			return (Frame.AssemblyName.StartsWith("WPSA.") ||		// Serializers generated for the file-based database.
				Frame.AssemblyName.StartsWith("WPMA.")) &&			// Serializers generated for MongoDB.
				string.IsNullOrEmpty(Frame.Assembly.Location);
		}

		private static bool IsDatabase(FrameInformation Frame)
		{
			return Frame.AssemblyName == "Waher.Persistence" ||
				Frame.AssemblyName.StartsWith("Waher.Persistence.") ||
				Frame.AssemblyName.StartsWith("Waher.Runtime.") ||
				Frame.AssemblyName.StartsWith("MongoDB.");			// Driver used by Waher.Persistence.MongoDB.
		}
	}
}
