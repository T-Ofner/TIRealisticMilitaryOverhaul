using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A4A RID: 2634
	public class ChangeArmyBio : PlayerAction
	{
		// Token: 0x06006475 RID: 25717 RVA: 0x002EF22B File Offset: 0x002ED42B
		public ChangeArmyBio(TIArmyState army, string name, string nameWithArticle)
		{
			this.armyID = army.ID;
			this.name = name;
			this.nameWithArticle = nameWithArticle;
			this.isMegafauna = army.AlienMegafaunaArmy;
		}

		// Token: 0x06006476 RID: 25718 RVA: 0x002EF25C File Offset: 0x002ED45C
		public override void Execute()
		{
			TIArmyState tiarmyState;
			if (this.isMegafauna)
			{
				tiarmyState = this.armyID.GetState<TIMegafaunaArmyState>(false);
			}
			else
			{
				tiarmyState = this.armyID.GetState<TIArmyState>(false);
			}
			if (tiarmyState != null)
			{
				tiarmyState.Rename(this.name, this.nameWithArticle);
			}
		}

		// Token: 0x0400467A RID: 18042
		private GameStateID armyID;

		// Token: 0x0400467B RID: 18043
		private string name;

		// Token: 0x0400467C RID: 18044
		private string nameWithArticle;

		// Token: 0x0400467D RID: 18045
		private bool isMegafauna;
	}
}
