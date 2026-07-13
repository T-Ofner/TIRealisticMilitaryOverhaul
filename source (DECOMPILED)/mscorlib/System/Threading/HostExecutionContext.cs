using System;

namespace System.Threading
{
	// Token: 0x020004A2 RID: 1186
	[MonoTODO("Useless until the runtime supports it")]
	public class HostExecutionContext : IDisposable
	{
		// Token: 0x060037B1 RID: 14257 RVA: 0x000CAFF5 File Offset: 0x000C91F5
		public HostExecutionContext()
		{
			this._state = null;
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x000CB004 File Offset: 0x000C9204
		public HostExecutionContext(object state)
		{
			this._state = state;
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x000CB013 File Offset: 0x000C9213
		public virtual HostExecutionContext CreateCopy()
		{
			return new HostExecutionContext(this._state);
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060037B4 RID: 14260 RVA: 0x000CB020 File Offset: 0x000C9220
		// (set) Token: 0x060037B5 RID: 14261 RVA: 0x000CB028 File Offset: 0x000C9228
		protected internal object State
		{
			get
			{
				return this._state;
			}
			set
			{
				this._state = value;
			}
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x000CB031 File Offset: 0x000C9231
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x04001D40 RID: 7488
		private object _state;
	}
}
