using System;

namespace Zenject
{
	// Token: 0x020000B3 RID: 179
	public abstract class Installer<TParam1, TParam2, TParam3, TParam4, TParam5, TDerived> : InstallerBase where TDerived : Installer<TParam1, TParam2, TParam3, TParam4, TParam5, TDerived>
	{
		// Token: 0x06000419 RID: 1049 RVA: 0x0000B528 File Offset: 0x00009728
		public static void Install(DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4, TParam5 p5)
		{
			container.InstantiateExplicit<TDerived>(InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4, TParam5>(p1, p2, p3, p4, p5)).InstallBindings();
		}
	}
}
