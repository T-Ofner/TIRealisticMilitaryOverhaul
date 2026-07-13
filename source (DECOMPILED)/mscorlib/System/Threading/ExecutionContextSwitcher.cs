using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.ExceptionServices;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000472 RID: 1138
	internal struct ExecutionContextSwitcher
	{
		// Token: 0x060035DB RID: 13787 RVA: 0x000C73B0 File Offset: 0x000C55B0
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[HandleProcessCorruptedStateExceptions]
		[SecurityCritical]
		internal bool UndoNoThrow()
		{
			try
			{
				this.Undo();
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x060035DC RID: 13788 RVA: 0x000C73E0 File Offset: 0x000C55E0
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[SecurityCritical]
		internal void Undo()
		{
			if (this.thread == null)
			{
				return;
			}
			Thread thread = this.thread;
			ExecutionContext.Reader executionContextReader = thread.GetExecutionContextReader();
			thread.SetExecutionContext(this.outerEC, this.outerECBelongsToScope);
			this.thread = null;
			ExecutionContext.OnAsyncLocalContextChanged(executionContextReader.DangerousGetRawExecutionContext(), this.outerEC.DangerousGetRawExecutionContext());
		}

		// Token: 0x04001CAF RID: 7343
		internal ExecutionContext.Reader outerEC;

		// Token: 0x04001CB0 RID: 7344
		internal bool outerECBelongsToScope;

		// Token: 0x04001CB1 RID: 7345
		internal object hecsw;

		// Token: 0x04001CB2 RID: 7346
		internal Thread thread;
	}
}
