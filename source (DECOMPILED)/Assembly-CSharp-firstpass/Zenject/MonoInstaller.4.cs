using System;

namespace Zenject
{
	// Token: 0x020000B8 RID: 184
	public class MonoInstaller<TParam1, TParam2, TDerived> : MonoInstallerBase where TDerived : MonoInstaller<TParam1, TParam2, TDerived>
	{
		// Token: 0x06000428 RID: 1064 RVA: 0x0000B613 File Offset: 0x00009813
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1, TParam2 p2)
		{
			return MonoInstaller<TParam1, TParam2, TDerived>.InstallFromResource(MonoInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1, p2);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000B624 File Offset: 0x00009824
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1, TParam2 p2)
		{
			TDerived tderived = MonoInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1, TParam2>(p1, p2));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
