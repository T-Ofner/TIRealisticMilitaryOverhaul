using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x0200084E RID: 2126
	[NullableContext(2)]
	[Nullable(0)]
	internal readonly struct DataScope : IDisposable
	{
		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06002B2B RID: 11051 RVA: 0x0008F0A7 File Offset: 0x0008D2A7
		public object Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x0008F0AF File Offset: 0x0008D2AF
		[NullableContext(1)]
		public DataScope(ScopeHandlerBase handler, [Nullable(2)] object data)
		{
			this.handler = handler;
			this.data = data;
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x0008F0BF File Offset: 0x0008D2BF
		public void Dispose()
		{
			if (this.handler != null)
			{
				this.handler.EndScope(this.data);
			}
		}

		// Token: 0x0400398C RID: 14732
		private readonly ScopeHandlerBase handler;

		// Token: 0x0400398D RID: 14733
		private readonly object data;
	}
}
