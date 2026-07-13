using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A79 RID: 2681
	public class SavePriorityPresetTemplateAction : PlayerAction
	{
		// Token: 0x060064DA RID: 25818 RVA: 0x002F0C54 File Offset: 0x002EEE54
		public SavePriorityPresetTemplateAction(TIFactionState faction, TIPriorityPresetTemplate presetTemplate)
		{
			this.factionID = faction.ID;
			this.presetTemplate = presetTemplate;
		}

		// Token: 0x060064DB RID: 25819 RVA: 0x002F0C6F File Offset: 0x002EEE6F
		public override void Execute()
		{
			this.factionID.GetState<TIFactionState>(false).SaveCustomPresetDesign(this.presetTemplate);
		}

		// Token: 0x040046F0 RID: 18160
		public GameStateID factionID;

		// Token: 0x040046F1 RID: 18161
		public TIPriorityPresetTemplate presetTemplate;
	}
}
