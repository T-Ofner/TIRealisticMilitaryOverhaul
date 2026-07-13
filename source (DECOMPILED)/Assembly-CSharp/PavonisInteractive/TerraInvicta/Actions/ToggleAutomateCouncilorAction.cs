using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A96 RID: 2710
	public class ToggleAutomateCouncilorAction : PlayerAction
	{
		// Token: 0x06006517 RID: 25879 RVA: 0x002F1C53 File Offset: 0x002EFE53
		public ToggleAutomateCouncilorAction(TICouncilorState councilor, bool setting)
		{
			this.councilorID = councilor.ID;
			this.setting = setting;
		}

		// Token: 0x06006518 RID: 25880 RVA: 0x002F1C6E File Offset: 0x002EFE6E
		public override void Execute()
		{
			this.councilorID.GetState<TICouncilorState>(false).SetPermanentDefenseMode(this.setting);
		}

		// Token: 0x0400474B RID: 18251
		private GameStateID councilorID;

		// Token: 0x0400474C RID: 18252
		private bool setting;
	}
}
