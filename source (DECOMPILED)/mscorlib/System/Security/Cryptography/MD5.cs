using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200066E RID: 1646
	[ComVisible(true)]
	public abstract class MD5 : HashAlgorithm
	{
		// Token: 0x060046B3 RID: 18099 RVA: 0x00017949 File Offset: 0x00015B49
		protected MD5()
		{
			this.HashSizeValue = 128;
		}

		// Token: 0x060046B4 RID: 18100 RVA: 0x000F8C2C File Offset: 0x000F6E2C
		public new static MD5 Create()
		{
			return MD5.Create("System.Security.Cryptography.MD5");
		}

		// Token: 0x060046B5 RID: 18101 RVA: 0x000F8C38 File Offset: 0x000F6E38
		public new static MD5 Create(string algName)
		{
			return (MD5)CryptoConfig.CreateFromName(algName);
		}
	}
}
