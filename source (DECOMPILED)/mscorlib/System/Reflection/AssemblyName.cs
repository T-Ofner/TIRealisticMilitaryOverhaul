using System;
using System.Configuration.Assemblies;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Mono;
using Mono.Security;
using Mono.Security.Cryptography;

namespace System.Reflection
{
	// Token: 0x0200030E RID: 782
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_AssemblyName))]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class AssemblyName : ICloneable, ISerializable, IDeserializationCallback, _AssemblyName
	{
		// Token: 0x06002212 RID: 8722 RVA: 0x0008083F File Offset: 0x0007EA3F
		public AssemblyName()
		{
			this.versioncompat = AssemblyVersionCompatibility.SameMachine;
		}

		// Token: 0x06002213 RID: 8723
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool ParseAssemblyName(IntPtr name, out MonoAssemblyName aname, out bool is_version_definited, out bool is_token_defined);

		// Token: 0x06002214 RID: 8724 RVA: 0x00080850 File Offset: 0x0007EA50
		public unsafe AssemblyName(string assemblyName)
		{
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			if (assemblyName.Length < 1)
			{
				throw new ArgumentException("assemblyName cannot have zero length.");
			}
			using (SafeStringMarshal safeStringMarshal = RuntimeMarshal.MarshalString(assemblyName))
			{
				MonoAssemblyName monoAssemblyName;
				bool flag;
				bool flag2;
				if (!AssemblyName.ParseAssemblyName(safeStringMarshal.Value, out monoAssemblyName, out flag, out flag2))
				{
					throw new FileLoadException("The assembly name is invalid.");
				}
				try
				{
					this.FillName(&monoAssemblyName, null, flag, false, flag2, false);
				}
				finally
				{
					RuntimeMarshal.FreeAssemblyName(ref monoAssemblyName, false);
				}
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06002215 RID: 8725 RVA: 0x000808F0 File Offset: 0x0007EAF0
		// (set) Token: 0x06002216 RID: 8726 RVA: 0x000808F8 File Offset: 0x0007EAF8
		[MonoLimitation("Not used, as the values are too limited;  Mono supports more")]
		public ProcessorArchitecture ProcessorArchitecture
		{
			get
			{
				return this.processor_architecture;
			}
			set
			{
				this.processor_architecture = value;
			}
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x00080904 File Offset: 0x0007EB04
		internal AssemblyName(SerializationInfo si, StreamingContext sc)
		{
			this.name = si.GetString("_Name");
			this.codebase = si.GetString("_CodeBase");
			this.version = (Version)si.GetValue("_Version", typeof(Version));
			this.publicKey = (byte[])si.GetValue("_PublicKey", typeof(byte[]));
			this.keyToken = (byte[])si.GetValue("_PublicKeyToken", typeof(byte[]));
			this.hashalg = (AssemblyHashAlgorithm)si.GetValue("_HashAlgorithm", typeof(AssemblyHashAlgorithm));
			this.keypair = (StrongNameKeyPair)si.GetValue("_StrongNameKeyPair", typeof(StrongNameKeyPair));
			this.versioncompat = (AssemblyVersionCompatibility)si.GetValue("_VersionCompatibility", typeof(AssemblyVersionCompatibility));
			this.flags = (AssemblyNameFlags)si.GetValue("_Flags", typeof(AssemblyNameFlags));
			int @int = si.GetInt32("_CultureInfo");
			if (@int != -1)
			{
				this.cultureinfo = new CultureInfo(@int);
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x00080A35 File Offset: 0x0007EC35
		// (set) Token: 0x06002219 RID: 8729 RVA: 0x00080A3D File Offset: 0x0007EC3D
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x00080A46 File Offset: 0x0007EC46
		// (set) Token: 0x0600221B RID: 8731 RVA: 0x00080A4E File Offset: 0x0007EC4E
		public string CodeBase
		{
			get
			{
				return this.codebase;
			}
			set
			{
				this.codebase = value;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x00080A57 File Offset: 0x0007EC57
		public string EscapedCodeBase
		{
			get
			{
				if (this.codebase == null)
				{
					return null;
				}
				return Uri.EscapeString(this.codebase, false, true, true);
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x00080A71 File Offset: 0x0007EC71
		// (set) Token: 0x0600221E RID: 8734 RVA: 0x00080A79 File Offset: 0x0007EC79
		public CultureInfo CultureInfo
		{
			get
			{
				return this.cultureinfo;
			}
			set
			{
				this.cultureinfo = value;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x00080A82 File Offset: 0x0007EC82
		// (set) Token: 0x06002220 RID: 8736 RVA: 0x00080A8A File Offset: 0x0007EC8A
		public AssemblyNameFlags Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x00080A94 File Offset: 0x0007EC94
		public string FullName
		{
			get
			{
				if (this.name == null)
				{
					return string.Empty;
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (char.IsWhiteSpace(this.name[0]))
				{
					stringBuilder.Append("\"" + this.name + "\"");
				}
				else
				{
					stringBuilder.Append(this.name);
				}
				if (this.Version != null)
				{
					stringBuilder.Append(", Version=");
					stringBuilder.Append(this.Version.ToString());
				}
				if (this.cultureinfo != null)
				{
					stringBuilder.Append(", Culture=");
					if (this.cultureinfo.LCID == CultureInfo.InvariantCulture.LCID)
					{
						stringBuilder.Append("neutral");
					}
					else
					{
						stringBuilder.Append(this.cultureinfo.Name);
					}
				}
				byte[] array = this.InternalGetPublicKeyToken();
				if (array != null)
				{
					if (array.Length == 0)
					{
						stringBuilder.Append(", PublicKeyToken=null");
					}
					else
					{
						stringBuilder.Append(", PublicKeyToken=");
						for (int i = 0; i < array.Length; i++)
						{
							stringBuilder.Append(array[i].ToString("x2"));
						}
					}
				}
				if ((this.Flags & AssemblyNameFlags.Retargetable) != AssemblyNameFlags.None)
				{
					stringBuilder.Append(", Retargetable=Yes");
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x00080BD8 File Offset: 0x0007EDD8
		// (set) Token: 0x06002223 RID: 8739 RVA: 0x00080BE0 File Offset: 0x0007EDE0
		public AssemblyHashAlgorithm HashAlgorithm
		{
			get
			{
				return this.hashalg;
			}
			set
			{
				this.hashalg = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x00080BE9 File Offset: 0x0007EDE9
		// (set) Token: 0x06002225 RID: 8741 RVA: 0x00080BF1 File Offset: 0x0007EDF1
		public StrongNameKeyPair KeyPair
		{
			get
			{
				return this.keypair;
			}
			set
			{
				this.keypair = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06002226 RID: 8742 RVA: 0x00080BFA File Offset: 0x0007EDFA
		// (set) Token: 0x06002227 RID: 8743 RVA: 0x00080C04 File Offset: 0x0007EE04
		public Version Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
				if (value == null)
				{
					this.major = (this.minor = (this.build = (this.revision = 0)));
					return;
				}
				this.major = value.Major;
				this.minor = value.Minor;
				this.build = value.Build;
				this.revision = value.Revision;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06002228 RID: 8744 RVA: 0x00080C74 File Offset: 0x0007EE74
		// (set) Token: 0x06002229 RID: 8745 RVA: 0x00080C7C File Offset: 0x0007EE7C
		public AssemblyVersionCompatibility VersionCompatibility
		{
			get
			{
				return this.versioncompat;
			}
			set
			{
				this.versioncompat = value;
			}
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x00080C88 File Offset: 0x0007EE88
		public override string ToString()
		{
			string fullName = this.FullName;
			if (fullName == null)
			{
				return base.ToString();
			}
			return fullName;
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x00080CA7 File Offset: 0x0007EEA7
		public byte[] GetPublicKey()
		{
			return this.publicKey;
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x00080CB0 File Offset: 0x0007EEB0
		public byte[] GetPublicKeyToken()
		{
			if (this.keyToken != null)
			{
				return this.keyToken;
			}
			if (this.publicKey == null)
			{
				return null;
			}
			if (this.publicKey.Length == 0)
			{
				return EmptyArray<byte>.Value;
			}
			if (!this.IsPublicKeyValid)
			{
				throw new SecurityException("The public key is not valid.");
			}
			this.keyToken = this.ComputePublicKeyToken();
			return this.keyToken;
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x00080D0C File Offset: 0x0007EF0C
		private bool IsPublicKeyValid
		{
			get
			{
				if (this.publicKey.Length == 16)
				{
					int i = 0;
					int num = 0;
					while (i < this.publicKey.Length)
					{
						num += (int)this.publicKey[i++];
					}
					if (num == 4)
					{
						return true;
					}
				}
				byte b = this.publicKey[0];
				if (b != 0)
				{
					if (b != 6)
					{
						if (b != 7)
						{
							return false;
						}
						return false;
					}
				}
				else
				{
					if (this.publicKey.Length <= 12 || this.publicKey[12] != 6)
					{
						return false;
					}
					try
					{
						CryptoConvert.FromCapiPublicKeyBlob(this.publicKey, 12);
						return true;
					}
					catch (CryptographicException)
					{
						return false;
					}
				}
				try
				{
					CryptoConvert.FromCapiPublicKeyBlob(this.publicKey);
					return true;
				}
				catch (CryptographicException)
				{
				}
				return false;
			}
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x00080DC4 File Offset: 0x0007EFC4
		private byte[] InternalGetPublicKeyToken()
		{
			if (this.keyToken != null)
			{
				return this.keyToken;
			}
			if (this.publicKey == null)
			{
				return null;
			}
			if (this.publicKey.Length == 0)
			{
				return EmptyArray<byte>.Value;
			}
			if (!this.IsPublicKeyValid)
			{
				throw new SecurityException("The public key is not valid.");
			}
			return this.ComputePublicKeyToken();
		}

		// Token: 0x0600222F RID: 8751
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void get_public_token(byte* token, byte* pubkey, int len);

		// Token: 0x06002230 RID: 8752 RVA: 0x00080E14 File Offset: 0x0007F014
		private unsafe byte[] ComputePublicKeyToken()
		{
			byte[] array2;
			byte[] array = (array2 = new byte[8]);
			byte* ptr;
			if (array == null || array2.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array2[0];
			}
			byte[] array3;
			byte* ptr2;
			if ((array3 = this.publicKey) == null || array3.Length == 0)
			{
				ptr2 = null;
			}
			else
			{
				ptr2 = &array3[0];
			}
			AssemblyName.get_public_token(ptr, ptr2, this.publicKey.Length);
			array3 = null;
			array2 = null;
			return array;
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x00080E6F File Offset: 0x0007F06F
		public static bool ReferenceMatchesDefinition(AssemblyName reference, AssemblyName definition)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			if (definition == null)
			{
				throw new ArgumentNullException("definition");
			}
			return string.Equals(reference.Name, definition.Name, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x00080E9F File Offset: 0x0007F09F
		public void SetPublicKey(byte[] publicKey)
		{
			if (publicKey == null)
			{
				this.flags ^= AssemblyNameFlags.PublicKey;
			}
			else
			{
				this.flags |= AssemblyNameFlags.PublicKey;
			}
			this.publicKey = publicKey;
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x00080EC9 File Offset: 0x0007F0C9
		public void SetPublicKeyToken(byte[] publicKeyToken)
		{
			this.keyToken = publicKeyToken;
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x00080ED4 File Offset: 0x0007F0D4
		[SecurityCritical]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("_Name", this.name);
			info.AddValue("_PublicKey", this.publicKey);
			info.AddValue("_PublicKeyToken", this.keyToken);
			info.AddValue("_CultureInfo", (this.cultureinfo != null) ? this.cultureinfo.LCID : (-1));
			info.AddValue("_CodeBase", this.codebase);
			info.AddValue("_Version", this.Version);
			info.AddValue("_HashAlgorithm", this.hashalg);
			info.AddValue("_HashAlgorithmForControl", AssemblyHashAlgorithm.None);
			info.AddValue("_StrongNameKeyPair", this.keypair);
			info.AddValue("_VersionCompatibility", this.versioncompat);
			info.AddValue("_Flags", this.flags);
			info.AddValue("_HashForControl", null);
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x00080FD8 File Offset: 0x0007F1D8
		public object Clone()
		{
			return new AssemblyName
			{
				name = this.name,
				codebase = this.codebase,
				major = this.major,
				minor = this.minor,
				build = this.build,
				revision = this.revision,
				version = this.version,
				cultureinfo = this.cultureinfo,
				flags = this.flags,
				hashalg = this.hashalg,
				keypair = this.keypair,
				publicKey = this.publicKey,
				keyToken = this.keyToken,
				versioncompat = this.versioncompat,
				processor_architecture = this.processor_architecture
			};
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x0008109E File Offset: 0x0007F29E
		public void OnDeserialization(object sender)
		{
			this.Version = this.version;
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x000810AC File Offset: 0x0007F2AC
		public unsafe static AssemblyName GetAssemblyName(string assemblyFile)
		{
			if (assemblyFile == null)
			{
				throw new ArgumentNullException("assemblyFile");
			}
			AssemblyName assemblyName = new AssemblyName();
			MonoAssemblyName monoAssemblyName;
			string text;
			Assembly.InternalGetAssemblyName(Path.GetFullPath(assemblyFile), out monoAssemblyName, out text);
			try
			{
				assemblyName.FillName(&monoAssemblyName, text, true, false, true, false);
			}
			finally
			{
				RuntimeMarshal.FreeAssemblyName(ref monoAssemblyName, false);
			}
			return assemblyName;
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x0002126B File Offset: 0x0001F46B
		void _AssemblyName.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x0002126B File Offset: 0x0001F46B
		void _AssemblyName.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x0002126B File Offset: 0x0001F46B
		void _AssemblyName.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x0002126B File Offset: 0x0001F46B
		void _AssemblyName.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600223C RID: 8764 RVA: 0x00081108 File Offset: 0x0007F308
		// (set) Token: 0x0600223D RID: 8765 RVA: 0x0002126B File Offset: 0x0001F46B
		public string CultureName
		{
			get
			{
				if (this.cultureinfo != null)
				{
					return this.cultureinfo.Name;
				}
				return null;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x0600223E RID: 8766 RVA: 0x0008111F File Offset: 0x0007F31F
		// (set) Token: 0x0600223F RID: 8767 RVA: 0x00081127 File Offset: 0x0007F327
		[ComVisible(false)]
		public AssemblyContentType ContentType
		{
			get
			{
				return this.contentType;
			}
			set
			{
				this.contentType = value;
			}
		}

		// Token: 0x06002240 RID: 8768
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern MonoAssemblyName* GetNativeName(IntPtr assembly_ptr);

		// Token: 0x06002241 RID: 8769 RVA: 0x00081130 File Offset: 0x0007F330
		internal unsafe void FillName(MonoAssemblyName* native, string codeBase, bool addVersion, bool addPublickey, bool defaultToken, bool assemblyRef)
		{
			this.name = RuntimeMarshal.PtrToUtf8String(native->name);
			this.major = (int)native->major;
			this.minor = (int)native->minor;
			this.build = (int)native->build;
			this.revision = (int)native->revision;
			this.flags = (AssemblyNameFlags)native->flags;
			this.hashalg = (AssemblyHashAlgorithm)native->hash_alg;
			this.versioncompat = AssemblyVersionCompatibility.SameMachine;
			this.processor_architecture = (ProcessorArchitecture)native->arch;
			if (addVersion)
			{
				this.version = new Version(this.major, this.minor, this.build, this.revision);
			}
			this.codebase = codeBase;
			if (native->culture != IntPtr.Zero)
			{
				this.cultureinfo = CultureInfo.CreateCulture(RuntimeMarshal.PtrToUtf8String(native->culture), assemblyRef);
			}
			if (native->public_key != IntPtr.Zero)
			{
				this.publicKey = RuntimeMarshal.DecodeBlobArray(native->public_key);
				this.flags |= AssemblyNameFlags.PublicKey;
			}
			else if (addPublickey)
			{
				this.publicKey = EmptyArray<byte>.Value;
				this.flags |= AssemblyNameFlags.PublicKey;
			}
			if (*(&native->public_key_token.FixedElementField) != 0)
			{
				byte[] array = new byte[8];
				int i = 0;
				int num = 0;
				while (i < 8)
				{
					array[i] = (byte)(RuntimeMarshal.AsciHexDigitValue((int)(&native->public_key_token.FixedElementField)[num++]) << 4);
					byte[] array2 = array;
					int num2 = i;
					array2[num2] |= (byte)RuntimeMarshal.AsciHexDigitValue((int)(&native->public_key_token.FixedElementField)[num++]);
					i++;
				}
				this.keyToken = array;
				return;
			}
			if (defaultToken)
			{
				this.keyToken = EmptyArray<byte>.Value;
			}
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x000812D0 File Offset: 0x0007F4D0
		internal unsafe static AssemblyName Create(Assembly assembly, bool fillCodebase)
		{
			AssemblyName assemblyName = new AssemblyName();
			MonoAssemblyName* nativeName = AssemblyName.GetNativeName(assembly._mono_assembly);
			assemblyName.FillName(nativeName, fillCodebase ? assembly.CodeBase : null, true, true, true, false);
			return assemblyName;
		}

		// Token: 0x040012FA RID: 4858
		private string name;

		// Token: 0x040012FB RID: 4859
		private string codebase;

		// Token: 0x040012FC RID: 4860
		private int major;

		// Token: 0x040012FD RID: 4861
		private int minor;

		// Token: 0x040012FE RID: 4862
		private int build;

		// Token: 0x040012FF RID: 4863
		private int revision;

		// Token: 0x04001300 RID: 4864
		private CultureInfo cultureinfo;

		// Token: 0x04001301 RID: 4865
		private AssemblyNameFlags flags;

		// Token: 0x04001302 RID: 4866
		private AssemblyHashAlgorithm hashalg;

		// Token: 0x04001303 RID: 4867
		private StrongNameKeyPair keypair;

		// Token: 0x04001304 RID: 4868
		private byte[] publicKey;

		// Token: 0x04001305 RID: 4869
		private byte[] keyToken;

		// Token: 0x04001306 RID: 4870
		private AssemblyVersionCompatibility versioncompat;

		// Token: 0x04001307 RID: 4871
		private Version version;

		// Token: 0x04001308 RID: 4872
		private ProcessorArchitecture processor_architecture;

		// Token: 0x04001309 RID: 4873
		private AssemblyContentType contentType;
	}
}
