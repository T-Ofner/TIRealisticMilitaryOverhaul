using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008C0 RID: 2240
	public class TechsButtonListItemController : MonoBehaviour
	{
		// Token: 0x060055D6 RID: 21974 RVA: 0x00273107 File Offset: 0x00271307
		public void Init(ResearchScreenController controller)
		{
			this.controller = controller;
		}

		// Token: 0x060055D7 RID: 21975 RVA: 0x00273110 File Offset: 0x00271310
		public void UpdateListItem(TITechTemplate template)
		{
			this.SelectTechButtonText.SetText(Loc.T("UI.Science.SelectTechListText", new object[]
			{
				template.displayName,
				template.GetResearchCost(GameControl.control.activePlayer).ToString("N0"),
				TemplateManager.global.researchInlineSpritePath
			}));
			GameControl.assetLoader.LoadAssetForImageAssignment(template.GetCategoryIconPath(), this.SelectTechButtonImage);
			this.heldDataName = template.dataName;
			this.techTemplate = template;
			this.categorySortWeight = (float)(this.techTemplate.techCategory * (TechCategory)1000);
			this.categorySortWeight -= this.techTemplate.GetResearchCost(this.controller.activePlayer) / 1000f;
		}

		// Token: 0x060055D8 RID: 21976 RVA: 0x002731D8 File Offset: 0x002713D8
		public void OnLineClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.SetSelectedTechEntry(this.heldDataName);
		}

		// Token: 0x060055D9 RID: 21977 RVA: 0x002731F7 File Offset: 0x002713F7
		public void SetSelected(bool selected)
		{
			this.backgroundImage.sprite = (selected ? this.selectedBackground : this.defaultBackground);
		}

		// Token: 0x04003CC4 RID: 15556
		private ResearchScreenController controller;

		// Token: 0x04003CC5 RID: 15557
		public Button SelectTechButton;

		// Token: 0x04003CC6 RID: 15558
		public TMP_Text SelectTechButtonText;

		// Token: 0x04003CC7 RID: 15559
		public Image SelectTechButtonImage;

		// Token: 0x04003CC8 RID: 15560
		public TITechTemplate techTemplate;

		// Token: 0x04003CC9 RID: 15561
		public float categorySortWeight;

		// Token: 0x04003CCA RID: 15562
		[HideInInspector]
		public string heldDataName;

		// Token: 0x04003CCB RID: 15563
		[Header("Selection")]
		public Image backgroundImage;

		// Token: 0x04003CCC RID: 15564
		public Sprite defaultBackground;

		// Token: 0x04003CCD RID: 15565
		public Sprite selectedBackground;
	}
}
