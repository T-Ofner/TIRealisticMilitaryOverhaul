using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008BF RID: 2239
	public class TechSearchListItemController : MonoBehaviour
	{
		// Token: 0x060055D2 RID: 21970 RVA: 0x00273058 File Offset: 0x00271258
		public void UpdateItem(ResearchScreenController controller, ChildTechGridItemController techTreeItem)
		{
			this.controller = controller;
			this.techInTree = techTreeItem;
			this.techIcon.sprite = this.techInTree.techIcon.sprite;
			this.techName.SetText(this.techInTree.techName.text);
			base.gameObject.SetActive(true);
			techTreeItem.UpdateTooltip();
			this.techTooltip.SetText("BodyText", techTreeItem.toolTipString);
		}

		// Token: 0x060055D3 RID: 21971 RVA: 0x002730D1 File Offset: 0x002712D1
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x060055D4 RID: 21972 RVA: 0x002730DF File Offset: 0x002712DF
		public void OnClickSearchResult(int treeType)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.GotoSearchItem(this.techInTree, (ResearchScreenController.techTreeType)treeType);
		}

		// Token: 0x04003CBF RID: 15551
		private ResearchScreenController controller;

		// Token: 0x04003CC0 RID: 15552
		private ChildTechGridItemController techInTree;

		// Token: 0x04003CC1 RID: 15553
		public Image techIcon;

		// Token: 0x04003CC2 RID: 15554
		public TMP_Text techName;

		// Token: 0x04003CC3 RID: 15555
		public TooltipTrigger techTooltip;
	}
}
