using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Mono.Cecil
{
	// Token: 0x020001CE RID: 462
	internal class AssemblyNameReference : IMetadataScope, IMetadataTokenProvider
	{
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0001BC5C File Offset: 0x00019E5C
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0001BC64 File Offset: 0x00019E64
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
				this.full_name = null;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0001BC74 File Offset: 0x00019E74
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0001BC7C File Offset: 0x00019E7C
		public string Culture
		{
			get
			{
				return this.culture;
			}
			set
			{
				this.culture = value;
				this.full_name = null;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0001BC8C File Offset: 0x00019E8C
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x0001BC94 File Offset: 0x00019E94
		public Version Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = Mixin.CheckVersion(value);
				this.full_name = null;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x0001BCA9 File Offset: 0x00019EA9
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x0001BCB1 File Offset: 0x00019EB1
		public AssemblyAttributes Attributes
		{
			get
			{
				return (AssemblyAttributes)this.attributes;
			}
			set
			{
				this.attributes = (uint)value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0001BCBA File Offset: 0x00019EBA
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x0001BCC8 File Offset: 0x00019EC8
		public bool HasPublicKey
		{
			get
			{
				return this.attributes.GetAttributes(1U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1U, value);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x0001BCDD File Offset: 0x00019EDD
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x0001BCEB File Offset: 0x00019EEB
		public bool IsSideBySideCompatible
		{
			get
			{
				return this.attributes.GetAttributes(0U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(0U, value);
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x0001BD00 File Offset: 0x00019F00
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x0001BD12 File Offset: 0x00019F12
		public bool IsRetargetable
		{
			get
			{
				return this.attributes.GetAttributes(256U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(256U, value);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x0001BD2B File Offset: 0x00019F2B
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x0001BD3D File Offset: 0x00019F3D
		public bool IsWindowsRuntime
		{
			get
			{
				return this.attributes.GetAttributes(512U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(512U, value);
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x0001BD56 File Offset: 0x00019F56
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x0001BD67 File Offset: 0x00019F67
		public byte[] PublicKey
		{
			get
			{
				return this.public_key ?? Empty<byte>.Array;
			}
			set
			{
				this.public_key = value;
				this.HasPublicKey = !this.public_key.IsNullOrEmpty<byte>();
				this.public_key_token = null;
				this.full_name = null;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x0001BD94 File Offset: 0x00019F94
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x0001BDF7 File Offset: 0x00019FF7
		public byte[] PublicKeyToken
		{
			get
			{
				if (this.public_key_token == null && !this.public_key.IsNullOrEmpty<byte>())
				{
					byte[] array = this.HashPublicKey();
					byte[] array2 = new byte[8];
					Array.Copy(array, array.Length - 8, array2, 0, 8);
					Array.Reverse(array2, 0, 8);
					Interlocked.CompareExchange<byte[]>(ref this.public_key_token, array2, null);
				}
				return this.public_key_token ?? Empty<byte>.Array;
			}
			set
			{
				this.public_key_token = value;
				this.full_name = null;
			}
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0001BE08 File Offset: 0x0001A008
		private byte[] HashPublicKey()
		{
			HashAlgorithm hashAlgorithm;
			if (this.hash_algorithm == AssemblyHashAlgorithm.MD5)
			{
				hashAlgorithm = MD5.Create();
			}
			else
			{
				hashAlgorithm = SHA1.Create();
			}
			byte[] array;
			using (hashAlgorithm)
			{
				array = hashAlgorithm.ComputeHash(this.public_key);
			}
			return array;
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual MetadataScopeType MetadataScopeType
		{
			get
			{
				return MetadataScopeType.AssemblyNameReference;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x0001BE5C File Offset: 0x0001A05C
		public string FullName
		{
			get
			{
				if (this.full_name != null)
				{
					return this.full_name;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.name);
				stringBuilder.Append(", ");
				stringBuilder.Append("Version=");
				stringBuilder.Append(this.version.ToString(4));
				stringBuilder.Append(", ");
				stringBuilder.Append("Culture=");
				stringBuilder.Append(string.IsNullOrEmpty(this.culture) ? "neutral" : this.culture);
				stringBuilder.Append(", ");
				stringBuilder.Append("PublicKeyToken=");
				byte[] publicKeyToken = this.PublicKeyToken;
				if (!publicKeyToken.IsNullOrEmpty<byte>() && publicKeyToken.Length != 0)
				{
					for (int i = 0; i < publicKeyToken.Length; i++)
					{
						stringBuilder.Append(publicKeyToken[i].ToString("x2"));
					}
				}
				else
				{
					stringBuilder.Append("null");
				}
				if (this.IsRetargetable)
				{
					stringBuilder.Append(", ");
					stringBuilder.Append("Retargetable=Yes");
				}
				Interlocked.CompareExchange<string>(ref this.full_name, stringBuilder.ToString(), null);
				return this.full_name;
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0001BF88 File Offset: 0x0001A188
		public static AssemblyNameReference Parse(string fullName)
		{
			if (fullName == null)
			{
				throw new ArgumentNullException("fullName");
			}
			if (fullName.Length == 0)
			{
				throw new ArgumentException("Name can not be empty");
			}
			AssemblyNameReference assemblyNameReference = new AssemblyNameReference();
			string[] array = fullName.Split(new char[] { ',' });
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (i == 0)
				{
					assemblyNameReference.Name = text;
				}
				else
				{
					string[] array2 = text.Split(new char[] { '=' });
					if (array2.Length != 2)
					{
						throw new ArgumentException("Malformed name");
					}
					string text2 = array2[0].ToLowerInvariant();
					if (!(text2 == "version"))
					{
						if (!(text2 == "culture"))
						{
							if (text2 == "publickeytoken")
							{
								string text3 = array2[1];
								if (!(text3 == "null"))
								{
									assemblyNameReference.PublicKeyToken = new byte[text3.Length / 2];
									for (int j = 0; j < assemblyNameReference.PublicKeyToken.Length; j++)
									{
										assemblyNameReference.PublicKeyToken[j] = byte.Parse(text3.Substring(j * 2, 2), NumberStyles.HexNumber);
									}
								}
							}
						}
						else
						{
							assemblyNameReference.Culture = ((array2[1] == "neutral") ? "" : array2[1]);
						}
					}
					else
					{
						assemblyNameReference.Version = new Version(array2[1]);
					}
				}
			}
			return assemblyNameReference;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x0001C0EF File Offset: 0x0001A2EF
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x0001C0F7 File Offset: 0x0001A2F7
		public AssemblyHashAlgorithm HashAlgorithm
		{
			get
			{
				return this.hash_algorithm;
			}
			set
			{
				this.hash_algorithm = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x0001C100 File Offset: 0x0001A300
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x0001C108 File Offset: 0x0001A308
		public virtual byte[] Hash
		{
			get
			{
				return this.hash;
			}
			set
			{
				this.hash = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x0001C111 File Offset: 0x0001A311
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x0001C119 File Offset: 0x0001A319
		public MetadataToken MetadataToken
		{
			get
			{
				return this.token;
			}
			set
			{
				this.token = value;
			}
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0001C122 File Offset: 0x0001A322
		internal AssemblyNameReference()
		{
			this.version = Mixin.ZeroVersion;
			this.token = new MetadataToken(TokenType.AssemblyRef);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0001C145 File Offset: 0x0001A345
		public AssemblyNameReference(string name, Version version)
		{
			Mixin.CheckName(name);
			this.name = name;
			this.version = Mixin.CheckVersion(version);
			this.hash_algorithm = AssemblyHashAlgorithm.None;
			this.token = new MetadataToken(TokenType.AssemblyRef);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0001C17D File Offset: 0x0001A37D
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x0400029E RID: 670
		private string name;

		// Token: 0x0400029F RID: 671
		private string culture;

		// Token: 0x040002A0 RID: 672
		private Version version;

		// Token: 0x040002A1 RID: 673
		private uint attributes;

		// Token: 0x040002A2 RID: 674
		private byte[] public_key;

		// Token: 0x040002A3 RID: 675
		private byte[] public_key_token;

		// Token: 0x040002A4 RID: 676
		private AssemblyHashAlgorithm hash_algorithm;

		// Token: 0x040002A5 RID: 677
		private byte[] hash;

		// Token: 0x040002A6 RID: 678
		internal MetadataToken token;

		// Token: 0x040002A7 RID: 679
		private string full_name;
	}
}
