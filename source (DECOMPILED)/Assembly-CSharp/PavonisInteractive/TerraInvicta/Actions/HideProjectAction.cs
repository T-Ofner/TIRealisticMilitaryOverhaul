using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A6D RID: 2669
	public class HideProjectAction : PlayerAction
	{
		// Token: 0x060064BF RID: 25791 RVA: 0x002F06B2 File Offset: 0x002EE8B2
		public HideProjectAction(TIFactionState faction, string projectDataName, bool setHidden)
		{
			this.factionID = faction.ID;
			this.projectDataName = projectDataName;
			this.setHidden = setHidden;
		}

		// Token: 0x060064C0 RID: 25792 RVA: 0x002F06D4 File Offset: 0x002EE8D4
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			if (this.setHidden)
			{
				state.SetProjectHidden(this.projectDataName);
				return;
			}
			state.SetProjectUnhidden(this.projectDataName);
		}

		// Token: 0x040046CE RID: 18126
		public GameStateID factionID;

		// Token: 0x040046CF RID: 18127
		public string projectDataName;

		// Token: 0x040046D0 RID: 18128
		public bool setHidden;
	}
}
