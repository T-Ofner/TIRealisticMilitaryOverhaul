using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200084C RID: 2124
	public class ShipConstructionQueueListItemController : MonoBehaviour
	{
		// Token: 0x06004DDE RID: 19934 RVA: 0x00216FFB File Offset: 0x002151FB
		public void Init(ShipyardGridItemController gridController, Sprite defaultSprite)
		{
			this.gridController = gridController;
			if (this.defaultButtonSprite == null)
			{
				this.defaultButtonSprite = defaultSprite;
			}
		}

		// Token: 0x06004DDF RID: 19935 RVA: 0x0021701C File Offset: 0x0021521C
		public void UpdateListItem(ShipConstructionQueueItem item, int position)
		{
			this.item = item;
			if (position == 0)
			{
				this.className.SetText(Loc.T("UI.Fleets.LeadQueueItem", new object[]
				{
					item.shipDesign.fullClassName,
					item.daysToCompletion.ToString("N0")
				}));
			}
			else
			{
				this.className.SetText(Loc.T("UI.Fleets.OtherQueueItem", new object[]
				{
					item.shipDesign.fullClassName,
					item.resourcesCost.completionTime_days.ToString("N0")
				}));
			}
			this.earthImage.enabled = item.resourcesCost.GetSingleCostValue(FactionResource.Boost) > 0f;
			this.HighlightButtonAfterSelection(this.gridController.controller.constructionManagerSelectedQueueItem);
		}

		// Token: 0x06004DE0 RID: 19936 RVA: 0x002170E9 File Offset: 0x002152E9
		public void OnClickLine()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.gridController.SetSelectedQueueItem(this.item);
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x00217108 File Offset: 0x00215308
		public void HighlightButtonAfterSelection(ShipConstructionQueueItem selectedItem)
		{
			this.idleButtonImage.sprite = ((selectedItem == this.item) ? this.button.spriteState.pressedSprite : this.defaultButtonSprite);
		}

		// Token: 0x0400315E RID: 12638
		private ShipyardGridItemController gridController;

		// Token: 0x0400315F RID: 12639
		public Image earthImage;

		// Token: 0x04003160 RID: 12640
		public TMP_Text className;

		// Token: 0x04003161 RID: 12641
		private ShipConstructionQueueItem item;

		// Token: 0x04003162 RID: 12642
		public Image idleButtonImage;

		// Token: 0x04003163 RID: 12643
		private Sprite defaultButtonSprite;

		// Token: 0x04003164 RID: 12644
		public Button button;
	}
}
