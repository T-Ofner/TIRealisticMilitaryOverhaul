using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A81 RID: 2689
	public class SelectTechAction : PlayerAction
	{
		// Token: 0x060064EA RID: 25834 RVA: 0x002F13AB File Offset: 0x002EF5AB
		public SelectTechAction(TIFactionState councilState, int slot, TITechTemplate techTemplate)
		{
			this.councilID = councilState.ID;
			this.slot = slot;
			this.techTemplate = techTemplate;
		}

		// Token: 0x060064EB RID: 25835 RVA: 0x002F13D0 File Offset: 0x002EF5D0
		public override void Execute()
		{
			TIGameState state = this.councilID.GetState<TIFactionState>(false);
			TIGlobalResearchState tiglobalResearchState = GameStateManager.FindGameState<TIGlobalResearchState>();
			tiglobalResearchState.AssignNewTechToSlot(this.techTemplate, this.slot);
			TIPromptQueueState.RemovePromptStatic(state, tiglobalResearchState, null, "PromptSelectTech", this.slot);
		}

		// Token: 0x0400470F RID: 18191
		private GameStateID councilID;

		// Token: 0x04004710 RID: 18192
		private int slot;

		// Token: 0x04004711 RID: 18193
		private TITechTemplate techTemplate;
	}
}
