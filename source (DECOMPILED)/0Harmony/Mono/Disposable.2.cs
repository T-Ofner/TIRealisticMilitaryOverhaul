using System;

namespace Mono
{
	// Token: 0x020001BB RID: 443
	internal struct Disposable<T> : IDisposable where T : class, IDisposable
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x00018947 File Offset: 0x00016B47
		public Disposable(T value, bool owned)
		{
			this.value = value;
			this.owned = owned;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00018957 File Offset: 0x00016B57
		public void Dispose()
		{
			if (this.value != null && this.owned)
			{
				this.value.Dispose();
			}
		}

		// Token: 0x0400024E RID: 590
		internal readonly T value;

		// Token: 0x0400024F RID: 591
		private readonly bool owned;
	}
}
