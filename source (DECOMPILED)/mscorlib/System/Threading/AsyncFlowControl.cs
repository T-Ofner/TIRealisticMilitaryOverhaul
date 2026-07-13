using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000473 RID: 1139
	public struct AsyncFlowControl : IDisposable
	{
		// Token: 0x060035DD RID: 13789 RVA: 0x000C7434 File Offset: 0x000C5634
		[SecurityCritical]
		internal void Setup()
		{
			this.useEC = true;
			Thread currentThread = Thread.CurrentThread;
			this._ec = currentThread.GetMutableExecutionContext();
			this._ec.isFlowSuppressed = true;
			this._thread = currentThread;
		}

		// Token: 0x060035DE RID: 13790 RVA: 0x000C746D File Offset: 0x000C566D
		public void Dispose()
		{
			this.Undo();
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x000C7478 File Offset: 0x000C5678
		[SecuritySafeCritical]
		public void Undo()
		{
			if (this._thread == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("AsyncFlowControl object can be used only once to call Undo()."));
			}
			if (this._thread != Thread.CurrentThread)
			{
				throw new InvalidOperationException(Environment.GetResourceString("AsyncFlowControl object must be used on the thread where it was created."));
			}
			if (this.useEC)
			{
				if (Thread.CurrentThread.GetMutableExecutionContext() != this._ec)
				{
					throw new InvalidOperationException(Environment.GetResourceString("AsyncFlowControl objects can be used to restore flow only on the Context that had its flow suppressed."));
				}
				ExecutionContext.RestoreFlow();
			}
			this._thread = null;
		}

		// Token: 0x060035E0 RID: 13792 RVA: 0x000C74F0 File Offset: 0x000C56F0
		public override int GetHashCode()
		{
			if (this._thread != null)
			{
				return this._thread.GetHashCode();
			}
			return this.ToString().GetHashCode();
		}

		// Token: 0x060035E1 RID: 13793 RVA: 0x000C7517 File Offset: 0x000C5717
		public override bool Equals(object obj)
		{
			return obj is AsyncFlowControl && this.Equals((AsyncFlowControl)obj);
		}

		// Token: 0x060035E2 RID: 13794 RVA: 0x000C752F File Offset: 0x000C572F
		public bool Equals(AsyncFlowControl obj)
		{
			return obj.useEC == this.useEC && obj._ec == this._ec && obj._thread == this._thread;
		}

		// Token: 0x060035E3 RID: 13795 RVA: 0x000C755D File Offset: 0x000C575D
		public static bool operator ==(AsyncFlowControl a, AsyncFlowControl b)
		{
			return a.Equals(b);
		}

		// Token: 0x060035E4 RID: 13796 RVA: 0x000C7567 File Offset: 0x000C5767
		public static bool operator !=(AsyncFlowControl a, AsyncFlowControl b)
		{
			return !(a == b);
		}

		// Token: 0x04001CB3 RID: 7347
		private bool useEC;

		// Token: 0x04001CB4 RID: 7348
		private ExecutionContext _ec;

		// Token: 0x04001CB5 RID: 7349
		private Thread _thread;
	}
}
