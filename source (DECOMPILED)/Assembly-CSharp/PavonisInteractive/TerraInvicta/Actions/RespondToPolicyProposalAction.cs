using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A76 RID: 2678
	public class RespondToPolicyProposalAction : PlayerAction
	{
		// Token: 0x060064D4 RID: 25812 RVA: 0x002F0A64 File Offset: 0x002EEC64
		public RespondToPolicyProposalAction(TINationState respondingNation, TINationState proposingNation, TIGameState relatedGameState, TIPolicyOption policy, bool accept)
		{
			this.actorID = respondingNation.ID;
			this.proposerID = proposingNation.ID;
			if (relatedGameState != null)
			{
				this.relatedID = relatedGameState.ID;
			}
			else
			{
				this.relatedID = default(GameStateID);
			}
			this.policy = policy;
			this.accept = accept;
		}

		// Token: 0x060064D5 RID: 25813 RVA: 0x002F0AC4 File Offset: 0x002EECC4
		public override void Execute()
		{
			TINationState state = this.actorID.GetState<TINationState>(false);
			TINationState state2 = this.proposerID.GetState<TINationState>(false);
			TIGameState tigameState = null;
			this.relatedID.TryGetState<TIGameState>(out tigameState, true);
			if (this.accept)
			{
				this.policy.EnactPolicy(state2, this.policy.EnactAgainstRelatedState ? tigameState : state);
			}
			else
			{
				this.policy.DeclinePolicy(state2, state);
			}
			TIPromptQueueState.RemovePromptStatic(state, state2, tigameState, (this.policy as TIPolicyOptionWithConfirm).PromptName, 0);
		}

		// Token: 0x040046E7 RID: 18151
		private GameStateID actorID;

		// Token: 0x040046E8 RID: 18152
		private GameStateID proposerID;

		// Token: 0x040046E9 RID: 18153
		private GameStateID relatedID;

		// Token: 0x040046EA RID: 18154
		private TIPolicyOption policy;

		// Token: 0x040046EB RID: 18155
		private bool accept;
	}
}
