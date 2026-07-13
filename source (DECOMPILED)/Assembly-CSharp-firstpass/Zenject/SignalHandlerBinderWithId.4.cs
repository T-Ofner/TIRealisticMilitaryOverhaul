using System;

namespace Zenject
{
	// Token: 0x02000154 RID: 340
	public class SignalHandlerBinderWithId<TParam1, TParam2, TParam3> : SignalHandlerBinder<TParam1, TParam2, TParam3>
	{
		// Token: 0x0600073E RID: 1854 RVA: 0x0001376E File Offset: 0x0001196E
		public SignalHandlerBinderWithId(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
			: base(container, signalType, finalizerWrapper)
		{
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00013779 File Offset: 0x00011979
		public SignalHandlerBinderWithId<TParam1, TParam2, TParam3> WithId(object identifier)
		{
			base.Identifier = identifier;
			return this;
		}
	}
}
