using System;

namespace PavonisInteractive.TerraInvicta.Systems.Bootstrap
{
	// Token: 0x020009AE RID: 2478
	public interface IScenario
	{
		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06005D4C RID: 23884
		string scenarioTemplateName { get; }

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06005D4D RID: 23885
		TIMetaTemplate scenarioTemplate { get; }

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06005D4E RID: 23886
		TIFactionTemplate activePlayerFaction { get; }

		// Token: 0x06005D4F RID: 23887
		bool Initialize();
	}
}
