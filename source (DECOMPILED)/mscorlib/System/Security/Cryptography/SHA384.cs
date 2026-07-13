using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000686 RID: 1670
	[ComVisible(true)]
	public abstract class SHA384 : HashAlgorithm
	{
		// Token: 0x060047B6 RID: 18358 RVA: 0x0010015E File Offset: 0x000FE35E
		protected SHA384()
		{
			this.HashSizeValue = 384;
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x00100171 File Offset: 0x000FE371
		public new static SHA384 Create()
		{
			return SHA384.Create("System.Security.Cryptography.SHA384");
		}

		// Token: 0x060047B8 RID: 18360 RVA: 0x0010017D File Offset: 0x000FE37D
		public new static SHA384 Create(string hashName)
		{
			return (SHA384)CryptoConfig.CreateFromName(hashName);
		}
	}
}
