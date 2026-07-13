using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000488 RID: 1160
	internal interface IThreadPoolWorkItem
	{
		// Token: 0x060036FF RID: 14079
		[SecurityCritical]
		void ExecuteWorkItem();

		// Token: 0x06003700 RID: 14080
		[SecurityCritical]
		void MarkAborted(ThreadAbortException tae);
	}
}
