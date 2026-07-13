using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000679 RID: 1657
	[ComVisible(true)]
	public abstract class RIPEMD160 : HashAlgorithm
	{
		// Token: 0x0600471A RID: 18202 RVA: 0x000FB83A File Offset: 0x000F9A3A
		protected RIPEMD160()
		{
			this.HashSizeValue = 160;
		}

		// Token: 0x0600471B RID: 18203 RVA: 0x000FB84D File Offset: 0x000F9A4D
		public new static RIPEMD160 Create()
		{
			return RIPEMD160.Create("System.Security.Cryptography.RIPEMD160");
		}

		// Token: 0x0600471C RID: 18204 RVA: 0x000FB859 File Offset: 0x000F9A59
		public new static RIPEMD160 Create(string hashName)
		{
			return (RIPEMD160)CryptoConfig.CreateFromName(hashName);
		}
	}
}
