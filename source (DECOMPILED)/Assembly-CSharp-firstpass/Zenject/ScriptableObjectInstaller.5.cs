using System;

namespace Zenject
{
	// Token: 0x020000C2 RID: 194
	public class ScriptableObjectInstaller<TParam1, TParam2, TParam3, TDerived> : ScriptableObjectInstallerBase where TDerived : ScriptableObjectInstaller<TParam1, TParam2, TParam3, TDerived>
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x0000B8CC File Offset: 0x00009ACC
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3)
		{
			return ScriptableObjectInstaller<TParam1, TParam2, TParam3, TDerived>.InstallFromResource(ScriptableObjectInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1, p2, p3);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000B8DC File Offset: 0x00009ADC
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3)
		{
			TDerived tderived = ScriptableObjectInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3>(p1, p2, p3));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
