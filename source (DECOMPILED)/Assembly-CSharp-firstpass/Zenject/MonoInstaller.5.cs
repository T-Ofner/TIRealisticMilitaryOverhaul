using System;

namespace Zenject
{
	// Token: 0x020000B9 RID: 185
	public class MonoInstaller<TParam1, TParam2, TParam3, TDerived> : MonoInstallerBase where TDerived : MonoInstaller<TParam1, TParam2, TParam3, TDerived>
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x0000B660 File Offset: 0x00009860
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3)
		{
			return MonoInstaller<TParam1, TParam2, TParam3, TDerived>.InstallFromResource(MonoInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1, p2, p3);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000B670 File Offset: 0x00009870
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3)
		{
			TDerived tderived = MonoInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3>(p1, p2, p3));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
