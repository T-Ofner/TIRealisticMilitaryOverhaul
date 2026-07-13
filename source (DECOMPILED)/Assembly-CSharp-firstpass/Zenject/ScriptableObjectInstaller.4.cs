using System;

namespace Zenject
{
	// Token: 0x020000C1 RID: 193
	public class ScriptableObjectInstaller<TParam1, TParam2, TDerived> : ScriptableObjectInstallerBase where TDerived : ScriptableObjectInstaller<TParam1, TParam2, TDerived>
	{
		// Token: 0x06000442 RID: 1090 RVA: 0x0000B87F File Offset: 0x00009A7F
		public static TDerived InstallFromResource(DiContainer container, TParam1 p1, TParam2 p2)
		{
			return ScriptableObjectInstaller<TParam1, TParam2, TDerived>.InstallFromResource(ScriptableObjectInstallerUtil.GetDefaultResourcePath<TDerived>(), container, p1, p2);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000B890 File Offset: 0x00009A90
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, TParam1 p1, TParam2 p2)
		{
			TDerived tderived = ScriptableObjectInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.InjectExplicit(tderived, InjectUtil.CreateArgListExplicit<TParam1, TParam2>(p1, p2));
			tderived.InstallBindings();
			return tderived;
		}
	}
}
