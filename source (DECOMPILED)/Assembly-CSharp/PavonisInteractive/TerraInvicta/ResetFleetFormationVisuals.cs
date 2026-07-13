using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000640 RID: 1600
	public class ResetFleetFormationVisuals : GameEvent
	{
		// Token: 0x06002838 RID: 10296 RVA: 0x000D944F File Offset: 0x000D764F
		public ResetFleetFormationVisuals(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001E2D RID: 7725
		public TISpaceFleetState fleet;
	}
}
