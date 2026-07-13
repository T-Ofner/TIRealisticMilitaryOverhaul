using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A99 RID: 2713
	public class TransferOrgToFactionPoolAction : PlayerAction
	{
		// Token: 0x0600651D RID: 25885 RVA: 0x002F1D74 File Offset: 0x002EFF74
		public TransferOrgToFactionPoolAction(TIOrgState org, TICouncilorState councilor)
		{
			this.orgID = org.ID;
			this.councilorID = councilor.ID;
		}

		// Token: 0x0600651E RID: 25886 RVA: 0x002F1D94 File Offset: 0x002EFF94
		public override void Execute()
		{
			TICouncilorState state = this.councilorID.GetState<TICouncilorState>(false);
			TIOrgState state2 = this.orgID.GetState<TIOrgState>(false);
			state.faction.AddOrgToFactionPool(state2, state);
		}

		// Token: 0x0600651F RID: 25887 RVA: 0x002F1DC8 File Offset: 0x002EFFC8
		public TIOrgState GetOrg()
		{
			return this.orgID.GetState<TIOrgState>(false);
		}

		// Token: 0x06006520 RID: 25888 RVA: 0x002F1DD6 File Offset: 0x002EFFD6
		public TICouncilorState GetCouncilorAssignment()
		{
			return this.councilorID.GetState<TICouncilorState>(false);
		}

		// Token: 0x04004753 RID: 18259
		private GameStateID councilorID;

		// Token: 0x04004754 RID: 18260
		private GameStateID orgID;
	}
}
