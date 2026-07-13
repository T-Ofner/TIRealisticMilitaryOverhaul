using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000624 RID: 1572
	public class MilestoneComplete : GameEvent
	{
		// Token: 0x0600281C RID: 10268 RVA: 0x000D91C5 File Offset: 0x000D73C5
		public MilestoneComplete(CampaignMilestone milestone, TIFactionState faction)
		{
			this.milestone = milestone;
			this.faction = faction;
		}

		// Token: 0x04001DF4 RID: 7668
		public CampaignMilestone milestone;

		// Token: 0x04001DF5 RID: 7669
		public TIFactionState faction;
	}
}
