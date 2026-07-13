using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000665 RID: 1637
	[ComVisible(true)]
	public class HMACSHA384 : HMAC
	{
		// Token: 0x06004677 RID: 18039 RVA: 0x000F8491 File Offset: 0x000F6691
		public HMACSHA384()
			: this(Utils.GenerateRandom(128))
		{
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x000F84A4 File Offset: 0x000F66A4
		[SecuritySafeCritical]
		public HMACSHA384(byte[] key)
		{
			this.m_hashName = "SHA384";
			this.m_hash1 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA384Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA384CryptoServiceProvider"));
			this.m_hash2 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA384Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA384CryptoServiceProvider"));
			this.HashSizeValue = 384;
			base.BlockSizeValue = this.BlockSize;
			base.InitializeKey(key);
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06004679 RID: 18041 RVA: 0x000F857D File Offset: 0x000F677D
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

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x0600467A RID: 18042 RVA: 0x000F858F File Offset: 0x000F678F
		// (set) Token: 0x0600467B RID: 18043 RVA: 0x000F8597 File Offset: 0x000F6797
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

		// Token: 0x04002446 RID: 9286
		private bool m_useLegacyBlockSize = Utils._ProduceLegacyHmacValues();
	}
}
