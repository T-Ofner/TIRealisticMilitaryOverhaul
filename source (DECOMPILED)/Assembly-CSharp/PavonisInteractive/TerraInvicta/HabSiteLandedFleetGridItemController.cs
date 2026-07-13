using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000596 RID: 1430
	internal class HabSiteLandedFleetGridItemController : MonoBehaviour
	{
		// Token: 0x06002679 RID: 9849 RVA: 0x000D17F0 File Offset: 0x000CF9F0
		public void UpdateFleetGridItem(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
			this.typedFactionIcon.sprite = fleet.icon;
			this.TT.SetDelegate("BodyText", () => fleet.GetDisplayName(GameControl.control.activePlayer));
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x000D1848 File Offset: 0x000CFA48
		public void OnClickFleetIcon()
		{
			if (this.fleet != null && this.fleet.exists)
			{
				AudioManager.PlayOneShot((this.fleet.faction == GameControl.control.activePlayer) ? "event:/SFX/UI_SFX/trig_SFX_MyFleetSelect" : (this.fleet.faction.IsAlienFaction ? "event:/SFX/UI_SFX/trig_SFX_AlienFleetSelect" : "event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect"), false, false);
				TIUtilities.GotoGameState(this.fleet, false, true, true, false, false, -1f);
				SpaceObjectSelection.BlockSelectionFrame();
			}
		}

		// Token: 0x04001C4B RID: 7243
		public Image typedFactionIcon;

		// Token: 0x04001C4C RID: 7244
		public TooltipTrigger TT;

		// Token: 0x04001C4D RID: 7245
		private TISpaceFleetState fleet;
	}
}
