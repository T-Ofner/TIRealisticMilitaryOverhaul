using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A69 RID: 2665
	public class DismissCouncilorAction : PlayerAction
	{
		// Token: 0x060064B5 RID: 25781 RVA: 0x002F0018 File Offset: 0x002EE218
		public DismissCouncilorAction(TICouncilorState councilor, TIFactionState faction, TIFactionState dismissingFaction)
		{
			this.councilorID = councilor.ID;
			this.factionID = faction.ID;
			this.dismissingFactionID = dismissingFaction.ID;
		}

		// Token: 0x060064B6 RID: 25782 RVA: 0x002F0044 File Offset: 0x002EE244
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			TIFactionState state2 = this.dismissingFactionID.GetState<TIFactionState>(false);
			TICouncilorState state3 = this.councilorID.GetState<TICouncilorState>(false);
			state.DismissCouncilor(state3, state2);
		}

		// Token: 0x040046C6 RID: 18118
		private GameStateID councilorID;

		// Token: 0x040046C7 RID: 18119
		private GameStateID factionID;

		// Token: 0x040046C8 RID: 18120
		private GameStateID dismissingFactionID;
	}
}
