using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A80 RID: 2688
	public class SelectProjectForDevelopmentAction : PlayerAction
	{
		// Token: 0x060064E8 RID: 25832 RVA: 0x002F1348 File Offset: 0x002EF548
		public SelectProjectForDevelopmentAction(TIFactionState faction, int slot, TIProjectTemplate projectTemplate)
		{
			this.factionID = faction.ID;
			this.slot = slot;
			this.projectTemplate = projectTemplate;
		}

		// Token: 0x060064E9 RID: 25833 RVA: 0x002F136C File Offset: 0x002EF56C
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			state.SetProjectInSlot(this.slot, this.projectTemplate);
			TIPromptQueueState.RemovePromptStatic(state, state, null, "PromptSelectProject", this.slot);
		}

		// Token: 0x0400470C RID: 18188
		private GameStateID factionID;

		// Token: 0x0400470D RID: 18189
		private int slot;

		// Token: 0x0400470E RID: 18190
		private TIProjectTemplate projectTemplate;
	}
}
