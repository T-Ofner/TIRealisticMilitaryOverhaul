using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A6C RID: 2668
	public class UpdateHabPowerAllAction : PlayerAction
	{
		// Token: 0x060064BD RID: 25789 RVA: 0x002F066C File Offset: 0x002EE86C
		public UpdateHabPowerAllAction(TIHabState hab)
		{
			this.habID = hab.ID;
		}

		// Token: 0x060064BE RID: 25790 RVA: 0x002F0680 File Offset: 0x002EE880
		public override void Execute()
		{
			TIHabState state = this.habID.GetState<TIHabState>(false);
			state.UpdatePowerManagement(true, null, state.coreFaction.player.isAI);
		}

		// Token: 0x040046CD RID: 18125
		private GameStateID habID;
	}
}
