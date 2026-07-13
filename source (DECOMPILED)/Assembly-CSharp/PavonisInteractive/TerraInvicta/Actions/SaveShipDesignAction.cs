using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A7A RID: 2682
	public class SaveShipDesignAction : PlayerAction
	{
		// Token: 0x060064DC RID: 25820 RVA: 0x002F0C88 File Offset: 0x002EEE88
		public SaveShipDesignAction(TIFactionState faction, TISpaceShipTemplate shipDesign)
		{
			this.factionID = faction.ID;
			this.shipDesign = shipDesign;
		}

		// Token: 0x060064DD RID: 25821 RVA: 0x002F0CA3 File Offset: 0x002EEEA3
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			this.shipDesign.CacheTemplateValues(false);
			state.SaveShipDesign(this.shipDesign);
		}

		// Token: 0x040046F2 RID: 18162
		public GameStateID factionID;

		// Token: 0x040046F3 RID: 18163
		public TISpaceShipTemplate shipDesign;
	}
}
