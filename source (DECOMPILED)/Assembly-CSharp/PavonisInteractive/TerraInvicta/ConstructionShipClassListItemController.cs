using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000842 RID: 2114
	public class ConstructionShipClassListItemController : MonoBehaviour
	{
		// Token: 0x06004C94 RID: 19604 RVA: 0x00207C4B File Offset: 0x00205E4B
		public void Init(FleetsScreenController controller, TISpaceShipTemplate design)
		{
			this.controller = controller;
			this.design = design;
			if (this.defaultButtonSprite == null)
			{
				this.defaultButtonSprite = this.button.image.sprite;
			}
		}

		// Token: 0x06004C95 RID: 19605 RVA: 0x00207C80 File Offset: 0x00205E80
		public void UpdateListItem()
		{
			this.shipClassName.SetText(this.design.fullClassName);
			this.role.SetText(this.design.roleStr);
			this.constructionCost.SetText(this.design.spaceResourceConstructionCost(false, null, true, false, false).ToString("Relevant", false, false, null, false, FactionResource.None));
		}

		// Token: 0x06004C96 RID: 19606 RVA: 0x00207CE3 File Offset: 0x00205EE3
		public void OnListItemClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.SetSelectedShipClassFromClassList(this.design, false, null, false);
		}

		// Token: 0x06004C97 RID: 19607 RVA: 0x00207D08 File Offset: 0x00205F08
		public void HighlightButtonAfterSelection(TISpaceShipTemplate selectedDesign)
		{
			this.idleButtonImage.sprite = ((this.design == selectedDesign) ? this.button.spriteState.pressedSprite : this.defaultButtonSprite);
		}

		// Token: 0x06004C98 RID: 19608 RVA: 0x00207D44 File Offset: 0x00205F44
		public void DeSelectButton()
		{
			this.idleButtonImage.sprite = this.defaultButtonSprite;
		}

		// Token: 0x04002F1A RID: 12058
		private FleetsScreenController controller;

		// Token: 0x04002F1B RID: 12059
		public TMP_Text shipClassName;

		// Token: 0x04002F1C RID: 12060
		public TMP_Text role;

		// Token: 0x04002F1D RID: 12061
		public TMP_Text constructionCost;

		// Token: 0x04002F1E RID: 12062
		private TISpaceShipTemplate design;

		// Token: 0x04002F1F RID: 12063
		private Sprite defaultButtonSprite;

		// Token: 0x04002F20 RID: 12064
		public Image idleButtonImage;

		// Token: 0x04002F21 RID: 12065
		public Button button;
	}
}
