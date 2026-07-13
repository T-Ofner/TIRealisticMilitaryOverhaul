using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A51 RID: 2641
	public interface IEnumerator<out T> : IDisposable, IEnumerator
	{
		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x060060EB RID: 24811
		T Current { get; }
	}
}
