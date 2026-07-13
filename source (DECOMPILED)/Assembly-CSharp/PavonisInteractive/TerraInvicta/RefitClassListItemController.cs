using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200084A RID: 2122
	public class RefitClassListItemController : MonoBehaviour
	{
		// Token: 0x06004DCE RID: 19918 RVA: 0x00216974 File Offset: 0x00214B74
		public void Init(FleetsScreenController controller, TISpaceShipTemplate design, TISpaceShipTemplate newDesign, TISpaceShipState shipToRefit)
		{
			this.controller = controller;
			this.design = design;
			this.oldDesign = newDesign;
			this.shipToRefit = shipToRefit;
			if (this.defaultButtonSprite == null)
			{
				this.defaultButtonSprite = this.button.image.sprite;
			}
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x002169C4 File Offset: 0x00214BC4
		public void UpdateListItem()
		{
			base.gameObject.SetActive(true);
			this.shipClassName.SetText(this.design.fullClassName);
			this.role.SetText(this.design.roleStr);
			this.constructionCost.SetText(this.design.RefitResourceCost(null, this.oldDesign, true, true, this.shipToRefit).ToString("Relevant", false, false, null, false, FactionResource.None));
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x00216A40 File Offset: 0x00214C40
		public void OnListItemClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			if (this.controller != null)
			{
				this.controller.designToRefitTo = this.design;
				this.controller.originalShipTemplate = this.oldDesign;
				this.controller.SetSelectedShipClassFromClassList(this.design, false, null, false);
			}
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x00216AA0 File Offset: 0x00214CA0
		public void HighlightButtonAfterSelection(TISpaceShipTemplate selectedDesign)
		{
			this.idleButtonImage.sprite = ((this.design == selectedDesign) ? this.button.spriteState.pressedSprite : this.defaultButtonSprite);
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x00216ADC File Offset: 0x00214CDC
		public void DeSelectButton()
		{
			this.idleButtonImage.sprite = this.defaultButtonSprite;
		}

		// Token: 0x0400313A RID: 12602
		private FleetsScreenController controller;

		// Token: 0x0400313B RID: 12603
		public TMP_Text shipName;

		// Token: 0x0400313C RID: 12604
		public TMP_Text shipClassName;

		// Token: 0x0400313D RID: 12605
		public TMP_Text role;

		// Token: 0x0400313E RID: 12606
		public TMP_Text constructionCost;

		// Token: 0x0400313F RID: 12607
		private TISpaceShipTemplate design;

		// Token: 0x04003140 RID: 12608
		private TISpaceShipTemplate oldDesign;

		// Token: 0x04003141 RID: 12609
		private Sprite defaultButtonSprite;

		// Token: 0x04003142 RID: 12610
		public Image idleButtonImage;

		// Token: 0x04003143 RID: 12611
		public Button button;

		// Token: 0x04003144 RID: 12612
		public TISpaceShipState shipToRefit;
	}
}
