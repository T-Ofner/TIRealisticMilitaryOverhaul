using System;

namespace Zenject
{
	// Token: 0x02000149 RID: 329
	public class SignalBinderWithId : SignalBinder
	{
		// Token: 0x060006FB RID: 1787 RVA: 0x00012AB9 File Offset: 0x00010CB9
		public SignalBinderWithId(BindInfo bindInfo, SignalSettings signalSettings)
			: base(bindInfo, signalSettings)
		{
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00012AC3 File Offset: 0x00010CC3
		public SignalBinder WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
