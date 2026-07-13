using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A9E RID: 2718
	public class JointResearchDailyUpdate : SimulationAction
	{
		// Token: 0x0600652B RID: 25899 RVA: 0x002F2095 File Offset: 0x002F0295
		public override void Execute()
		{
			GameStateManager.GlobalResearch().CheckForCompletedTechs();
		}

		// Token: 0x0400475D RID: 18269
		public TIGlobalResearchState researchState;
	}
}
