using System;

namespace Zenject
{
	// Token: 0x0200014E RID: 334
	public class SignalHandlerBinderWithId : SignalHandlerBinder
	{
		// Token: 0x06000726 RID: 1830 RVA: 0x000130DE File Offset: 0x000112DE
		public SignalHandlerBinderWithId(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
			: base(container, signalType, finalizerWrapper)
		{
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x000130E9 File Offset: 0x000112E9
		public SignalHandlerBinder WithId(object identifier)
		{
			base.Identifier = identifier;
			return this;
		}
	}
}
