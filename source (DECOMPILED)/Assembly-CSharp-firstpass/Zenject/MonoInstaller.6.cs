using System;

namespace Zenject
{
	// Token: 0x020000BA RID: 186
	public class MonoInstaller<TParam1, TParam2, TParam3, TParam4, TDerived> : MonoInstallerBase where TDerived : MonoInstaller<TParam1, TParam2, TParam3, TParam4, TDerived>
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x0000B6AE File Offset: 0x000098AE
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4)
		{
			return MonoInstaller<TParam1, TParam2, TParam3, TParam4, TDerived>.InstallFromResource(MonoInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1, p2, p3, p4);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000B6C0 File Offset: 0x000098C0
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4)
		{
			TDerived tderived = MonoInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4>(p1, p2, p3, p4));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
