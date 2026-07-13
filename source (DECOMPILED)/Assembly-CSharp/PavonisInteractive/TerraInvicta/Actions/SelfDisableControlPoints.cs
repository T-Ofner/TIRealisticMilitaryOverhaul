using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A82 RID: 2690
	public class SelfDisableControlPoints : PlayerAction
	{
		// Token: 0x060064EC RID: 25836 RVA: 0x002F1413 File Offset: 0x002EF613
		public SelfDisableControlPoints(TIFactionState faction, TINationState nation)
		{
			this.factionID = faction.ID;
			this.nationID = nation.ID;
		}

		// Token: 0x060064ED RID: 25837 RVA: 0x002F1434 File Offset: 0x002EF634
		public override void Execute()
		{
			TINationState state = this.nationID.GetState<TINationState>(false);
			TIFactionState state2 = this.factionID.GetState<TIFactionState>(false);
			state.SelfDisableControlPoints(state2);
		}

		// Token: 0x04004712 RID: 18194
		private GameStateID factionID;

		// Token: 0x04004713 RID: 18195
		private GameStateID nationID;
	}
}
