using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000657 RID: 1623
	[ComVisible(true)]
	public abstract class DeriveBytes : IDisposable
	{
		// Token: 0x06004613 RID: 17939
		public abstract byte[] GetBytes(int cb);

		// Token: 0x06004614 RID: 17940
		public abstract void Reset();

		// Token: 0x06004615 RID: 17941 RVA: 0x000F7036 File Offset: 0x000F5236
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06004616 RID: 17942 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void Dispose(bool disposing)
		{
		}
	}
}
