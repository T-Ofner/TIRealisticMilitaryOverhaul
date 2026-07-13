using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A4D RID: 2637
	public class ChangeHabBio : PlayerAction
	{
		// Token: 0x0600647B RID: 25723 RVA: 0x002EF35D File Offset: 0x002ED55D
		public ChangeHabBio(TIHabState hab, string name, string customIcon = null)
		{
			this.habID = hab.ID;
			this.name = name;
			this.customIcon = customIcon;
		}

		// Token: 0x0600647C RID: 25724 RVA: 0x002EF380 File Offset: 0x002ED580
		public override void Execute()
		{
			TIHabState state = this.habID.GetState<TIHabState>(false);
			state.SetDisplayName(this.name);
			if (!string.IsNullOrEmpty(this.customIcon))
			{
				state.SetCustomIconString(this.customIcon);
				return;
			}
			state.SetCustomIconString(string.Empty);
		}

		// Token: 0x04004686 RID: 18054
		private GameStateID habID;

		// Token: 0x04004687 RID: 18055
		private string name;

		// Token: 0x04004688 RID: 18056
		private string customIcon;
	}
}
