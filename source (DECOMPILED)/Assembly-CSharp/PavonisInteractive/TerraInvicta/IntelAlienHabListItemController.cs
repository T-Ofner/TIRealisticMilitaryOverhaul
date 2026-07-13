using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200086F RID: 2159
	public class IntelAlienHabListItemController : MonoBehaviour
	{
		// Token: 0x06005098 RID: 20632 RVA: 0x00232A60 File Offset: 0x00230C60
		public void UpdateListItem(TIHabState hab)
		{
			this.hab = hab;
			this.habName.SetText(Loc.T("UI.Intel.AlienHabDescription", new object[] { hab.displayName, hab.description }));
			this.habLocation.SetText(hab.LocationName);
		}

		// Token: 0x06005099 RID: 20633 RVA: 0x00232AB2 File Offset: 0x00230CB2
		public void OnClick()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			TIUtilities.GotoGameState(this.hab, true, true, true, true, false, -1f);
		}

		// Token: 0x04003458 RID: 13400
		public TMP_Text habName;

		// Token: 0x04003459 RID: 13401
		public TMP_Text habLocation;

		// Token: 0x0400345A RID: 13402
		private TIHabState hab;
	}
}
