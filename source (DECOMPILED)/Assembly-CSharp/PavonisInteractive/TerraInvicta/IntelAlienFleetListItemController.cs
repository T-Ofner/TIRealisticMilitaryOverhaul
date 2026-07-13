using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200086E RID: 2158
	public class IntelAlienFleetListItemController : MonoBehaviour
	{
		// Token: 0x06005095 RID: 20629 RVA: 0x002329E8 File Offset: 0x00230BE8
		public void UpdateListItem(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
			this.fleetName.SetText(fleet.GetDisplayName(GameControl.control.activePlayer));
			this.location.SetText(fleet.GetLocationDescription(GameControl.control.activePlayer, true, false));
		}

		// Token: 0x06005096 RID: 20630 RVA: 0x00232A34 File Offset: 0x00230C34
		public void OnClick()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			TIUtilities.GotoGameState(this.fleet, true, true, true, true, false, -1f);
		}

		// Token: 0x04003455 RID: 13397
		public TMP_Text fleetName;

		// Token: 0x04003456 RID: 13398
		private TISpaceFleetState fleet;

		// Token: 0x04003457 RID: 13399
		public TMP_Text location;
	}
}
