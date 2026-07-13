using System;
using System.Security;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200084D RID: 2125
	public interface ICriticalNotifyCompletion : INotifyCompletion
	{
		// Token: 0x060053FE RID: 21502
		[SecurityCritical]
		void UnsafeOnCompleted(Action continuation);
	}
}
