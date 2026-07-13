using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B7 RID: 2231
	public class CombinedResearchListItemController : MonoBehaviour
	{
		// Token: 0x0600551F RID: 21791 RVA: 0x0026A450 File Offset: 0x00268650
		public void Init(ResearchScreenController controller)
		{
			this.controller = controller;
		}

		// Token: 0x06005520 RID: 21792 RVA: 0x0026A459 File Offset: 0x00268659
		public void UpdateTechListItem(TITechTemplate template)
		{
			this.selectTechButtonText.text = template.displayName;
			GameControl.assetLoader.LoadAssetForImageAssignment(template.GetCategoryIconPath(), this.techIcon);
			this.heldDataName = template.dataName;
		}

		// Token: 0x06005521 RID: 21793 RVA: 0x0026A490 File Offset: 0x00268690
		public void UpdateProjectListItem(TIProjectTemplate template)
		{
			this.selectTechButtonText.text = TemplateManager.global.projectsInlineSpritePath + template.displayName;
			GameControl.assetLoader.LoadAssetForImageAssignment(template.GetCategoryIconPath(), this.techIcon);
			this.heldDataName = template.dataName;
		}

		// Token: 0x06005522 RID: 21794 RVA: 0x0026A4DF File Offset: 0x002686DF
		public void OnLineClicked()
		{
			this.controller.SetSelectedArchiveEntry(this.heldDataName);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
		}

		// Token: 0x06005523 RID: 21795 RVA: 0x0026A4FE File Offset: 0x002686FE
		public void SetSelected(bool selected)
		{
			this.backgroundImage.sprite = (selected ? this.selectedBackground : this.defaultBackground);
		}

		// Token: 0x04003B74 RID: 15220
		private ResearchScreenController controller;

		// Token: 0x04003B75 RID: 15221
		public Button selectTechButton;

		// Token: 0x04003B76 RID: 15222
		public TMP_Text selectTechButtonText;

		// Token: 0x04003B77 RID: 15223
		public Image techIcon;

		// Token: 0x04003B78 RID: 15224
		[HideInInspector]
		public string heldDataName;

		// Token: 0x04003B79 RID: 15225
		public Image backgroundImage;

		// Token: 0x04003B7A RID: 15226
		public Sprite defaultBackground;

		// Token: 0x04003B7B RID: 15227
		public Sprite selectedBackground;
	}
}
