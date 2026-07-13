using System;

namespace Zenject
{
	// Token: 0x020000BF RID: 191
	public class ScriptableObjectInstaller<TDerived> : ScriptableObjectInstaller where TDerived : ScriptableObjectInstaller<TDerived>
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x0000B7F0 File Offset: 0x000099F0
		public static TDerived InstallFromResource(DiContainer container)
		{
			return ScriptableObjectInstaller<TDerived>.InstallFromResource(ScriptableObjectInstallerUtil.GetDefaultResourcePath<TDerived>(), container);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000B800 File Offset: 0x00009A00
		public static TDerived InstallFromResource(string resourcePath, DiContainer container)
		{
			TDerived tderived = ScriptableObjectInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.Inject(tderived);
			tderived.InstallBindings();
			return tderived;
		}
	}
}
