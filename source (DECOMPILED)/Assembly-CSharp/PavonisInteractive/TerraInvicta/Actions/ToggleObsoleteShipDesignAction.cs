using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A97 RID: 2711
	public class ToggleObsoleteShipDesignAction : PlayerAction
	{
		// Token: 0x06006519 RID: 25881 RVA: 0x002F1C87 File Offset: 0x002EFE87
		public ToggleObsoleteShipDesignAction(TIFactionState faction, string shipDesignDataName)
		{
			this.factionID = faction.ID;
			this.shipDesignDataName = shipDesignDataName;
		}

		// Token: 0x0600651A RID: 25882 RVA: 0x002F1CA4 File Offset: 0x002EFEA4
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			if (state.obsoleteShipDesigns.Contains(this.shipDesignDataName))
			{
				state.obsoleteShipDesigns.Remove(this.shipDesignDataName);
				return;
			}
			state.obsoleteShipDesigns.Add(this.shipDesignDataName);
		}

		// Token: 0x0400474D RID: 18253
		public GameStateID factionID;

		// Token: 0x0400474E RID: 18254
		public string shipDesignDataName;
	}
}
