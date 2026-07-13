using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A90 RID: 2704
	public class SetResearchPriorityAction : PlayerAction
	{
		// Token: 0x06006509 RID: 25865 RVA: 0x002F1957 File Offset: 0x002EFB57
		public SetResearchPriorityAction(TIFactionState faction, int slot, int value)
		{
			this.factionID = faction.ID;
			this.slot = slot;
			this.value = value;
		}

		// Token: 0x0600650A RID: 25866 RVA: 0x002F1979 File Offset: 0x002EFB79
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			state.SetResearchPriority(this.slot, this.value);
			state.CompleteMilestone(CampaignMilestone.TutorialSetResearchPriority);
		}

		// Token: 0x04004739 RID: 18233
		private GameStateID factionID;

		// Token: 0x0400473A RID: 18234
		private int slot;

		// Token: 0x0400473B RID: 18235
		private int value;
	}
}
