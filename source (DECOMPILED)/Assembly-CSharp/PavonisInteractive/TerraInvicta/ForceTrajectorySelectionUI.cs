using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005D6 RID: 1494
	public class ForceTrajectorySelectionUI : GameEvent
	{
		// Token: 0x060027CE RID: 10190 RVA: 0x000D8C41 File Offset: 0x000D6E41
		public ForceTrajectorySelectionUI(TIFactionState maneuveringFleetFaction, TISpaceFleetState maneuveringFleet, TISpaceFleetState targetFleet, Trajectory[] validTrajectories = null)
		{
			this.maneuveringFleetFaction = maneuveringFleetFaction;
			this.maneuveringFleet = maneuveringFleet;
			this.targetFleet = targetFleet;
			this.validTrajectories = validTrajectories;
		}

		// Token: 0x04001D89 RID: 7561
		public TIFactionState maneuveringFleetFaction;

		// Token: 0x04001D8A RID: 7562
		public TISpaceFleetState maneuveringFleet;

		// Token: 0x04001D8B RID: 7563
		public TISpaceFleetState targetFleet;

		// Token: 0x04001D8C RID: 7564
		public Trajectory[] validTrajectories;
	}
}
