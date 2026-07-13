using System;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A5E RID: 2654
	public class ConfirmPolicyAction : PlayerAction
	{
		// Token: 0x0600649E RID: 25758 RVA: 0x002EFA5C File Offset: 0x002EDC5C
		public ConfirmPolicyAction(TINationState proposingNation, TIFactionState guidingFaction, TIGameState target, TICouncilorState triggeringCouncilor, TIPolicyOption policy)
		{
			this.proposerID = proposingNation.ID;
			this.targetID = ((target == null) ? default(GameStateID) : target.ID);
			this.councilorID = ((triggeringCouncilor == null) ? default(GameStateID) : triggeringCouncilor.ID);
			this.guidingFactionID = ((guidingFaction == null) ? default(GameStateID) : guidingFaction.ID);
			this.policy = policy;
		}

		// Token: 0x0600649F RID: 25759 RVA: 0x002EFAE8 File Offset: 0x002EDCE8
		public override void Execute()
		{
			TINationState enactingNation = this.proposerID.GetState<TINationState>(false);
			TIGameState tigameState;
			this.targetID.TryGetState<TIGameState>(out tigameState, true);
			this.policy.OnConfirm(enactingNation, tigameState);
			if (!this.policy.HandledAtFactionLevel())
			{
				TICouncilorState ticouncilorState;
				this.councilorID.TryGetState<TICouncilorState>(out ticouncilorState, false);
				TIFactionState tifactionState;
				this.guidingFactionID.TryGetState<TIFactionState>(out tifactionState, true);
				TIPromptQueueState.RemovePromptStatic(enactingNation, tifactionState, ticouncilorState, "PromptSelectPolicy", 0);
				if (tifactionState != null && tifactionState.plannedPolicies.Count > 0 && !(this.policy is CancelOption))
				{
					PolicyOptionWithTarget policyOptionWithTarget = tifactionState.plannedPolicies.FirstOrDefault<PolicyOptionWithTarget>((PolicyOptionWithTarget x) => x.actingNation == enactingNation && x.policy == this.policy);
					tifactionState.plannedPolicies.Remove(policyOptionWithTarget);
				}
			}
		}

		// Token: 0x040046A8 RID: 18088
		private GameStateID targetID;

		// Token: 0x040046A9 RID: 18089
		private GameStateID proposerID;

		// Token: 0x040046AA RID: 18090
		private GameStateID guidingFactionID;

		// Token: 0x040046AB RID: 18091
		private GameStateID councilorID;

		// Token: 0x040046AC RID: 18092
		private TIPolicyOption policy;
	}
}
