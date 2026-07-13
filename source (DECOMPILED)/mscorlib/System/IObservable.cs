using System;

namespace System
{
	// Token: 0x02000196 RID: 406
	public interface IObservable<out T>
	{
		// Token: 0x06001125 RID: 4389
		IDisposable Subscribe(IObserver<T> observer);
	}
}
