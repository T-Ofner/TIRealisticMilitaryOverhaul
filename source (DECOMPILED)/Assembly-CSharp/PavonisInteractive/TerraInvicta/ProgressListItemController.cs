using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200083E RID: 2110
	public class ProgressListItemController : MonoBehaviour
	{
		// Token: 0x06004C84 RID: 19588 RVA: 0x00206F38 File Offset: 0x00205138
		public void UpdateData(TIFactionState faction)
		{
			this.factionIcon.sprite = faction.factionIcon64;
			if (GameStateManager.PromptQueue().HasPrompt(faction, GameStateManager.MissionPhase(), null, "PromptSelectCouncilorMissions", 0))
			{
				this.statusBG.color = this.completeColor;
				this.statusCheck.enabled = true;
				return;
			}
			this.statusBG.color = this.incompleteColor;
			this.statusCheck.enabled = false;
		}

		// Token: 0x04002EBB RID: 11963
		public Image factionIcon;

		// Token: 0x04002EBC RID: 11964
		public Image statusBG;

		// Token: 0x04002EBD RID: 11965
		public Image statusCheck;

		// Token: 0x04002EBE RID: 11966
		public Color completeColor;

		// Token: 0x04002EBF RID: 11967
		public Color incompleteColor;
	}
}
