using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200084C RID: 2124
	public interface INotifyCompletion
	{
		// Token: 0x060053FD RID: 21501
		void OnCompleted(Action continuation);
	}
}
