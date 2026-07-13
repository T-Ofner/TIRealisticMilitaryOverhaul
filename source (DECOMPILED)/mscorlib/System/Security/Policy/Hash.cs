using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Unity;

namespace System.Security.Policy
{
	// Token: 0x02000569 RID: 1385
	[ComVisible(true)]
	[Serializable]
	public sealed class Hash : EvidenceBase, ISerializable, IBuiltInEvidence
	{
		// Token: 0x06003E36 RID: 15926 RVA: 0x000DF19D File Offset: 0x000DD39D
		public Hash(Assembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			this.assembly = assembly;
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x000DF09F File Offset: 0x000DD29F
		internal Hash()
		{
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x000DF1C0 File Offset: 0x000DD3C0
		internal Hash(SerializationInfo info, StreamingContext context)
		{
			this.data = (byte[])info.GetValue("RawData", typeof(byte[]));
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06003E39 RID: 15929 RVA: 0x000DF1E8 File Offset: 0x000DD3E8
		public byte[] MD5
		{
			get
			{
				if (this._md5 != null)
				{
					return this._md5;
				}
				if (this.assembly == null && this._sha1 != null)
				{
					throw new SecurityException(Locale.GetText("No assembly data. This instance was initialized with an MSHA1 digest value."));
				}
				HashAlgorithm hashAlgorithm = global::System.Security.Cryptography.MD5.Create();
				this._md5 = this.GenerateHash(hashAlgorithm);
				return this._md5;
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06003E3A RID: 15930 RVA: 0x000DF244 File Offset: 0x000DD444
		public byte[] SHA1
		{
			get
			{
				if (this._sha1 != null)
				{
					return this._sha1;
				}
				if (this.assembly == null && this._md5 != null)
				{
					throw new SecurityException(Locale.GetText("No assembly data. This instance was initialized with an MD5 digest value."));
				}
				HashAlgorithm hashAlgorithm = global::System.Security.Cryptography.SHA1.Create();
				this._sha1 = this.GenerateHash(hashAlgorithm);
				return this._sha1;
			}
		}

		// Token: 0x06003E3B RID: 15931 RVA: 0x000DF29F File Offset: 0x000DD49F
		public byte[] GenerateHash(HashAlgorithm hashAlg)
		{
			if (hashAlg == null)
			{
				throw new ArgumentNullException("hashAlg");
			}
			return hashAlg.ComputeHash(this.GetData());
		}

		// Token: 0x06003E3C RID: 15932 RVA: 0x000DF2BB File Offset: 0x000DD4BB
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("RawData", this.GetData());
		}

		// Token: 0x06003E3D RID: 15933 RVA: 0x000DF2DC File Offset: 0x000DD4DC
		public override string ToString()
		{
			SecurityElement securityElement = new SecurityElement(base.GetType().FullName);
			securityElement.AddAttribute("version", "1");
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array = this.GetData();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("X2"));
			}
			securityElement.AddChild(new SecurityElement("RawData", stringBuilder.ToString()));
			return securityElement.ToString();
		}

		// Token: 0x06003E3E RID: 15934 RVA: 0x000DF35C File Offset: 0x000DD55C
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private byte[] GetData()
		{
			if (this.assembly == null && this.data == null)
			{
				throw new SecurityException(Locale.GetText("No assembly data."));
			}
			if (this.data == null)
			{
				FileStream fileStream = new FileStream(this.assembly.Location, FileMode.Open, FileAccess.Read);
				this.data = new byte[fileStream.Length];
				fileStream.Read(this.data, 0, (int)fileStream.Length);
			}
			return this.data;
		}

		// Token: 0x06003E3F RID: 15935 RVA: 0x000DF3D7 File Offset: 0x000DD5D7
		int IBuiltInEvidence.GetRequiredSize(bool verbose)
		{
			if (!verbose)
			{
				return 0;
			}
			return 5;
		}

		// Token: 0x06003E40 RID: 15936 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.InitFromBuffer(char[] buffer, int position)
		{
			return 0;
		}

		// Token: 0x06003E41 RID: 15937 RVA: 0x00015ED5 File Offset: 0x000140D5
		[MonoTODO("IBuiltInEvidence")]
		int IBuiltInEvidence.OutputToBuffer(char[] buffer, int position, bool verbose)
		{
			return 0;
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x000DF3DF File Offset: 0x000DD5DF
		public static Hash CreateMD5(byte[] md5)
		{
			if (md5 == null)
			{
				throw new ArgumentNullException("md5");
			}
			return new Hash
			{
				_md5 = md5
			};
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x000DF3FB File Offset: 0x000DD5FB
		public static Hash CreateSHA1(byte[] sha1)
		{
			if (sha1 == null)
			{
				throw new ArgumentNullException("sha1");
			}
			return new Hash
			{
				_sha1 = sha1
			};
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06003E44 RID: 15940 RVA: 0x00032521 File Offset: 0x00030721
		public byte[] SHA256
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06003E45 RID: 15941 RVA: 0x00032521 File Offset: 0x00030721
		public static Hash CreateSHA256(byte[] sha256)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x04001FDD RID: 8157
		private Assembly assembly;

		// Token: 0x04001FDE RID: 8158
		private byte[] data;

		// Token: 0x04001FDF RID: 8159
		internal byte[] _md5;

		// Token: 0x04001FE0 RID: 8160
		internal byte[] _sha1;
	}
}
