using System;

namespace Zenject
{
	// Token: 0x020000B7 RID: 183
	public class MonoInstaller<TParam1, TDerived> : MonoInstallerBase where TDerived : MonoInstaller<TParam1, TDerived>
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x0000B5CA File Offset: 0x000097CA
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1)
		{
			return MonoInstaller<TParam1, TDerived>.InstallFromResource(MonoInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000B5D8 File Offset: 0x000097D8
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1)
		{
			TDerived tderived = MonoInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1>(p1));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
