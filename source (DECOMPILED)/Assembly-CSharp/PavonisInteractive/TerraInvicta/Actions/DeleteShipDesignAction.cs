using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A66 RID: 2662
	public class DeleteShipDesignAction : PlayerAction
	{
		// Token: 0x060064AE RID: 25774 RVA: 0x002EFE32 File Offset: 0x002EE032
		public DeleteShipDesignAction(TIFactionState faction, TISpaceShipTemplate shipDesign)
		{
			this.factionID = faction.ID;
			this.shipDesign = shipDesign;
		}

		// Token: 0x060064AF RID: 25775 RVA: 0x002EFE4D File Offset: 0x002EE04D
		public override void Execute()
		{
			this.factionID.GetState<TIFactionState>(false).DeleteShipDesign(this.shipDesign);
		}

		// Token: 0x040046BC RID: 18108
		public GameStateID factionID;

		// Token: 0x040046BD RID: 18109
		public TISpaceShipTemplate shipDesign;
	}
}
