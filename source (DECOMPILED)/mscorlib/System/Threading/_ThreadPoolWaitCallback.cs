using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000492 RID: 1170
	internal static class _ThreadPoolWaitCallback
	{
		// Token: 0x0600372A RID: 14122 RVA: 0x000C9D0C File Offset: 0x000C7F0C
		[SecurityCritical]
		internal static bool PerformWaitCallback()
		{
			return ThreadPoolWorkQueue.Dispatch();
		}
	}
}
