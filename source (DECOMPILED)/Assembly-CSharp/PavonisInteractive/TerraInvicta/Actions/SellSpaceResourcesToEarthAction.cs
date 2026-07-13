using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A84 RID: 2692
	public class SellSpaceResourcesToEarthAction : PlayerAction
	{
		// Token: 0x060064F1 RID: 25841 RVA: 0x002F14F9 File Offset: 0x002EF6F9
		public SellSpaceResourcesToEarthAction(TIFactionState faction, Dictionary<FactionResource, int> plannedSales)
		{
			this.plannedSales = plannedSales;
			this.factionID = faction.ID;
		}

		// Token: 0x060064F2 RID: 25842 RVA: 0x002F1514 File Offset: 0x002EF714
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			foreach (KeyValuePair<FactionResource, int> keyValuePair in this.plannedSales)
			{
				tiresourcesCost.AddCost(keyValuePair.Key, (float)keyValuePair.Value, true);
				tiresourcesCost.AddCost(FactionResource.Money, (float)keyValuePair.Value * -TIGlobalValuesState.GlobalValues.GetModifiedResourceMarketValueForSelling(state, keyValuePair.Key), true);
			}
			tiresourcesCost.PayCost(state, "Sell Space Resources To Earth");
			TIGlobalValuesState.GlobalValues.ModifyMarketValuesForResourceSale(this.plannedSales);
		}

		// Token: 0x04004718 RID: 18200
		private Dictionary<FactionResource, int> plannedSales;

		// Token: 0x04004719 RID: 18201
		private GameStateID factionID;
	}
}
