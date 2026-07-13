using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005D7 RID: 1495
	public class ForceTrajectorySelectionUI_NoCurrentTrajectory : GameEvent
	{
		// Token: 0x060027CF RID: 10191 RVA: 0x000D8C66 File Offset: 0x000D6E66
		public ForceTrajectorySelectionUI_NoCurrentTrajectory(TISpaceFleetState fleet, TISpaceAssetState target, Trajectory[] validTrajectories = null)
		{
			this.fleet = fleet;
			this.target = target;
			this.validTrajectories = validTrajectories;
		}

		// Token: 0x04001D8D RID: 7565
		public TISpaceFleetState fleet;

		// Token: 0x04001D8E RID: 7566
		public TISpaceAssetState target;

		// Token: 0x04001D8F RID: 7567
		public Trajectory[] validTrajectories;
	}
}
