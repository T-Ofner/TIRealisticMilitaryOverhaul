using System;

namespace Zenject
{
	// Token: 0x020000AF RID: 175
	public abstract class Installer<TParam1, TDerived> : InstallerBase where TDerived : Installer<TParam1, TDerived>
	{
		// Token: 0x06000411 RID: 1041 RVA: 0x0000B4A1 File Offset: 0x000096A1
		public static void Install(DiContainer container, TParam1 p1)
		{
			container.InstantiateExplicit<TDerived>(InjectUtil.CreateArgListExplicit<TParam1>(p1)).InstallBindings();
		}
	}
}
