using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A67 RID: 2663
	public class DiplomacyTradeAction : PlayerAction
	{
		// Token: 0x060064B0 RID: 25776 RVA: 0x002EFE66 File Offset: 0x002EE066
		public DiplomacyTradeAction(TIFactionState sendingFaction, TIFactionState receivingFaction, TradeOffer sendingTrade, TradeOffer receivingTrade, float hateModifier)
		{
			this.sendingFactionID = sendingFaction.ID;
			this.receivingFactionID = receivingFaction.ID;
			this.sendingTrade = sendingTrade;
			this.receivingTrade = receivingTrade;
			this.tradeHateModifier = hateModifier;
		}

		// Token: 0x060064B1 RID: 25777 RVA: 0x002EFEA0 File Offset: 0x002EE0A0
		public override void Execute()
		{
			TIFactionState state = this.sendingFactionID.GetState<TIFactionState>(false);
			TIFactionState state2 = this.receivingFactionID.GetState<TIFactionState>(false);
			state.ProcessTrade(this.receivingTrade, this.tradeHateModifier, state2, true);
			state2.ProcessTrade(this.sendingTrade, this.tradeHateModifier, state, false);
		}

		// Token: 0x040046BE RID: 18110
		private GameStateID sendingFactionID;

		// Token: 0x040046BF RID: 18111
		private GameStateID receivingFactionID;

		// Token: 0x040046C0 RID: 18112
		private TradeOffer sendingTrade;

		// Token: 0x040046C1 RID: 18113
		private TradeOffer receivingTrade;

		// Token: 0x040046C2 RID: 18114
		private float tradeHateModifier;
	}
}
