using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000661 RID: 1633
	[ComVisible(true)]
	public class HMACRIPEMD160 : HMAC
	{
		// Token: 0x0600466A RID: 18026 RVA: 0x000F82DA File Offset: 0x000F64DA
		public HMACRIPEMD160()
			: this(Utils.GenerateRandom(64))
		{
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x000F82E9 File Offset: 0x000F64E9
		public HMACRIPEMD160(byte[] key)
		{
			this.m_hashName = "RIPEMD160";
			this.m_hash1 = new RIPEMD160Managed();
			this.m_hash2 = new RIPEMD160Managed();
			this.HashSizeValue = 160;
			base.InitializeKey(key);
		}
	}
}
