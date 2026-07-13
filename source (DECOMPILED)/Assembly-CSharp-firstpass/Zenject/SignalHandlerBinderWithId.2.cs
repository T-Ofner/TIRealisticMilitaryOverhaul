using System;

namespace Zenject
{
	// Token: 0x02000150 RID: 336
	public class SignalHandlerBinderWithId<TParam1> : SignalHandlerBinder<TParam1>
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x0001330E File Offset: 0x0001150E
		public SignalHandlerBinderWithId(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
			: base(container, signalType, finalizerWrapper)
		{
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00013319 File Offset: 0x00011519
		public SignalHandlerBinder<TParam1> WithId(object identifier)
		{
			base.Identifier = identifier;
			return this;
		}
	}
}
