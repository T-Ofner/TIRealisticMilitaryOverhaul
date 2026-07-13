using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000886 RID: 2182
	public class CouncilorsListItemController : MonoBehaviour
	{
		// Token: 0x0600516F RID: 20847 RVA: 0x0023BA2D File Offset: 0x00239C2D
		public void Init(TICouncilorState councilor)
		{
			this.councilor = councilor;
		}

		// Token: 0x06005170 RID: 20848 RVA: 0x0023BA38 File Offset: 0x00239C38
		public void UpdateListItem()
		{
			CouncilorView councilorView = new CouncilorView(this.councilor, GameControl.control.activePlayer);
			this.CouncilorName.SetText(councilorView.displayNameCurrent);
			this.CouncilorProfession.SetText(councilorView.councilorJobStringCurrent);
			if (councilorView.factionCurrent != null)
			{
				string factionIcon64Current = councilorView.factionIcon64Current;
				if (!string.IsNullOrEmpty(factionIcon64Current))
				{
					this.FactionImage.enabled = true;
					GameControl.assetLoader.LoadAssetForImageAssignment(factionIcon64Current, this.FactionImage);
				}
				else
				{
					this.FactionImage.enabled = false;
				}
			}
			else
			{
				this.FactionImage.enabled = false;
			}
			if (councilorView.HasMission)
			{
				TIMissionTemplate currentMissionTemplate = councilorView.currentMissionTemplate;
				string text = ((currentMissionTemplate != null) ? currentMissionTemplate.missionIconImagePath_Off : null) ?? string.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(text, this.CurrentMission);
					this.CurrentMission.enabled = true;
				}
				else
				{
					this.CurrentMission.enabled = false;
				}
			}
			else
			{
				this.CurrentMission.enabled = false;
			}
			this.CouncilorName.enabled = true;
			this.CouncilorProfession.enabled = true;
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x0023BB58 File Offset: 0x00239D58
		public void OnCouncilorButtonClicked()
		{
			SoundEffectController.PlaySelectSound(this.councilor);
			TIUtilities.GotoGameState(this.councilor, true, true, true);
			if (GeneralControlsController.UIPlayerInTargetingMode && GeneralControlsController.CurrentlyTargetingStateType(typeof(TICouncilorState)))
			{
				GameControl.eventManager.TriggerEvent(new CouncilorMapItemSelected(this.councilor), null, Array.Empty<object>());
			}
		}

		// Token: 0x0400360A RID: 13834
		private TICouncilorState councilor;

		// Token: 0x0400360B RID: 13835
		public Image FactionImage;

		// Token: 0x0400360C RID: 13836
		public TMP_Text CouncilorName;

		// Token: 0x0400360D RID: 13837
		public TMP_Text CouncilorProfession;

		// Token: 0x0400360E RID: 13838
		public Image CurrentMission;
	}
}
