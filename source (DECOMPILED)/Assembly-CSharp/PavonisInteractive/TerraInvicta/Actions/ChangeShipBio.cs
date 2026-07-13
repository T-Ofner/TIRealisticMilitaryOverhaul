using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A4E RID: 2638
	public class ChangeShipBio : PlayerAction
	{
		// Token: 0x0600647D RID: 25725 RVA: 0x002EF3CB File Offset: 0x002ED5CB
		public ChangeShipBio(TISpaceShipState ship, string name)
		{
			this.shipID = ship.ID;
			this.name = name;
		}

		// Token: 0x0600647E RID: 25726 RVA: 0x002EF3E6 File Offset: 0x002ED5E6
		public override void Execute()
		{
			this.shipID.GetState<TISpaceShipState>(false).SetDisplayName(this.name);
		}

		// Token: 0x04004689 RID: 18057
		private GameStateID shipID;

		// Token: 0x0400468A RID: 18058
		private string name;
	}
}
