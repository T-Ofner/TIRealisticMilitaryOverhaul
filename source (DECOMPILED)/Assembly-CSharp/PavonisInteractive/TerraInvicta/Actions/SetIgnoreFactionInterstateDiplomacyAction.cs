using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A8A RID: 2698
	public class SetIgnoreFactionInterstateDiplomacyAction : PlayerAction
	{
		// Token: 0x060064FD RID: 25853 RVA: 0x002F170E File Offset: 0x002EF90E
		public SetIgnoreFactionInterstateDiplomacyAction(TIFactionState actingFaction, TIFactionState targetFaction, bool ignore)
		{
			this.actingFactionID = actingFaction.ID;
			this.targetFactionID = targetFaction.ID;
			this.ignore = ignore;
		}

		// Token: 0x060064FE RID: 25854 RVA: 0x002F1738 File Offset: 0x002EF938
		public override void Execute()
		{
			TIFactionState state = this.actingFactionID.GetState<TIFactionState>(false);
			TIFactionState state2 = this.targetFactionID.GetState<TIFactionState>(false);
			if (this.ignore)
			{
				state.ignoreInterstateDiplomacy.AddUnique(state2);
				return;
			}
			state.ignoreInterstateDiplomacy.Remove(state2);
		}

		// Token: 0x04004725 RID: 18213
		private GameStateID actingFactionID;

		// Token: 0x04004726 RID: 18214
		private GameStateID targetFactionID;

		// Token: 0x04004727 RID: 18215
		private bool ignore;
	}
}
