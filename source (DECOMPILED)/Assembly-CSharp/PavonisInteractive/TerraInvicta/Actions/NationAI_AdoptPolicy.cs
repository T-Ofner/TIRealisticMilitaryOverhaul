using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A9F RID: 2719
	public class NationAI_AdoptPolicy : SimulationAction
	{
		// Token: 0x0600652D RID: 25901 RVA: 0x002F20A9 File Offset: 0x002F02A9
		public NationAI_AdoptPolicy(TINationState nation, TIGameState target, TIPolicyOption policy)
		{
			this.actorID = nation.ID;
			this.targetID = target.ID;
			this.policy = policy;
		}

		// Token: 0x0600652E RID: 25902 RVA: 0x002F20D0 File Offset: 0x002F02D0
		public override void Execute()
		{
			TINationState state = this.actorID.GetState<TINationState>(false);
			if (this.policy.Allowed(state))
			{
				TIGameState state2 = this.targetID.GetState<TIGameState>(true);
				this.policy.OnConfirm(state, state2);
			}
		}

		// Token: 0x0400475E RID: 18270
		private GameStateID actorID;

		// Token: 0x0400475F RID: 18271
		private GameStateID targetID;

		// Token: 0x04004760 RID: 18272
		private TIPolicyOption policy;
	}
}
