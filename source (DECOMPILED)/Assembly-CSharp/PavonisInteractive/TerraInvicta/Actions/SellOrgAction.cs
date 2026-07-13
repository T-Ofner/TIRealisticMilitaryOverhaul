using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A83 RID: 2691
	public class SellOrgAction : PlayerAction
	{
		// Token: 0x060064EE RID: 25838 RVA: 0x002F1460 File Offset: 0x002EF660
		public SellOrgAction(TIOrgState org, TIFactionState council, TICouncilorState councilor = null)
		{
			this.orgID = org.ID;
			this.councilID = council.ID;
			if (councilor != null)
			{
				this.councilorID = councilor.ID;
				return;
			}
			this.poolSell = true;
		}

		// Token: 0x060064EF RID: 25839 RVA: 0x002F14A0 File Offset: 0x002EF6A0
		public override void Execute()
		{
			TIFactionState state = this.councilID.GetState<TIFactionState>(false);
			TIOrgState state2 = this.orgID.GetState<TIOrgState>(false);
			if (!this.poolSell)
			{
				state.SellOrg(state2, this.councilorID.GetState<TICouncilorState>(false));
				return;
			}
			state.SellOrg(state2, null);
		}

		// Token: 0x060064F0 RID: 25840 RVA: 0x002F14EB File Offset: 0x002EF6EB
		public TIOrgState GetOrg()
		{
			return this.orgID.GetState<TIOrgState>(false);
		}

		// Token: 0x04004714 RID: 18196
		private GameStateID councilID;

		// Token: 0x04004715 RID: 18197
		private GameStateID councilorID;

		// Token: 0x04004716 RID: 18198
		private GameStateID orgID;

		// Token: 0x04004717 RID: 18199
		private bool poolSell;
	}
}
