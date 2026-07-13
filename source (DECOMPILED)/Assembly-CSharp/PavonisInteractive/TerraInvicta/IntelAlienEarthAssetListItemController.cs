using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200086C RID: 2156
	public class IntelAlienEarthAssetListItemController : MonoBehaviour
	{
		// Token: 0x0600508F RID: 20623 RVA: 0x002327DC File Offset: 0x002309DC
		public void UpdateListItem(TIRegionAlienEntityState asset)
		{
			this.asset = asset;
			this.icon.sprite = asset.GetIcon(GameControl.control.activePlayer);
			this.assetName.SetText(asset.GetDisplayName(GameControl.control.activePlayer));
			this.regionName.SetText(Loc.T("UI.Global.2IC", new object[]
			{
				asset.region.displayName,
				asset.region.nation.displayName
			}));
		}

		// Token: 0x06005090 RID: 20624 RVA: 0x00232862 File Offset: 0x00230A62
		public void OnClick()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			TIUtilities.GotoGameState(this.asset, true, true, true, true, false, -1f);
		}

		// Token: 0x0400344D RID: 13389
		public Image icon;

		// Token: 0x0400344E RID: 13390
		public TMP_Text assetName;

		// Token: 0x0400344F RID: 13391
		public TMP_Text regionName;

		// Token: 0x04003450 RID: 13392
		private TIRegionAlienEntityState asset;
	}
}
