using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200089E RID: 2206
	public class NotificationSummaryItemController : MonoBehaviour
	{
		// Token: 0x06005388 RID: 21384 RVA: 0x0025B708 File Offset: 0x00259908
		public void Initialize(NotificationSummaryItem summaryItem)
		{
			this.summaryItem = summaryItem;
		}

		// Token: 0x06005389 RID: 21385 RVA: 0x0025B714 File Offset: 0x00259914
		public void UpdateListItem()
		{
			this.summaryText.SetText(this.summaryItem.itemSummary);
			string iconResource = this.summaryItem.iconResource;
			string iconBackgroundResource = this.summaryItem.iconBackgroundResource;
			if (!string.IsNullOrEmpty(this.summaryItem.iconResource))
			{
				this.summaryIcon.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(iconResource, this.summaryIcon);
			}
			else
			{
				this.summaryIcon.enabled = false;
			}
			if (!string.IsNullOrEmpty(this.summaryItem.iconBackgroundResource))
			{
				this.iconBackgroundImage.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(iconBackgroundResource, this.iconBackgroundImage);
				this.iconBackgroundImage.color = this.summaryItem.backgroundColor;
				return;
			}
			this.iconBackgroundImage.enabled = false;
		}

		// Token: 0x0600538A RID: 21386 RVA: 0x0025B7E0 File Offset: 0x002599E0
		public void OnClicked()
		{
			if (this.summaryItem.gotoGameState != null && this.summaryItem.gotoGameState.exists)
			{
				SoundEffectController.PlaySelectSound(this.summaryItem.gotoGameState);
				TIUtilities.GotoGameState(this.summaryItem.gotoGameState, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x040039AD RID: 14765
		public NotificationSummaryItem summaryItem;

		// Token: 0x040039AE RID: 14766
		public TMP_Text summaryText;

		// Token: 0x040039AF RID: 14767
		public Image summaryIcon;

		// Token: 0x040039B0 RID: 14768
		public Image iconBackgroundImage;

		// Token: 0x040039B1 RID: 14769
		public Color iconBackgroundColor;

		// Token: 0x040039B2 RID: 14770
		public TIGameState gotoGameState;
	}
}
