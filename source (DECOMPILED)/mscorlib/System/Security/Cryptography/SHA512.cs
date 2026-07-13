using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000688 RID: 1672
	[ComVisible(true)]
	public abstract class SHA512 : HashAlgorithm
	{
		// Token: 0x060047CA RID: 18378 RVA: 0x001008F6 File Offset: 0x000FEAF6
		protected SHA512()
		{
			this.HashSizeValue = 512;
		}

		// Token: 0x060047CB RID: 18379 RVA: 0x00100909 File Offset: 0x000FEB09
		public new static SHA512 Create()
		{
			return SHA512.Create("System.Security.Cryptography.SHA512");
		}

		// Token: 0x060047CC RID: 18380 RVA: 0x00100915 File Offset: 0x000FEB15
		public new static SHA512 Create(string hashName)
		{
			return (SHA512)CryptoConfig.CreateFromName(hashName);
		}
	}
}
