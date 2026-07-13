using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000682 RID: 1666
	[ComVisible(true)]
	public abstract class SHA1 : HashAlgorithm
	{
		// Token: 0x06004796 RID: 18326 RVA: 0x000FB83A File Offset: 0x000F9A3A
		protected SHA1()
		{
			this.HashSizeValue = 160;
		}

		// Token: 0x06004797 RID: 18327 RVA: 0x000FF238 File Offset: 0x000FD438
		public new static SHA1 Create()
		{
			return SHA1.Create("System.Security.Cryptography.SHA1");
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x000FF244 File Offset: 0x000FD444
		public new static SHA1 Create(string hashName)
		{
			return (SHA1)CryptoConfig.CreateFromName(hashName);
		}
	}
}
