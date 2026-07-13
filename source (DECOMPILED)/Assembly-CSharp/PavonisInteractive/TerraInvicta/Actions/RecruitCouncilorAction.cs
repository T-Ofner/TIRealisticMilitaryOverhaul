using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A71 RID: 2673
	public class RecruitCouncilorAction : PlayerAction
	{
		// Token: 0x060064CA RID: 25802 RVA: 0x002F087D File Offset: 0x002EEA7D
		public RecruitCouncilorAction(TICouncilorState councilor, TIFactionState council)
		{
			this.councilorID = councilor.ID;
			this.councilID = council.ID;
		}

		// Token: 0x060064CB RID: 25803 RVA: 0x002F08A0 File Offset: 0x002EEAA0
		public override void Execute()
		{
			TIFactionState state = this.councilID.GetState<TIFactionState>(false);
			TICouncilorState state2 = this.councilorID.GetState<TICouncilorState>(false);
			state.AddAvailableCouncilor(state2, false);
		}

		// Token: 0x040046DA RID: 18138
		private GameStateID councilorID;

		// Token: 0x040046DB RID: 18139
		private GameStateID councilID;
	}
}
