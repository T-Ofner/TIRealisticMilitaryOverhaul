using System;

namespace Zenject
{
	// Token: 0x020000AE RID: 174
	public abstract class Installer<TDerived> : InstallerBase where TDerived : Installer<TDerived>
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0000B487 File Offset: 0x00009687
		public static void Install(DiContainer container)
		{
			container.Instantiate<TDerived>().InstallBindings();
		}
	}
}
