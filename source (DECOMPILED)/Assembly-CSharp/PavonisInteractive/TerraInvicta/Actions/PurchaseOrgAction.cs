using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A6F RID: 2671
	public class PurchaseOrgAction : PlayerAction
	{
		// Token: 0x060064C3 RID: 25795 RVA: 0x002F0771 File Offset: 0x002EE971
		public PurchaseOrgAction(TIOrgState org, TIFactionState faction, TICouncilorState councilor)
		{
			if (councilor != null)
			{
				this.councilorID = councilor.ID;
			}
			else
			{
				this.straightToPool = true;
			}
			this.orgID = org.ID;
			this.factionID = faction.ID;
		}

		// Token: 0x060064C4 RID: 25796 RVA: 0x002F07B0 File Offset: 0x002EE9B0
		public override void Execute()
		{
			TIOrgState state = this.orgID.GetState<TIOrgState>(false);
			this.factionID.GetState<TIFactionState>(false).PurchaseOrg(state.hasFactionbutNoCouncilor, state, this.straightToPool ? null : this.councilorID.GetState<TICouncilorState>(false), this.straightToPool);
		}

		// Token: 0x060064C5 RID: 25797 RVA: 0x002F07FF File Offset: 0x002EE9FF
		public TIOrgState GetOrg()
		{
			return this.orgID.GetState<TIOrgState>(false);
		}

		// Token: 0x060064C6 RID: 25798 RVA: 0x002F080D File Offset: 0x002EEA0D
		public bool HasAssignment()
		{
			return this.GetCouncilorAssignment() != null;
		}

		// Token: 0x060064C7 RID: 25799 RVA: 0x002F081B File Offset: 0x002EEA1B
		public TICouncilorState GetCouncilorAssignment()
		{
			return this.councilorID.GetState<TICouncilorState>(false);
		}

		// Token: 0x040046D4 RID: 18132
		private GameStateID factionID;

		// Token: 0x040046D5 RID: 18133
		private GameStateID councilorID;

		// Token: 0x040046D6 RID: 18134
		private GameStateID orgID;

		// Token: 0x040046D7 RID: 18135
		private bool straightToPool;
	}
}
