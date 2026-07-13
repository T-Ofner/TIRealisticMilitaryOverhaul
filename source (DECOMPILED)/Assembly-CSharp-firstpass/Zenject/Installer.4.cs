using System;

namespace Zenject
{
	// Token: 0x020000B0 RID: 176
	public abstract class Installer<TParam1, TParam2, TDerived> : InstallerBase where TDerived : Installer<TParam1, TParam2, TDerived>
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x0000B4C1 File Offset: 0x000096C1
		public static void Install(DiContainer container, TParam1 p1, TParam2 p2)
		{
			container.InstantiateExplicit<TDerived>(InjectUtil.CreateArgListExplicit<TParam1, TParam2>(p1, p2)).InstallBindings();
		}
	}
}
