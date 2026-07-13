using System;

namespace Zenject
{
	// Token: 0x020000B4 RID: 180
	public abstract class InstallerBase : IInstaller
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000B54E File Offset: 0x0000974E
		protected DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000B556 File Offset: 0x00009756
		public virtual bool IsEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600041D RID: 1053
		public abstract void InstallBindings();

		// Token: 0x040000B3 RID: 179
		[Inject]
		private DiContainer _container;
	}
}
