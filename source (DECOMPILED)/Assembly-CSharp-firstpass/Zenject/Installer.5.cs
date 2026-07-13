using System;

namespace Zenject
{
	// Token: 0x020000B1 RID: 177
	public abstract class Installer<TParam1, TParam2, TParam3, TDerived> : InstallerBase where TDerived : Installer<TParam1, TParam2, TParam3, TDerived>
	{
		// Token: 0x06000415 RID: 1045 RVA: 0x0000B4E2 File Offset: 0x000096E2
		public static void Install(DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3)
		{
			container.InstantiateExplicit<TDerived>(InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3>(p1, p2, p3)).InstallBindings();
		}
	}
}
