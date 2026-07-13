using System;
using ModelShark;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008BA RID: 2234
	public class FactionContributionListItemController : MonoBehaviour
	{
		// Token: 0x0600552C RID: 21804 RVA: 0x0026A6B0 File Offset: 0x002688B0
		public void UpdateListItem(TIFactionState factionState, TechProgress currentTechProgress)
		{
			this.factionImage.sprite = factionState.factionIcon64UI;
			this.factionColor.color = factionState.template.color;
			this.factionContribution.text = currentTechProgress.factionContributions[factionState].ToString("N0");
			this.backgroundImage.sprite = ((factionState == currentTechProgress.GetExpectedWinner(false)) ? this.winnerHighlightBackground : this.defaultBackground);
			this.bonusTip.SetDelegate("BodyText", () => ResearchPanelController.TechCategoryTooltip(factionState, currentTechProgress.techTemplate));
		}

		// Token: 0x04003B85 RID: 15237
		public Image factionImage;

		// Token: 0x04003B86 RID: 15238
		public Image factionColor;

		// Token: 0x04003B87 RID: 15239
		public Image backgroundImage;

		// Token: 0x04003B88 RID: 15240
		public Sprite defaultBackground;

		// Token: 0x04003B89 RID: 15241
		public Sprite winnerHighlightBackground;

		// Token: 0x04003B8A RID: 15242
		public TMP_Text factionContribution;

		// Token: 0x04003B8B RID: 15243
		public TooltipTrigger bonusTip;
	}
}
