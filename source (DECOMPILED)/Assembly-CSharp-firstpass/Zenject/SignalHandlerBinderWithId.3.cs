using System;

namespace Zenject
{
	// Token: 0x02000152 RID: 338
	public class SignalHandlerBinderWithId<TParam1, TParam2> : SignalHandlerBinder<TParam1, TParam2>
	{
		// Token: 0x06000736 RID: 1846 RVA: 0x0001353E File Offset: 0x0001173E
		public SignalHandlerBinderWithId(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
			: base(container, signalType, finalizerWrapper)
		{
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00013549 File Offset: 0x00011749
		public SignalHandlerBinderWithId<TParam1, TParam2> WithId(object identifier)
		{
			base.Identifier = identifier;
			return this;
		}
	}
}
