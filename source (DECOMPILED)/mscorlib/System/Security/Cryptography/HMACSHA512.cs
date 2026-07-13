using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000667 RID: 1639
	[ComVisible(true)]
	public class HMACSHA512 : HMAC
	{
		// Token: 0x06004682 RID: 18050 RVA: 0x000F85D7 File Offset: 0x000F67D7
		public HMACSHA512()
			: this(Utils.GenerateRandom(128))
		{
		}

		// Token: 0x06004683 RID: 18051 RVA: 0x000F85EC File Offset: 0x000F67EC
		[SecuritySafeCritical]
		public HMACSHA512(byte[] key)
		{
			this.m_hashName = "SHA512";
			this.m_hash1 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA512Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA512CryptoServiceProvider"));
			this.m_hash2 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA512Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA512CryptoServiceProvider"));
			this.HashSizeValue = 512;
			base.BlockSizeValue = this.BlockSize;
			base.InitializeKey(key);
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06004684 RID: 18052 RVA: 0x000F86C5 File Offset: 0x000F68C5
		private int BlockSize
		{
			get
			{
				if (!this.m_useLegacyBlockSize)
				{
					return 128;
				}
				return 64;
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06004685 RID: 18053 RVA: 0x000F86D7 File Offset: 0x000F68D7
		// (set) Token: 0x06004686 RID: 18054 RVA: 0x000F86DF File Offset: 0x000F68DF
		public bool ProduceLegacyHmacValues
		{
			get
			{
				return this.m_useLegacyBlockSize;
			}
			set
			{
				this.m_useLegacyBlockSize = value;
				base.BlockSizeValue = this.BlockSize;
				base.InitializeKey(this.KeyValue);
			}
		}

		// Token: 0x0400244C RID: 9292
		private bool m_useLegacyBlockSize = Utils._ProduceLegacyHmacValues();
	}
}
