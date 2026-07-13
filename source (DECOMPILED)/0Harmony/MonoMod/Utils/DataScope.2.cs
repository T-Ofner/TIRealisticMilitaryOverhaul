using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x02000850 RID: 2128
	[NullableContext(1)]
	[Nullable(0)]
	internal readonly struct DataScope<[Nullable(2)] T> : IDisposable
	{
		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06002B31 RID: 11057 RVA: 0x0008F0F0 File Offset: 0x0008D2F0
		public T Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x0008F0F8 File Offset: 0x0008D2F8
		public DataScope(ScopeHandlerBase<T> handler, T data)
		{
			this.handler = handler;
			this.data = data;
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x0008F108 File Offset: 0x0008D308
		public void Dispose()
		{
			if (this.handler != null)
			{
				this.handler.EndScope(this.data);
			}
		}

		// Token: 0x0400398E RID: 14734
		[Nullable(new byte[] { 2, 1 })]
		private readonly ScopeHandlerBase<T> handler;

		// Token: 0x0400398F RID: 14735
		private readonly T data;
	}
}
