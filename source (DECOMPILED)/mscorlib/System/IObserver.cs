using System;

namespace System
{
	// Token: 0x02000197 RID: 407
	public interface IObserver<in T>
	{
		// Token: 0x06001126 RID: 4390
		void OnNext(T value);

		// Token: 0x06001127 RID: 4391
		void OnError(Exception error);

		// Token: 0x06001128 RID: 4392
		void OnCompleted();
	}
}
