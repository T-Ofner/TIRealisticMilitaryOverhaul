using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A88 RID: 2696
	public class SetDefaultPriorityPresetTemplate : PlayerAction
	{
		// Token: 0x060064F9 RID: 25849 RVA: 0x002F1668 File Offset: 0x002EF868
		public SetDefaultPriorityPresetTemplate(TIFactionState faction, string presetTemplateName)
		{
			this.factionID = faction.ID;
			this.presetTemplateName = presetTemplateName;
		}

		// Token: 0x060064FA RID: 25850 RVA: 0x002F1683 File Offset: 0x002EF883
		public override void Execute()
		{
			this.factionID.GetState<TIFactionState>(false).SetDefaultPreset(this.presetTemplateName);
		}

		// Token: 0x04004720 RID: 18208
		private GameStateID factionID;

		// Token: 0x04004721 RID: 18209
		private string presetTemplateName;
	}
}
