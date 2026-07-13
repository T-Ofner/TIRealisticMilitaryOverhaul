using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000483 RID: 1155
	internal class ThreadHelper
	{
		// Token: 0x06003664 RID: 13924 RVA: 0x000C8377 File Offset: 0x000C6577
		internal ThreadHelper(Delegate start)
		{
			this._start = start;
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x000C8386 File Offset: 0x000C6586
		internal void SetExecutionContextHelper(ExecutionContext ec)
		{
			this._executionContext = ec;
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x000C8390 File Offset: 0x000C6590
		[SecurityCritical]
		private static void ThreadStart_Context(object state)
		{
			ThreadHelper threadHelper = (ThreadHelper)state;
			if (threadHelper._start is ThreadStart)
			{
				((ThreadStart)threadHelper._start)();
				return;
			}
			((ParameterizedThreadStart)threadHelper._start)(threadHelper._startArg);
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x000C83D8 File Offset: 0x000C65D8
		[SecurityCritical]
		internal void ThreadStart(object obj)
		{
			this._startArg = obj;
			if (this._executionContext != null)
			{
				ExecutionContext.Run(this._executionContext, ThreadHelper._ccb, this);
				return;
			}
			((ParameterizedThreadStart)this._start)(obj);
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x000C840C File Offset: 0x000C660C
		[SecurityCritical]
		internal void ThreadStart()
		{
			if (this._executionContext != null)
			{
				ExecutionContext.Run(this._executionContext, ThreadHelper._ccb, this);
				return;
			}
			((ThreadStart)this._start)();
		}

		// Token: 0x04001CD1 RID: 7377
		private Delegate _start;

		// Token: 0x04001CD2 RID: 7378
		private object _startArg;

		// Token: 0x04001CD3 RID: 7379
		private ExecutionContext _executionContext;

		// Token: 0x04001CD4 RID: 7380
		[SecurityCritical]
		internal static ContextCallback _ccb = new ContextCallback(ThreadHelper.ThreadStart_Context);
	}
}
