using System;

namespace Zenject
{
	// Token: 0x020000C0 RID: 192
	public class ScriptableObjectInstaller<TParam1, TDerived> : ScriptableObjectInstallerBase where TDerived : ScriptableObjectInstaller<TParam1, TDerived>
	{
		// Token: 0x0600043F RID: 1087 RVA: 0x0000B835 File Offset: 0x00009A35
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1)
		{
			return ScriptableObjectInstaller<TParam1, TDerived>.InstallFromResource(ScriptableObjectInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000B844 File Offset: 0x00009A44
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1)
		{
			TDerived tderived = ScriptableObjectInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1>(p1));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
