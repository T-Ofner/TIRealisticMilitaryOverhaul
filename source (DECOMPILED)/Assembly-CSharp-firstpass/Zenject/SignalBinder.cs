using System;

namespace Zenject
{
	// Token: 0x02000148 RID: 328
	public class SignalBinder : ConditionCopyNonLazyBinder
	{
		// Token: 0x060006F9 RID: 1785 RVA: 0x00012A9A File Offset: 0x00010C9A
		public SignalBinder(BindInfo bindInfo, SignalSettings signalSettings)
			: base(bindInfo)
		{
			this._signalSettings = signalSettings;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00012AAA File Offset: 0x00010CAA
		public ConditionCopyNonLazyBinder RequireHandler()
		{
			this._signalSettings.RequiresHandler = true;
			return this;
		}

		// Token: 0x040001BC RID: 444
		private readonly SignalSettings _signalSettings;
	}
}
