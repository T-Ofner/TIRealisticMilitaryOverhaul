using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A4C RID: 2636
	public class ChangeFleetBio : PlayerAction
	{
		// Token: 0x06006479 RID: 25721 RVA: 0x002EF31B File Offset: 0x002ED51B
		public ChangeFleetBio(TISpaceFleetState fleet, TIFactionState playerFaction, string name)
		{
			this.fleetID = fleet.ID;
			this.name = name;
			this.playerFaction = playerFaction;
		}

		// Token: 0x0600647A RID: 25722 RVA: 0x002EF33D File Offset: 0x002ED53D
		public override void Execute()
		{
			this.fleetID.GetState<TISpaceFleetState>(false).SetDisplayName(this.playerFaction, this.name, true);
		}

		// Token: 0x04004683 RID: 18051
		private GameStateID fleetID;

		// Token: 0x04004684 RID: 18052
		private string name;

		// Token: 0x04004685 RID: 18053
		private TIFactionState playerFaction;
	}
}
