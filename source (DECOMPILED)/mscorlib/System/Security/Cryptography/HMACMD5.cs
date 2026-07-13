using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000660 RID: 1632
	[ComVisible(true)]
	public class HMACMD5 : HMAC
	{
		// Token: 0x06004668 RID: 18024 RVA: 0x000F8290 File Offset: 0x000F6490
		public HMACMD5()
			: this(Utils.GenerateRandom(64))
		{
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x000F829F File Offset: 0x000F649F
		public HMACMD5(byte[] key)
		{
			this.m_hashName = "MD5";
			this.m_hash1 = new MD5CryptoServiceProvider();
			this.m_hash2 = new MD5CryptoServiceProvider();
			this.HashSizeValue = 128;
			base.InitializeKey(key);
		}
	}
}
