using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A65 RID: 2661
	public class DeletePriorityPresetTemplateAction : PlayerAction
	{
		// Token: 0x060064AC RID: 25772 RVA: 0x002EFDFE File Offset: 0x002EDFFE
		public DeletePriorityPresetTemplateAction(TIFactionState faction, TIPriorityPresetTemplate presetTemplate)
		{
			this.factionID = faction.ID;
			this.presetTemplate = presetTemplate;
		}

		// Token: 0x060064AD RID: 25773 RVA: 0x002EFE19 File Offset: 0x002EE019
		public override void Execute()
		{
			this.factionID.GetState<TIFactionState>(false).DeleteCustomPresetDesign(this.presetTemplate);
		}

		// Token: 0x040046BA RID: 18106
		public GameStateID factionID;

		// Token: 0x040046BB RID: 18107
		public TIPriorityPresetTemplate presetTemplate;
	}
}
