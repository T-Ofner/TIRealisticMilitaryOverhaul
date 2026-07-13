using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A42 RID: 2626
	public class ApplyPriorityPresetToControlPoint : PlayerAction
	{
		// Token: 0x06006465 RID: 25701 RVA: 0x002EEAA2 File Offset: 0x002ECCA2
		public ApplyPriorityPresetToControlPoint(TIControlPoint controlPoint, TIFactionState faction, string presetTemplateName)
		{
			this.controlPointID = controlPoint.ID;
			this.factionID = faction.ID;
			this.presetTemplateName = presetTemplateName;
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x002EEACC File Offset: 0x002ECCCC
		public override void Execute()
		{
			TIControlPoint state = this.controlPointID.GetState<TIControlPoint>(false);
			TIFactionState state2 = this.factionID.GetState<TIFactionState>(false);
			if (state.faction == state2)
			{
				state.nation.ApplyInvestmentTemplateToControlPoint(state.positionInNation, this.presetTemplateName);
			}
		}

		// Token: 0x04004663 RID: 18019
		private GameStateID controlPointID;

		// Token: 0x04004664 RID: 18020
		private GameStateID factionID;

		// Token: 0x04004665 RID: 18021
		private string presetTemplateName;
	}
}
