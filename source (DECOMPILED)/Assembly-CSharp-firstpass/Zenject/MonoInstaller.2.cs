using System;

namespace Zenject
{
	// Token: 0x020000B6 RID: 182
	public class MonoInstaller<TDerived> : MonoInstaller where TDerived : MonoInstaller<TDerived>
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x0000B569 File Offset: 0x00009769
		public static TDerived InstallFromResource(DiContainer container)
		{
			return MonoInstaller<TDerived>.InstallFromResource(MonoInstallerUtil.GetDefaultResourcePath<TDerived>(), container);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000B576 File Offset: 0x00009776
		public static TDerived InstallFromResource(string resourcePath, DiContainer container)
		{
			return MonoInstaller<TDerived>.InstallFromResource(resourcePath, container, new object[0]);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000B585 File Offset: 0x00009785
		public static TDerived InstallFromResource(DiContainer container, object[] extraArgs)
		{
			return MonoInstaller<TDerived>.InstallFromResource(MonoInstallerUtil.GetDefaultResourcePath<TDerived>(), container, extraArgs);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000B594 File Offset: 0x00009794
		public static TDerived InstallFromResource(string resourcePath, DiContainer container, object[] extraArgs)
		{
			TDerived tderived = MonoInstallerUtil.CreateInstaller<TDerived>(resourcePath, container);
			container.Inject(tderived, extraArgs);
			tderived.InstallBindings();
			return tderived;
		}
	}
}
