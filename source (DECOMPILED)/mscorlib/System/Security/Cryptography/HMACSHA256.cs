using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000663 RID: 1635
	[ComVisible(true)]
	public class HMACSHA256 : HMAC
	{
		// Token: 0x0600466F RID: 18031 RVA: 0x000F83A1 File Offset: 0x000F65A1
		public HMACSHA256()
			: this(Utils.GenerateRandom(64))
		{
		}

		// Token: 0x06004670 RID: 18032 RVA: 0x000F83B0 File Offset: 0x000F65B0
		public HMACSHA256(byte[] key)
		{
			this.m_hashName = "SHA256";
			this.m_hash1 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA256Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA256CryptoServiceProvider"));
			this.m_hash2 = HMAC.GetHashAlgorithmWithFipsFallback(() => new SHA256Managed(), () => HashAlgorithm.Create("System.Security.Cryptography.SHA256CryptoServiceProvider"));
			this.HashSizeValue = 256;
			base.InitializeKey(key);
		}
	}
}
