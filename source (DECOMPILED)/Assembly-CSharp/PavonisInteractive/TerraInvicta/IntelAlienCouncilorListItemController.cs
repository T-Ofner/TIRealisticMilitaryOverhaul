using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200086B RID: 2155
	public class IntelAlienCouncilorListItemController : MonoBehaviour
	{
		// Token: 0x0600508C RID: 20620 RVA: 0x00232700 File Offset: 0x00230900
		public void UpdateListItem(CouncilorView councilor)
		{
			this.councilor = councilor;
			if (councilor.portraitPath != null)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(councilor.portraitPath, this.councilorImage);
				this.councilorImage.enabled = true;
			}
			else
			{
				this.councilorImage.enabled = false;
			}
			this.councilorName.SetText(councilor.displayNameMemory);
			this.councilorLocation.SetText(councilor.associatedLocationString);
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600508D RID: 20621 RVA: 0x00232780 File Offset: 0x00230980
		public void OnClick()
		{
			if (GameControl.control.activePlayer.HasIntelOnCouncilorBasicData(this.councilor.councilor))
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
				TIUtilities.GotoGameState(this.councilor, true, false, true, true);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x04003449 RID: 13385
		public Image councilorImage;

		// Token: 0x0400344A RID: 13386
		public TMP_Text councilorName;

		// Token: 0x0400344B RID: 13387
		public TMP_Text councilorLocation;

		// Token: 0x0400344C RID: 13388
		private CouncilorView councilor;
	}
}
