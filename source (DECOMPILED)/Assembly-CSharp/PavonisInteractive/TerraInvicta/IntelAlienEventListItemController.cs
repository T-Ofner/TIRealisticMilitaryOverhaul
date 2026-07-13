using System;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200086D RID: 2157
	public class IntelAlienEventListItemController : MonoBehaviour
	{
		// Token: 0x06005092 RID: 20626 RVA: 0x00232890 File Offset: 0x00230A90
		public void UpdateListItem(NotificationSummaryItem summary)
		{
			this.item = summary;
			this.eventSummary.SetText(summary.itemSummary);
			if (!string.IsNullOrEmpty(summary.iconResource))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(summary.iconResource, this.icon);
				this.icon.enabled = true;
			}
			else
			{
				this.icon.enabled = false;
			}
			if (!string.IsNullOrEmpty(summary.iconBackgroundResource))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(summary.iconBackgroundResource, this.iconBackground);
				this.iconBackground.enabled = true;
				this.iconBackground.color = summary.backgroundColor;
				return;
			}
			this.iconBackground.enabled = false;
		}

		// Token: 0x06005093 RID: 20627 RVA: 0x00232940 File Offset: 0x00230B40
		public void OnClick()
		{
			if (this.item.gotoGameState != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
				World.Active.GetExistingManager<CanvasManager>().CloseActiveInfoScreen();
				TIRegionAlienEntityState ref_regionAlienEntity = this.item.gotoGameState.ref_regionAlienEntity;
				if (ref_regionAlienEntity == null || ref_regionAlienEntity.VisibleToFaction(GameControl.control.activePlayer))
				{
					TIUtilities.GotoGameState(this.item.gotoGameState, true, true, true, true, false, -1f);
					return;
				}
				TIUtilities.GotoGameState(this.item.gotoGameState.ref_region, true, true, true, true, false, -1f);
			}
		}

		// Token: 0x04003451 RID: 13393
		public Image icon;

		// Token: 0x04003452 RID: 13394
		public Image iconBackground;

		// Token: 0x04003453 RID: 13395
		public TMP_Text eventSummary;

		// Token: 0x04003454 RID: 13396
		private NotificationSummaryItem item;
	}
}
