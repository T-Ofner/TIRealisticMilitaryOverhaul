using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x020006A5 RID: 1701
	[ComVisible(true)]
	public sealed class SHA1CryptoServiceProvider : SHA1
	{
		// Token: 0x060048C1 RID: 18625 RVA: 0x00106808 File Offset: 0x00104A08
		public SHA1CryptoServiceProvider()
		{
			this.sha = new SHA1Internal();
		}

		// Token: 0x060048C2 RID: 18626 RVA: 0x0010681C File Offset: 0x00104A1C
		~SHA1CryptoServiceProvider()
		{
			this.Dispose(false);
		}

		// Token: 0x060048C3 RID: 18627 RVA: 0x0010684C File Offset: 0x00104A4C
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x00106855 File Offset: 0x00104A55
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
			this.State = 1;
			this.sha.HashCore(rgb, ibStart, cbSize);
		}

		// Token: 0x060048C5 RID: 18629 RVA: 0x0010686C File Offset: 0x00104A6C
		protected override byte[] HashFinal()
		{
			this.State = 0;
			return this.sha.HashFinal();
		}

		// Token: 0x060048C6 RID: 18630 RVA: 0x00106880 File Offset: 0x00104A80
		public override void Initialize()
		{
			this.sha.Initialize();
		}

		// Token: 0x04002611 RID: 9745
		private SHA1Internal sha;
	}
}
