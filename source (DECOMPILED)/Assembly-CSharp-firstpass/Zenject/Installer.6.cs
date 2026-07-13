using System;

namespace Zenject
{
	// Token: 0x020000B2 RID: 178
	public abstract class Installer<TParam1, TParam2, TParam3, TParam4, TDerived> : InstallerBase where TDerived : Installer<TParam1, TParam2, TParam3, TParam4, TDerived>
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0000B504 File Offset: 0x00009704
		public static void Install(DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4)
		{
			container.InstantiateExplicit<TDerived>(InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4>(p1, p2, p3, p4)).InstallBindings();
		}
	}
}
