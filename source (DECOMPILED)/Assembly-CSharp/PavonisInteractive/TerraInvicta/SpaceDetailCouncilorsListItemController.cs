using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008D0 RID: 2256
	public class SpaceDetailCouncilorsListItemController : MonoBehaviour
	{
		// Token: 0x06005633 RID: 22067 RVA: 0x00275BAC File Offset: 0x00273DAC
		public void SetListItem(TICouncilorState councilor, bool showProfession)
		{
			this.councilor = councilor;
			this.councilorView = new CouncilorView(councilor, GameControl.control.activePlayer);
			this.CouncilorName.SetText(this.councilorView.displayNameCurrent);
			if (showProfession)
			{
				this.CouncilorProfession.SetText(this.councilorView.councilorJobStringCurrent);
			}
			else
			{
				this.CouncilorProfession.SetText(this.councilorView.locationString(false));
			}
			if (this.councilorView.factionCurrent != null)
			{
				if (!string.IsNullOrEmpty(this.councilorView.factionIcon64Current))
				{
					this.FactionImage.enabled = true;
					GameControl.assetLoader.LoadAssetForImageAssignment(this.councilorView.factionIcon64Current, this.FactionImage);
				}
				else
				{
					this.FactionImage.enabled = false;
				}
			}
			else
			{
				this.FactionImage.sprite = null;
				this.FactionImage.enabled = false;
			}
			if (this.councilorView.HasMission)
			{
				TIMissionTemplate currentMissionTemplate = this.councilorView.currentMissionTemplate;
				if (string.IsNullOrEmpty(((currentMissionTemplate != null) ? currentMissionTemplate.missionIconImagePath_Off : null) ?? string.Empty))
				{
					this.CurrentMission.enabled = false;
					string text = "Missing Mission icon for ";
					TIMissionTemplate currentMissionTemplate2 = this.councilorView.currentMissionTemplate;
					Log.Warn(text + ((currentMissionTemplate2 != null) ? currentMissionTemplate2.displayName : null), Array.Empty<object>());
				}
				else
				{
					this.CurrentMission.enabled = true;
					GameControl.assetLoader.LoadAssetForImageAssignment(this.councilorView.currentMissionTemplate.missionIconImagePath_Off, this.CurrentMission);
				}
				this.CurrentMission.enabled = true;
				return;
			}
			this.CurrentMission.sprite = null;
			this.CurrentMission.enabled = false;
		}

		// Token: 0x06005634 RID: 22068 RVA: 0x00275D54 File Offset: 0x00273F54
		public void SetListItem(TIOfficerState officer)
		{
			this.CouncilorName.SetText(officer.displayName);
			this.CouncilorProfession.SetText(officer.template.displayName);
			GameControl.assetLoader.LoadAssetForImageAssignment(officer.GetIconPath(), this.FactionImage);
			this.FactionImage.enabled = true;
			this.CurrentMission.sprite = null;
			this.CurrentMission.enabled = false;
		}

		// Token: 0x06005635 RID: 22069 RVA: 0x00275DC4 File Offset: 0x00273FC4
		public void OnCouncilorButtonClicked()
		{
			if (this.councilor != null)
			{
				SoundEffectController.PlaySelectSound(this.councilor);
				if (this.councilor.faction == GameControl.control.activePlayer)
				{
					TIUtilities.GotoGameState(this.councilor, false, true, true);
					return;
				}
				TIUtilities.GotoGameState(this.councilorView, GameControl.control.activePlayer.HasIntelOnCouncilorLocation(this.councilor), false, true, true);
			}
		}

		// Token: 0x04003D44 RID: 15684
		private TICouncilorState councilor;

		// Token: 0x04003D45 RID: 15685
		public Image FactionImage;

		// Token: 0x04003D46 RID: 15686
		public TMP_Text CouncilorName;

		// Token: 0x04003D47 RID: 15687
		public TMP_Text CouncilorProfession;

		// Token: 0x04003D48 RID: 15688
		public Image CurrentMission;

		// Token: 0x04003D49 RID: 15689
		private CouncilorView councilorView;
	}
}
