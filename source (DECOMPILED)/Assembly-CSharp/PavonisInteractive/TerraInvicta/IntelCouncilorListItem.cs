using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000871 RID: 2161
	public class IntelCouncilorListItem : MonoBehaviour
	{
		// Token: 0x060050A1 RID: 20641 RVA: 0x00232BD0 File Offset: 0x00230DD0
		public void Initialize(TICouncilorState councilor, IntelScreenController parentController)
		{
			this.councilor = councilor;
			this.parentController = parentController;
		}

		// Token: 0x060050A2 RID: 20642 RVA: 0x00232BE0 File Offset: 0x00230DE0
		public void UpdateListItem()
		{
			CouncilorView viewofCouncilor = GameControl.control.activePlayer.GetViewofCouncilor(this.councilor);
			this.councilorName.SetText(viewofCouncilor.displayNameCurrent);
			this.councilorJob.SetText(viewofCouncilor.councilorJobStringCurrent);
			this.location.SetText(viewofCouncilor.associatedLocationString);
			string activeMissionIcon = viewofCouncilor.GetActiveMissionIcon();
			if (!string.IsNullOrEmpty(activeMissionIcon))
			{
				this.missionIcon.enabled = true;
				GameControl.assetLoader.LoadAssetForImageAssignment(activeMissionIcon, this.missionIcon);
			}
			else
			{
				this.missionIcon.enabled = false;
			}
			this.tooltip.SetDelegate("BodyText", () => this.councilor.VisibleSummary(GameControl.control.activePlayer));
			this.tooltip.enabled = viewofCouncilor.councilorJobCurrent != null;
		}

		// Token: 0x060050A3 RID: 20643 RVA: 0x00232CA8 File Offset: 0x00230EA8
		public void OnIntelCouncilorListItemClicked()
		{
			if (!TIGameState.Valid(this.councilor) || this.councilor.faction == null || this.councilor.status == CouncilorStatus.Dead)
			{
				return;
			}
			if (GameControl.control.activePlayer.HasIntelOnCouncilorBasicData(this.councilor))
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
				this.parentController.CloseInfoScreen(false);
				TIUtilities.GotoGameState(GameControl.control.activePlayer.GetViewofCouncilor(this.councilor), true, false, true, true);
			}
		}

		// Token: 0x04003463 RID: 13411
		public TMP_Text councilorName;

		// Token: 0x04003464 RID: 13412
		public TMP_Text councilorJob;

		// Token: 0x04003465 RID: 13413
		public Image missionIcon;

		// Token: 0x04003466 RID: 13414
		public TMP_Text location;

		// Token: 0x04003467 RID: 13415
		public TooltipTrigger tooltip;

		// Token: 0x04003468 RID: 13416
		private TICouncilorState councilor;

		// Token: 0x04003469 RID: 13417
		private IntelScreenController parentController;
	}
}
