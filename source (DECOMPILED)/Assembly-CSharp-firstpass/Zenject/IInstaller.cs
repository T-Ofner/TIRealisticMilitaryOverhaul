using System;

namespace Zenject
{
	// Token: 0x020000AC RID: 172
	public interface IInstaller
	{
		// Token: 0x0600040C RID: 1036
		void InstallBindings();

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600040D RID: 1037
		bool IsEnabled { get; }
	}
}
