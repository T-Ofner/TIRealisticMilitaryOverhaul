using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A5A RID: 2650
	public class SetRammingSpeedAction : PlayerAction
	{
		// Token: 0x06006495 RID: 25749 RVA: 0x002EF8AF File Offset: 0x002EDAAF
		public SetRammingSpeedAction(TISpaceShipState ship, bool enabled)
		{
			this.shipID = ship.ID;
			this.Enabled = enabled;
		}

		// Token: 0x06006496 RID: 25750 RVA: 0x002EF8CC File Offset: 0x002EDACC
		public override void Execute()
		{
			this.shipID.GetState<TISpaceShipState>(false).SetRammingSpeed(this.Enabled);
		}

		// Token: 0x0400469C RID: 18076
		private readonly GameStateID shipID;

		// Token: 0x0400469D RID: 18077
		private readonly bool Enabled;
	}
}
