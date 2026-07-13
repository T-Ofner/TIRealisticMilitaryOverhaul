using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A75 RID: 2677
	public class RespondToCallAllyAction : PlayerAction
	{
		// Token: 0x060064D2 RID: 25810 RVA: 0x002F09C0 File Offset: 0x002EEBC0
		public RespondToCallAllyAction(TINationState ally, TINationState callingNation, TIWarState war, bool accept)
		{
			this.allyID = ally.ID;
			this.warID = war.ID;
			this.callingNationID = callingNation.ID;
			this.accept = accept;
		}

		// Token: 0x060064D3 RID: 25811 RVA: 0x002F09F4 File Offset: 0x002EEBF4
		public override void Execute()
		{
			TINationState state = this.allyID.GetState<TINationState>(false);
			TINationState state2 = this.callingNationID.GetState<TINationState>(false);
			TIWarState tiwarState;
			this.warID.TryGetState<TIWarState>(out tiwarState, false);
			if (tiwarState != null && state2.extant && state.extant)
			{
				if (this.accept)
				{
					state.JoinWar(state.executiveFaction, state2, tiwarState);
					return;
				}
				state.DeclineOffensiveWar(state2, tiwarState);
			}
		}

		// Token: 0x040046E3 RID: 18147
		private GameStateID allyID;

		// Token: 0x040046E4 RID: 18148
		private GameStateID warID;

		// Token: 0x040046E5 RID: 18149
		private GameStateID callingNationID;

		// Token: 0x040046E6 RID: 18150
		private bool accept;
	}
}
