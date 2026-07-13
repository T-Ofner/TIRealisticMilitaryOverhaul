using System;

namespace Zenject
{
	// Token: 0x020000C3 RID: 195
	public class ScriptableObjectInstaller<TParam1, TParam2, TParam3, TParam4, TDerived> : ScriptableObjectInstallerBase where TDerived : ScriptableObjectInstaller<TParam1, TParam2, TParam3, TParam4, TDerived>
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x0000B91A File Offset: 0x00009B1A
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4)
		{
			return ScriptableObjectInstaller<TParam1, TParam2, TParam3, TParam4, TDerived>.InstallFromResource(ScriptableObjectInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1, p2, p3, p4);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0000B92C File Offset: 0x00009B2C
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4)
		{
			TDerived tderived = ScriptableObjectInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1, TParam2, TParam3, TParam4>(p1, p2, p3, p4));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
