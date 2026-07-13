using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A4B RID: 2635
	public class ChangeCouncilorBio : PlayerAction
	{
		// Token: 0x06006477 RID: 25719 RVA: 0x002EF2A8 File Offset: 0x002ED4A8
		public ChangeCouncilorBio(TICouncilorState councilor, string givenName, string familyName, TICouncilorAppearanceTemplate appearanceTemplate, TICouncilorVoiceTemplate voiceTemplate)
		{
			this.councilorID = councilor.ID;
			this.appearanceTemplateDataName = appearanceTemplate.dataName;
			this.voiceTemplateDataName = voiceTemplate.dataName;
			this.givenName = givenName;
			this.familyName = familyName;
		}

		// Token: 0x06006478 RID: 25720 RVA: 0x002EF2E4 File Offset: 0x002ED4E4
		public override void Execute()
		{
			this.councilorID.GetState<TICouncilorState>(false).UpdateBiographicalInformation(this.givenName, this.familyName, TemplateManager.Find<TICouncilorAppearanceTemplate>(this.appearanceTemplateDataName, false), TemplateManager.Find<TICouncilorVoiceTemplate>(this.voiceTemplateDataName, false));
		}

		// Token: 0x0400467E RID: 18046
		private GameStateID councilorID;

		// Token: 0x0400467F RID: 18047
		private string givenName;

		// Token: 0x04004680 RID: 18048
		private string familyName;

		// Token: 0x04004681 RID: 18049
		private string appearanceTemplateDataName;

		// Token: 0x04004682 RID: 18050
		private string voiceTemplateDataName;
	}
}
