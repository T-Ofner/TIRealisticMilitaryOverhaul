using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A5B RID: 2651
	public class SetDisengageStatus : PlayerAction
	{
		// Token: 0x06006497 RID: 25751 RVA: 0x002EF8F3 File Offset: 0x002EDAF3
		public SetDisengageStatus(TISpaceShipState ship, bool setting)
		{
			this.shipID = ship.ID;
			this.setting = setting;
		}

		// Token: 0x06006498 RID: 25752 RVA: 0x002EF90E File Offset: 0x002EDB0E
		public override void Execute()
		{
			this.shipID.GetState<TISpaceShipState>(false).SetDisengageOrder(this.setting);
		}

		// Token: 0x0400469E RID: 18078
		private GameStateID shipID;

		// Token: 0x0400469F RID: 18079
		private bool setting;
	}
}
