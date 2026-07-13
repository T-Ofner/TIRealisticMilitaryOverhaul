using System;

namespace Zenject
{
	// Token: 0x020000BB RID: 187
	public class MonoInstaller<TParam1, TParam2, TParam3, TParam4, TParam5, TDerived> : MonoInstallerBase where TDerived : MonoInstaller<TParam1, TParam2, TParam3, TParam4, TParam5, TDerived>
	{
		// Token: 0x06000431 RID: 1073 RVA: 0x0000B700 File Offset: 0x00009900
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4, TParam5 p5)
		{
			return MonoInstaller<TParam1, TParam2, TParam3, TParam4, TParam5, TDerived>.InstallFromResource(MonoInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1, p2, p3, p4, p5);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000B714 File Offset: 0x00009914
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4, TParam5 p5)
		{
			TDerived tderived = MonoInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4, TParam5>(p1, p2, p3, p4, p5));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
