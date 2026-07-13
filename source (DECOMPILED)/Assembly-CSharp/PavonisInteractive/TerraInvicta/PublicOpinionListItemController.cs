using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200087D RID: 2173
	public class PublicOpinionListItemController : MonoBehaviour
	{
		// Token: 0x06005127 RID: 20775 RVA: 0x0023A2A0 File Offset: 0x002384A0
		public void InitListItem(TIFactionState faction, FactionIdeology ideology)
		{
			if (faction != null)
			{
				this.factionColorImage.color = faction.template.color;
				this.factionGradientImage.sprite = GameControl.assetLoader.LoadAssetForSpriteAssignment(faction.template.gradientPath);
				this.factionNameText.SetText(faction.displayNameCapitalized);
				this.factionIconImage.sprite = faction.factionIcon256UI;
				this.factionIconImage2.sprite = faction.factionIcon256UI;
				this.factionObjectiveText.SetText(faction.ideology.ideologyStrPublicOpinion);
				this.factionObjectiveText.gameObject.SetActive(true);
			}
			else
			{
				this.factionNameText.SetText(GameStateManager.UndecidedIdeology().ideologyStrPublicOpinion);
				this.factionObjectiveText.SetText("");
				this.factionObjectiveText.gameObject.SetActive(false);
			}
			this.ideology = ideology;
			this.globalPercentageText.SetText("");
		}

		// Token: 0x06005128 RID: 20776 RVA: 0x0023A398 File Offset: 0x00238598
		public void UpdateListItem(string percentage)
		{
			this.globalPercentageText.SetText(percentage);
		}

		// Token: 0x040035AF RID: 13743
		public Image factionColorImage;

		// Token: 0x040035B0 RID: 13744
		public Image factionGradientImage;

		// Token: 0x040035B1 RID: 13745
		public Image factionIconImage;

		// Token: 0x040035B2 RID: 13746
		public Image factionIconImage2;

		// Token: 0x040035B3 RID: 13747
		public TMP_Text factionNameText;

		// Token: 0x040035B4 RID: 13748
		public TMP_Text factionObjectiveText;

		// Token: 0x040035B5 RID: 13749
		public TMP_Text globalPercentageText;

		// Token: 0x040035B6 RID: 13750
		public FactionIdeology ideology;
	}
}
