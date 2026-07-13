using System;
using PavonisInteractive.TerraInvicta.Systems.Bootstrap;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005B1 RID: 1457
	public class StartupComplete : GameEvent
	{
		// Token: 0x060027A9 RID: 10153 RVA: 0x000D89F3 File Offset: 0x000D6BF3
		public StartupComplete(IScenario scenario)
		{
			this.scenario = scenario;
		}

		// Token: 0x04001D5F RID: 7519
		public IScenario scenario;
	}
}
