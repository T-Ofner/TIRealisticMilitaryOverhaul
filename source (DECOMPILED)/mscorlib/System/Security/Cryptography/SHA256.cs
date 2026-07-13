using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000684 RID: 1668
	[ComVisible(true)]
	public abstract class SHA256 : HashAlgorithm
	{
		// Token: 0x060047A2 RID: 18338 RVA: 0x000FF9FC File Offset: 0x000FDBFC
		protected SHA256()
		{
			this.HashSizeValue = 256;
		}

		// Token: 0x060047A3 RID: 18339 RVA: 0x000FFA0F File Offset: 0x000FDC0F
		public new static SHA256 Create()
		{
			return SHA256.Create("System.Security.Cryptography.SHA256");
		}

		// Token: 0x060047A4 RID: 18340 RVA: 0x000FFA1B File Offset: 0x000FDC1B
		public new static SHA256 Create(string hashName)
		{
			return (SHA256)CryptoConfig.CreateFromName(hashName);
		}
	}
}
