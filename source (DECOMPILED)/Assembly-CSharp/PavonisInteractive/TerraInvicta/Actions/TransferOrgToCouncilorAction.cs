using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A98 RID: 2712
	public class TransferOrgToCouncilorAction : PlayerAction
	{
		// Token: 0x0600651B RID: 25883 RVA: 0x002F1CF5 File Offset: 0x002EFEF5
		public TransferOrgToCouncilorAction(TIOrgState org, TIFactionState faction, TICouncilorState councilorReceiving, TICouncilorState councilorGiving)
		{
			this.councilorReceivingID = councilorReceiving.ID;
			this.councilorGivingID = councilorGiving.ID;
			this.orgID = org.ID;
			this.factionID = faction.ID;
		}

		// Token: 0x0600651C RID: 25884 RVA: 0x002F1D30 File Offset: 0x002EFF30
		public override void Execute()
		{
			TIOrgState state = this.orgID.GetState<TIOrgState>(false);
			this.factionID.GetState<TIFactionState>(false).TransferOrgToCouncilor(state, this.councilorReceivingID.GetState<TICouncilorState>(false), this.councilorGivingID.GetState<TICouncilorState>(false));
		}

		// Token: 0x0400474F RID: 18255
		private GameStateID factionID;

		// Token: 0x04004750 RID: 18256
		private GameStateID councilorReceivingID;

		// Token: 0x04004751 RID: 18257
		private GameStateID councilorGivingID;

		// Token: 0x04004752 RID: 18258
		private GameStateID orgID;
	}
}
