using System;

namespace System.Threading
{
	// Token: 0x0200044A RID: 1098
	internal interface IDeferredDisposable
	{
		// Token: 0x060034A4 RID: 13476
		void OnFinalRelease(bool disposed);
	}
}
