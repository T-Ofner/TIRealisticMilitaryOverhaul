using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A6A RID: 2666
	public class FavorProjectAction : PlayerAction
	{
		// Token: 0x060064B7 RID: 25783 RVA: 0x002F007E File Offset: 0x002EE27E
		public FavorProjectAction(TIFactionState faction, string projectDataName, bool setFavored)
		{
			this.factionID = faction.ID;
			this.projectDataName = projectDataName;
			this.setFavored = setFavored;
		}

		// Token: 0x060064B8 RID: 25784 RVA: 0x002F00A0 File Offset: 0x002EE2A0
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			if (this.setFavored)
			{
				state.SetProjectFavored(this.projectDataName);
				return;
			}
			state.SetProjectUnfavored(this.projectDataName);
		}

		// Token: 0x040046C9 RID: 18121
		public GameStateID factionID;

		// Token: 0x040046CA RID: 18122
		public string projectDataName;

		// Token: 0x040046CB RID: 18123
		public bool setFavored;
	}
}
