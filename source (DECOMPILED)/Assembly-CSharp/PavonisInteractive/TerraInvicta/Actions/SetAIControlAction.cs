using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A54 RID: 2644
	public class SetAIControlAction : PlayerAction
	{
		// Token: 0x06006489 RID: 25737 RVA: 0x002EF52C File Offset: 0x002ED72C
		public SetAIControlAction(TISpaceShipState ship, bool setting)
		{
			this.shipID = ship.ID;
			this.setting = setting;
		}

		// Token: 0x0600648A RID: 25738 RVA: 0x002EF547 File Offset: 0x002ED747
		public override void Execute()
		{
			this.shipID.GetState<TISpaceShipState>(false).SetAIControl(this.setting);
		}

		// Token: 0x04004692 RID: 18066
		private GameStateID shipID;

		// Token: 0x04004693 RID: 18067
		private bool setting;
	}
}
