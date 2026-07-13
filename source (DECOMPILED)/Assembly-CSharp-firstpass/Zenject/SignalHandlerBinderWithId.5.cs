using System;

namespace Zenject
{
	// Token: 0x02000156 RID: 342
	public class SignalHandlerBinderWithId<TParam1, TParam2, TParam3, TParam4> : SignalHandlerBinder<TParam1, TParam2, TParam3, TParam4>
	{
		// Token: 0x06000746 RID: 1862 RVA: 0x0001399E File Offset: 0x00011B9E
		public SignalHandlerBinderWithId(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
			: base(container, signalType, finalizerWrapper)
		{
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000139A9 File Offset: 0x00011BA9
		public SignalHandlerBinderWithId<TParam1, TParam2, TParam3, TParam4> WithId(object identifier)
		{
			base.Identifier = identifier;
			return this;
		}
	}
}
