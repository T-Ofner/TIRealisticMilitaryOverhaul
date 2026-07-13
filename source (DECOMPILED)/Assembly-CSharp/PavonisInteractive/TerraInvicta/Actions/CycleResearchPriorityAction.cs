using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A60 RID: 2656
	public class CycleResearchPriorityAction : PlayerAction
	{
		// Token: 0x060064A2 RID: 25762 RVA: 0x002EFC3E File Offset: 0x002EDE3E
		public CycleResearchPriorityAction(TIFactionState faction, int slot, bool decrement = false)
		{
			this.factionID = faction.ID;
			this.slot = slot;
			this.decrement = decrement;
		}

		// Token: 0x060064A3 RID: 25763 RVA: 0x002EFC60 File Offset: 0x002EDE60
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			if (!this.decrement)
			{
				state.IncrementResearchPriority(this.slot);
			}
			else
			{
				state.DecrementResearchPriority(this.slot);
			}
			state.CompleteMilestone(CampaignMilestone.TutorialSetResearchPriority);
		}

		// Token: 0x040046B1 RID: 18097
		private GameStateID factionID;

		// Token: 0x040046B2 RID: 18098
		private int slot;

		// Token: 0x040046B3 RID: 18099
		private bool decrement;
	}
}
