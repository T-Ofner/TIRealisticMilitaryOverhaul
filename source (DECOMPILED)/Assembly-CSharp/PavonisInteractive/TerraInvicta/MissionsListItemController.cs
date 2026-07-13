using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000831 RID: 2097
	public class MissionsListItemController : MonoBehaviour
	{
		// Token: 0x06004BCC RID: 19404 RVA: 0x001FEBFC File Offset: 0x001FCDFC
		public void SetListItem(TIMissionTemplate missionTemplate, TICouncilorState councilor, int totalCouncilorsWithMission = -1, bool automateMode = false, bool disableLineSeparator = false)
		{
			this.councilorState = councilor;
			this.missionTemplate = missionTemplate;
			StringBuilder stringBuilder = new StringBuilder(missionTemplate.displayName);
			if (missionTemplate.primaryResource != FactionResource.None)
			{
				stringBuilder.Append(TIUtilities.InlineResourceStr(missionTemplate.primaryResource));
			}
			if (totalCouncilorsWithMission >= 0)
			{
				this.councilorsWithMissionCount.text = totalCouncilorsWithMission.ToString();
				this.councilorsWithMissionCount.gameObject.SetActive(true);
			}
			this.missionName.text = stringBuilder.ToString();
			GameControl.assetLoader.LoadAssetForImageAssignment(missionTemplate.missionIconImagePath_Off, this.missionIcon);
			this.missionDescription.SetText("BodyText", missionTemplate.descriptionWithTiming);
			if (councilor != null)
			{
				TIOrgState tiorgState = councilor.OrgGrantingMission(missionTemplate, true);
				if (tiorgState != null)
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(tiorgState.orgIconPath, this.sourceIcon);
					this.sourceIcon.enabled = true;
				}
				else
				{
					this.sourceIcon.enabled = false;
				}
			}
			else
			{
				this.sourceIcon.enabled = false;
			}
			if (automateMode)
			{
				Toggle toggle = this.automateSettingsToggle;
				if (toggle != null)
				{
					toggle.gameObject.SetActive(missionTemplate.allowedForAutoDefense);
				}
				Toggle toggle2 = this.automateSettingsToggle;
				if (toggle2 != null)
				{
					toggle2.SetIsOnWithoutNotify(!councilor.missionsExcludedFromDefenseMode.Contains(missionTemplate.dataName));
				}
			}
			else
			{
				Toggle toggle3 = this.automateSettingsToggle;
				if (toggle3 != null)
				{
					toggle3.gameObject.SetActive(false);
				}
			}
			this.lineSeparator.enabled = !disableLineSeparator;
			this.headerBackgroundObject.enabled = false;
			this.councilorsWithMissionIcon.gameObject.SetActive(false);
			this.missionDescription.enabled = true;
			this.councilorsWithMissionToolTip.enabled = false;
		}

		// Token: 0x06004BCD RID: 19405 RVA: 0x001FEDA0 File Offset: 0x001FCFA0
		public void SetListItem(CouncilorAttribute attribute, TICouncilorState councilor, TIMissionTemplate missionTemplate = null, bool isHeader = false, bool isFirstHeader = false)
		{
			Toggle toggle = this.automateSettingsToggle;
			if (toggle != null)
			{
				toggle.gameObject.SetActive(false);
			}
			string text = GameControl.control.activePlayer.template.genericCouncilorIcon;
			string text2 = GameControl.control.activePlayer.factionIcon64path;
			if (councilor.faction != null)
			{
				text = councilor.faction.template.genericCouncilorIcon;
				text2 = councilor.faction.factionIcon64path;
			}
			this.councilorsWithMissionIcon.gameObject.SetActive(isFirstHeader);
			this.councilorsWithMissionToolTip.enabled = isFirstHeader;
			if (isFirstHeader)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(text, this.councilorsWithMissionIcon);
				this.councilorsWithMissionToolTip.SetText("BodyText", Loc.T("UI.Councilor.TotalCouncilorsWithMission"));
			}
			if (attribute == CouncilorAttribute.None)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (missionTemplate != null && missionTemplate.baseMission)
				{
					stringBuilder.Append(Loc.T("UI.Global.Common"));
				}
				else
				{
					stringBuilder.Append(Loc.T("UI.Councilor.Uncontested"));
				}
				this.missionName.text = stringBuilder.ToString();
				GameControl.assetLoader.LoadAssetForImageAssignment(text2, this.missionIcon);
				this.missionDescription.enabled = false;
			}
			else
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(Loc.T(new StringBuilder("UI.Global.").Append(attribute.ToString()).ToString()));
				this.missionName.text = stringBuilder2.ToString();
				GameControl.assetLoader.LoadAssetForImageAssignment(TIUtilities.PathAttributeIcon(attribute), this.missionIcon);
				this.missionDescription.SetText("BodyText", Loc.T(new StringBuilder("UI.Councilor.").Append(attribute.ToString()).Append("Tip").ToString()));
				this.missionDescription.enabled = true;
			}
			this.lineSeparator.enabled = !isFirstHeader && !isHeader;
			this.headerBackgroundObject.enabled = isFirstHeader || isHeader;
			this.councilorsWithMissionCount.gameObject.SetActive(false);
			this.sourceIcon.enabled = false;
		}

		// Token: 0x06004BCE RID: 19406 RVA: 0x001FEFB4 File Offset: 0x001FD1B4
		public void SetSimpleListItem(TIMissionTemplate missionTemplate, TICouncilorState councilor)
		{
			StringBuilder stringBuilder = new StringBuilder(missionTemplate.displayName);
			if (missionTemplate.primaryAttackerStat != CouncilorAttribute.None)
			{
				stringBuilder.Append(TIUtilities.InlineAttributeStr(missionTemplate.primaryAttackerStat));
			}
			if (missionTemplate.primaryResource != FactionResource.None)
			{
				stringBuilder.Append(TIUtilities.InlineResourceStr(missionTemplate.primaryResource));
			}
			this.missionName.text = stringBuilder.ToString();
			GameControl.assetLoader.LoadAssetForImageAssignment(missionTemplate.missionIconImagePath_Off, this.missionIcon);
			this.missionDescription.SetText("BodyText", missionTemplate.descriptionWithTiming);
			if (!(councilor != null))
			{
				this.sourceIcon.enabled = false;
				return;
			}
			TIOrgState tiorgState = councilor.OrgGrantingMission(missionTemplate, true);
			if (tiorgState != null)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(tiorgState.orgIconPath, this.sourceIcon);
				this.sourceIcon.enabled = true;
				return;
			}
			this.sourceIcon.enabled = false;
		}

		// Token: 0x06004BCF RID: 19407 RVA: 0x001FF095 File Offset: 0x001FD295
		public void OnToggleAutomateMode()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.councilorState.ToggleDefenseModeMission(this.missionTemplate, this.automateSettingsToggle.isOn);
		}

		// Token: 0x04002D8B RID: 11659
		public Image missionIcon;

		// Token: 0x04002D8C RID: 11660
		public TMP_Text missionName;

		// Token: 0x04002D8D RID: 11661
		public TooltipTrigger missionDescription;

		// Token: 0x04002D8E RID: 11662
		public Image sourceIcon;

		// Token: 0x04002D8F RID: 11663
		public TMP_Text councilorsWithMissionCount;

		// Token: 0x04002D90 RID: 11664
		public Image councilorsWithMissionIcon;

		// Token: 0x04002D91 RID: 11665
		public Image lineSeparator;

		// Token: 0x04002D92 RID: 11666
		public Image headerBackgroundObject;

		// Token: 0x04002D93 RID: 11667
		public Toggle automateSettingsToggle;

		// Token: 0x04002D94 RID: 11668
		public TooltipTrigger councilorsWithMissionToolTip;

		// Token: 0x04002D95 RID: 11669
		private TICouncilorState councilorState;

		// Token: 0x04002D96 RID: 11670
		private TIMissionTemplate missionTemplate;

		// Token: 0x04002D97 RID: 11671
		public bool inAutomateMode;
	}
}
