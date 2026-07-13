using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A68 RID: 2664
	public class DirectInvestAction : PlayerAction
	{
		// Token: 0x060064B2 RID: 25778 RVA: 0x002EFEEF File Offset: 0x002EE0EF
		public DirectInvestAction(TIFactionState faction, TINationState nation, Dictionary<PriorityType, float> plannedDirectInvestments)
		{
			this.plannedDirectInvestments = plannedDirectInvestments;
			this.factionID = faction.ID;
			this.nationID = nation.ID;
		}

		// Token: 0x060064B3 RID: 25779 RVA: 0x002EFF16 File Offset: 0x002EE116
		public DirectInvestAction(TIFactionState faction, TINationState nation, PriorityType priority, float IPs)
		{
			this.factionID = faction.ID;
			this.nationID = nation.ID;
			this.plannedDirectInvestments = new Dictionary<PriorityType, float>();
			this.plannedDirectInvestments.Add(priority, IPs);
		}

		// Token: 0x060064B4 RID: 25780 RVA: 0x002EFF50 File Offset: 0x002EE150
		public override void Execute()
		{
			TINationState state = this.nationID.GetState<TINationState>(false);
			TIFactionState state2 = this.factionID.GetState<TIFactionState>(false);
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			foreach (PriorityType priorityType in this.plannedDirectInvestments.Keys)
			{
				state.DirectInvestment(priorityType, this.plannedDirectInvestments[priorityType]);
				TIResourcesCost tiresourcesCost2 = state.InvestmentPointDirectPurchasePrice(priorityType, state2);
				tiresourcesCost2 = tiresourcesCost2.MultiplyCost(this.plannedDirectInvestments[priorityType]);
				tiresourcesCost.SumCosts_NoDuration(tiresourcesCost2);
			}
			tiresourcesCost.PayCost(state2, "Direct Invest");
			state.ProcessPrioritySpending();
			state.SetDataDirty();
		}

		// Token: 0x040046C3 RID: 18115
		private Dictionary<PriorityType, float> plannedDirectInvestments;

		// Token: 0x040046C4 RID: 18116
		private GameStateID factionID;

		// Token: 0x040046C5 RID: 18117
		private GameStateID nationID;
	}
}
