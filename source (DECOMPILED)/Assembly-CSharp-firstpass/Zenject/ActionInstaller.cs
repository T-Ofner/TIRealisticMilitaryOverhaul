using System;

namespace Zenject
{
	// Token: 0x0200016E RID: 366
	public class ActionInstaller : Installer<ActionInstaller>
	{
		// Token: 0x06000775 RID: 1909 RVA: 0x00013E72 File Offset: 0x00012072
		public ActionInstaller(Action<DiContainer> installMethod)
		{
			this._installMethod = installMethod;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00013E81 File Offset: 0x00012081
		public override void InstallBindings()
		{
			this._installMethod(base.Container);
		}

		// Token: 0x040001E8 RID: 488
		private readonly Action<DiContainer> _installMethod;
	}
}
