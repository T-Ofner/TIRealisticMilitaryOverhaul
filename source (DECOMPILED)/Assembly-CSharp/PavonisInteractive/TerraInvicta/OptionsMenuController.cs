using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F9 RID: 2297
	public class OptionsMenuController : MenuController
	{
		// Token: 0x060057C5 RID: 22469 RVA: 0x00282A98 File Offset: 0x00280C98
		private void OnEnable()
		{
			this.isInitializing = true;
			this.LoadLocalizedText();
			OptionsMenuController.optionsMenuOpen = true;
			this.waypointAngleSnapDropdown.value = TIPlayerProfileManager.GetIntByKey("WaypointSnapAngleIndex", this.waypointAngleSnapDropdown.value);
			this.maxShipsInCombatSlider.maxValue = (float)TemplateManager.global.maxShipsAllowedInCombat;
			this.maxShipsInCombatSlider.value = (float)TIPlayerProfileManager.GetIntByKey("MaxShipsInCombat", (int)this.maxShipsInCombatSlider.value);
			this.tooltipDelayPrimarySlider.value = TIPlayerProfileManager.GetFloatByKey("TooltipDelayPrimary", this.tooltipDelayPrimarySlider.value) * 20f;
			this.tooltipDelaySupplementalSlider.value = TIPlayerProfileManager.GetFloatByKey("TooltipDelaySupplemental", this.tooltipDelaySupplementalSlider.value) * 20f;
			this.languageSelection.options.Clear();
			this.saveChanges = false;
			this.customCursorToggle.isOn = TIPlayerProfileManager.usingWindowsCursor;
			this.missionPhaseSummaryStartsOpen.isOn = TIPlayerProfileManager.missionPhaseReportStartOpen;
			this.unpauseAfterMissionAssignment.isOn = TIPlayerProfileManager.unpauseAfterMissionAssignment;
			this.alertSpaceTimerToggle.isOn = TIPlayerProfileManager.alertSpaceTimerNotifications;
			this.monthlyIncomeToggle.isOn = TIPlayerProfileManager.showMonthlyIncomes;
			this.compressSavesToggle.isOn = TIPlayerProfileManager.compressSaves;
			this.displaySystemClockToggle.isOn = TIPlayerProfileManager.displaySystemClock;
			this.assignmentPhaseCouncilorCameraFocusToggle.isOn = TIPlayerProfileManager.assignmentPhaseCouncilorCameraFocus;
			this.cycleNextCouncilorWhenAssigningMissionsToggle.isOn = TIPlayerProfileManager.cycleNextCouncilorWhenAssigningMissions;
			this.showHighSpeedOrbitTrailsToggle.isOn = TIPlayerProfileManager.showHighSpeedOrbitTrails;
			this.showEarthLightsToggle.isOn = TIPlayerProfileManager.showEarthLights;
			this.saveChanges = true;
			if (GameControl.initialized && GameControl.control != null)
			{
				if (TIGlobalValuesState.isTutorialActive)
				{
					this.resetTutorialButton.SetActive(true);
				}
				else
				{
					this.resetTutorialButton.SetActive(false);
				}
			}
			this.SetLanguageDropdownOptions();
			this.isInitializing = false;
		}

		// Token: 0x060057C6 RID: 22470 RVA: 0x00282C6C File Offset: 0x00280E6C
		public void OnDisable()
		{
			OptionsMenuController.optionsMenuOpen = false;
		}

		// Token: 0x060057C7 RID: 22471 RVA: 0x00282C74 File Offset: 0x00280E74
		private void Start()
		{
			if (this.inGame)
			{
				base.GetComponent<CanvasGroup>().blocksRaycasts = true;
				base.GetComponent<CanvasGroup>().interactable = true;
			}
		}

		// Token: 0x060057C8 RID: 22472 RVA: 0x00282C98 File Offset: 0x00280E98
		public void LoadLocalizedText()
		{
			if (this.optionsHeader != null)
			{
				this.optionsHeader.SetText(Loc.T("UI.Options.Settings"));
			}
			if (this.graphicsHeader != null)
			{
				this.graphicsHeader.SetText(Loc.T("UI.Options.Graphics"));
			}
			if (this.controlsHeader != null)
			{
				this.controlsHeader.SetText(Loc.T("UI.Options.Controls"));
			}
			if (this.audioHeader != null)
			{
				this.audioHeader.SetText(Loc.T("UI.Options.Audio"));
			}
			if (this.gameplayHeader != null)
			{
				this.gameplayHeader.SetText(Loc.T("UI.Options.Gameplay"));
			}
			if (this.languageTitle != null)
			{
				this.languageTitle.SetText(Loc.T("UI.Options.Language"));
			}
			if (this.waypointSnapAngleTitle != null)
			{
				this.waypointSnapAngleTitle.SetText(Loc.T("UI.Options.WaypointAngleSnap"));
			}
			if (this.cursorToggleTitle != null)
			{
				this.cursorToggleTitle.SetText(Loc.T("UI.Options.DefaultCursor"));
			}
			if (this.missionPhaseReportToggleTitle != null)
			{
				this.missionPhaseReportToggleTitle.SetText(Loc.T("UI.Options.MissionPhaseSummary"));
			}
			if (this.unpauseAfterMissionAssignmentTitle != null)
			{
				this.unpauseAfterMissionAssignmentTitle.SetText(Loc.T("UI.Options.UnpauseAfterMissionAssignments"));
			}
			if (this.maxShipsInCombatTitle != null)
			{
				this.maxShipsInCombatTitle.SetText(Loc.T("UI.Options.MaxShipsInCombat"));
			}
			if (this.tooltipDelayPrimaryTitle != null)
			{
				this.tooltipDelayPrimaryTitle.SetText(Loc.T("UI.Options.TooltipDelayPrimary"));
			}
			if (this.tooltipDelaySupplementalTitle != null)
			{
				this.tooltipDelaySupplementalTitle.SetText(Loc.T("UI.Options.TooltipDelaySupplemental"));
			}
			if (this.alertSpaceTimerTitle != null)
			{
				this.alertSpaceTimerTitle.SetText(Loc.T("UI.Options.AlertSpaceTimer"));
			}
			if (this.toggleMonthlyIncomeTimerTitle != null)
			{
				this.toggleMonthlyIncomeTimerTitle.SetText(Loc.T("UI.Options.ToggleMonthlyIncomes"));
			}
			if (this.toggleCompressSavesTitle != null)
			{
				this.toggleCompressSavesTitle.SetText(Loc.T("UI.Options.CompressSaves"));
			}
			if (this.toggleDisplaySystemClockTitle != null)
			{
				this.toggleDisplaySystemClockTitle.SetText(Loc.T("UI.Options.SystemClock"));
			}
			if (this.assignmentPhaseCouncilorCameraFocusToggleTitle != null)
			{
				this.assignmentPhaseCouncilorCameraFocusToggleTitle.SetText(Loc.T("UI.Options.AssignmentPhaseCameraFocus"));
			}
			if (this.cycleNextCouncilorWhenAssigningMissionsToggleTitle != null)
			{
				this.cycleNextCouncilorWhenAssigningMissionsToggleTitle.SetText(Loc.T("UI.Options.AssignmentPhaseCouncilorCycle"));
			}
			if (this.showHighSpeedOrbitTrailsToggleTitle != null)
			{
				this.showHighSpeedOrbitTrailsToggleTitle.SetText(Loc.T("UI.Options.ShowHighSpeedOrbitTrails"));
			}
			if (this.showEarthLightsToggleTitle != null)
			{
				this.showEarthLightsToggleTitle.SetText(Loc.T("UI.Options.ShowEarthLights"));
			}
			if (this.maxShipsInCombatValue != null)
			{
				TMP_Text tmp_Text = this.maxShipsInCombatValue;
				Slider slider = this.maxShipsInCombatSlider;
				tmp_Text.text = ((slider != null) ? slider.value.ToString() : null);
			}
		}

		// Token: 0x060057C9 RID: 22473 RVA: 0x00282FB8 File Offset: 0x002811B8
		public void HandleLanguageSelectionInput(int index)
		{
			for (int i = 0; i < this._templates.Count; i++)
			{
				if (i == index)
				{
					Loc.SetLanguage(this._templates[i].dataName);
					TIPlayerProfileManager.SavePlayerConfig();
					this.SetLanguageDropdownOptions();
					return;
				}
			}
		}

		// Token: 0x060057CA RID: 22474 RVA: 0x00283004 File Offset: 0x00281204
		private void SetLanguageDropdownOptions()
		{
			this.languageSelection.options.Clear();
			TILocalizationTemplate[] allTemplates = TemplateManager.GetAllTemplates<TILocalizationTemplate>(true);
			for (int i = 0; i < allTemplates.Length; i++)
			{
				if (allTemplates[i].active)
				{
					TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData
					{
						text = allTemplates[i].displayNameCurrentForStartScreen()
					};
					this.languageSelection.options.Add(optionData);
					this._templates.Add(allTemplates[i]);
					if (allTemplates[i].dataName == Loc.CurrentLanguage)
					{
						this.languageSelection.SetValueWithoutNotify(i);
						this.languageSelection.captionText.text = allTemplates[i].displayNameCurrentForStartScreen();
					}
				}
			}
		}

		// Token: 0x060057CB RID: 22475 RVA: 0x002830AC File Offset: 0x002812AC
		public void ChangedWaypointAngleSnap(bool dirty = false)
		{
			TIPlayerProfileManager.waypointAngleSnap = int.Parse(this.waypointAngleSnapDropdown.options[this.waypointAngleSnapDropdown.value].text);
			TIPlayerProfileManager.waypointAngleSnapIndex = this.waypointAngleSnapDropdown.value;
			if (this.initSnapAngle)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
			this.initSnapAngle = true;
		}

		// Token: 0x060057CC RID: 22476 RVA: 0x00283108 File Offset: 0x00281308
		public void ChangedCursorSetting()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.usingWindowsCursor = this.customCursorToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
			if (this.customCursorToggle.isOn)
			{
				TIInputManager.SetCursor(null, false);
				return;
			}
			TIInputManager.SetDefaultCursor(true);
		}

		// Token: 0x060057CD RID: 22477 RVA: 0x00283161 File Offset: 0x00281361
		public void ChangedMissionPhaseReportSetting()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.missionPhaseReportStartOpen = this.missionPhaseSummaryStartsOpen.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057CE RID: 22478 RVA: 0x00283194 File Offset: 0x00281394
		public void ChangedUnpauseAfterMissionAssignmentSetting()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.unpauseAfterMissionAssignment = this.unpauseAfterMissionAssignment.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057CF RID: 22479 RVA: 0x002831C8 File Offset: 0x002813C8
		public void ChangedAlertSpaceTimerSetting()
		{
			TIPlayerProfileManager.alertSpaceTimerNotifications = this.alertSpaceTimerToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
			if (GameControl.control.activePlayer != null)
			{
				GameControl.control.activePlayer.alertSpaceTimerNotifications = this.alertSpaceTimerToggle.isOn;
			}
		}

		// Token: 0x060057D0 RID: 22480 RVA: 0x00283220 File Offset: 0x00281420
		public void ChangedMonthlyIncomeSetting()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.showMonthlyIncomes = this.monthlyIncomeToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
			if (GameControl.control.activePlayer != null)
			{
				GameControl.control.activePlayer.showMonthlyIncomesInTopBarAndIntel = this.monthlyIncomeToggle.isOn;
				GameControl.eventManager.TriggerEvent(new FactionResourcesUpdated(GameControl.control.activePlayer), null, new object[] { GameControl.control.activePlayer });
			}
		}

		// Token: 0x060057D1 RID: 22481 RVA: 0x002832B8 File Offset: 0x002814B8
		public void ChangedCompressSavesSetting()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.compressSaves = this.compressSavesToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
			if (this.loadMenuController != null)
			{
				this.loadMenuController.saveList.PopulateList();
			}
			if (this.saveMenuController != null)
			{
				this.saveMenuController.saveList.PopulateList();
			}
			if (this.startMenuController != null)
			{
				this.startMenuController.RefreshContinueButton();
			}
		}

		// Token: 0x060057D2 RID: 22482 RVA: 0x0028334C File Offset: 0x0028154C
		public void ChangedMaxShipsInCombat()
		{
			this.maxShipsInCombatValue.text = this.maxShipsInCombatSlider.value.ToString();
			TIPlayerProfileManager.maxShipsInCombat = (int)this.maxShipsInCombatSlider.value;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057D3 RID: 22483 RVA: 0x00283398 File Offset: 0x00281598
		public void ChangedTooltipDelayPrimary()
		{
			this.tooltipDelayPrimaryValue.text = (this.tooltipDelayPrimarySlider.value * 0.05f).ToString();
			TIPlayerProfileManager.tooltipDelayPrimary = this.tooltipDelayPrimarySlider.value * 0.05f;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057D4 RID: 22484 RVA: 0x002833EC File Offset: 0x002815EC
		public void ChangedTooltipDelaySupplemental()
		{
			this.tooltipDelaySupplementalValue.text = (this.tooltipDelaySupplementalSlider.value * 0.05f).ToString();
			TIPlayerProfileManager.tooltipDelaySupplemental = this.tooltipDelaySupplementalSlider.value * 0.05f;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057D5 RID: 22485 RVA: 0x00283440 File Offset: 0x00281640
		public void ChangedDisplaySystemClock()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.displaySystemClock = this.displaySystemClockToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057D6 RID: 22486 RVA: 0x00283473 File Offset: 0x00281673
		public void ChangedAssignmentPhaseCameraFocus()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.assignmentPhaseCouncilorCameraFocus = this.assignmentPhaseCouncilorCameraFocusToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057D7 RID: 22487 RVA: 0x002834A6 File Offset: 0x002816A6
		public void ChangedAssignmentPhaseCouncilorCycle()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.cycleNextCouncilorWhenAssigningMissions = this.cycleNextCouncilorWhenAssigningMissionsToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057D8 RID: 22488 RVA: 0x002834D9 File Offset: 0x002816D9
		public void ChangedShowHighSpeedOrbitTrails()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.showHighSpeedOrbitTrails = this.showHighSpeedOrbitTrailsToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057D9 RID: 22489 RVA: 0x0028350C File Offset: 0x0028170C
		public void ChangedShowEarthLights()
		{
			if (!this.isInitializing)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			TIPlayerProfileManager.showEarthLights = this.showEarthLightsToggle.isOn;
			if (this.saveChanges)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x060057DA RID: 22490 RVA: 0x0028353F File Offset: 0x0028173F
		public void PlayOptionsToggleAudio()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}

		// Token: 0x060057DB RID: 22491 RVA: 0x0028354D File Offset: 0x0028174D
		public void PlayOptionsTabAudio()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SwitchTabInTabbedPane", false, true);
		}

		// Token: 0x04003F46 RID: 16198
		public LoadMenuController loadMenuController;

		// Token: 0x04003F47 RID: 16199
		public SaveMenuController saveMenuController;

		// Token: 0x04003F48 RID: 16200
		public StartMenuController startMenuController;

		// Token: 0x04003F49 RID: 16201
		public GameObject resetTutorialButton;

		// Token: 0x04003F4A RID: 16202
		public Slider maxShipsInCombatSlider;

		// Token: 0x04003F4B RID: 16203
		public Slider tooltipDelayPrimarySlider;

		// Token: 0x04003F4C RID: 16204
		public Slider tooltipDelaySupplementalSlider;

		// Token: 0x04003F4D RID: 16205
		public TMP_Dropdown languageSelection;

		// Token: 0x04003F4E RID: 16206
		public TMP_Dropdown waypointAngleSnapDropdown;

		// Token: 0x04003F4F RID: 16207
		[Header("Toggles")]
		public Toggle missionPhaseSummaryStartsOpen;

		// Token: 0x04003F50 RID: 16208
		public Toggle customCursorToggle;

		// Token: 0x04003F51 RID: 16209
		public Toggle unpauseAfterMissionAssignment;

		// Token: 0x04003F52 RID: 16210
		public Toggle alertSpaceTimerToggle;

		// Token: 0x04003F53 RID: 16211
		public Toggle monthlyIncomeToggle;

		// Token: 0x04003F54 RID: 16212
		public Toggle compressSavesToggle;

		// Token: 0x04003F55 RID: 16213
		public Toggle displaySystemClockToggle;

		// Token: 0x04003F56 RID: 16214
		public Toggle assignmentPhaseCouncilorCameraFocusToggle;

		// Token: 0x04003F57 RID: 16215
		public Toggle cycleNextCouncilorWhenAssigningMissionsToggle;

		// Token: 0x04003F58 RID: 16216
		public Toggle showHighSpeedOrbitTrailsToggle;

		// Token: 0x04003F59 RID: 16217
		public Toggle showEarthLightsToggle;

		// Token: 0x04003F5A RID: 16218
		[Header("Text Labels")]
		public TMP_Text languageTitle;

		// Token: 0x04003F5B RID: 16219
		public TMP_Text waypointSnapAngleTitle;

		// Token: 0x04003F5C RID: 16220
		public TMP_Text cursorToggleTitle;

		// Token: 0x04003F5D RID: 16221
		public TMP_Text missionPhaseReportToggleTitle;

		// Token: 0x04003F5E RID: 16222
		public TMP_Text unpauseAfterMissionAssignmentTitle;

		// Token: 0x04003F5F RID: 16223
		public TMP_Text maxShipsInCombatTitle;

		// Token: 0x04003F60 RID: 16224
		public TMP_Text tooltipDelayPrimaryTitle;

		// Token: 0x04003F61 RID: 16225
		public TMP_Text tooltipDelaySupplementalTitle;

		// Token: 0x04003F62 RID: 16226
		public TMP_Text alertSpaceTimerTitle;

		// Token: 0x04003F63 RID: 16227
		public TMP_Text toggleMonthlyIncomeTimerTitle;

		// Token: 0x04003F64 RID: 16228
		public TMP_Text toggleCompressSavesTitle;

		// Token: 0x04003F65 RID: 16229
		public TMP_Text toggleDisplaySystemClockTitle;

		// Token: 0x04003F66 RID: 16230
		public TMP_Text assignmentPhaseCouncilorCameraFocusToggleTitle;

		// Token: 0x04003F67 RID: 16231
		public TMP_Text cycleNextCouncilorWhenAssigningMissionsToggleTitle;

		// Token: 0x04003F68 RID: 16232
		public TMP_Text showHighSpeedOrbitTrailsToggleTitle;

		// Token: 0x04003F69 RID: 16233
		public TMP_Text showEarthLightsToggleTitle;

		// Token: 0x04003F6A RID: 16234
		public TMP_Text optionsHeader;

		// Token: 0x04003F6B RID: 16235
		public TMP_Text graphicsHeader;

		// Token: 0x04003F6C RID: 16236
		public TMP_Text controlsHeader;

		// Token: 0x04003F6D RID: 16237
		public TMP_Text audioHeader;

		// Token: 0x04003F6E RID: 16238
		public TMP_Text gameplayHeader;

		// Token: 0x04003F6F RID: 16239
		public TMP_Text difficultyValue;

		// Token: 0x04003F70 RID: 16240
		public TMP_Text maxShipsInCombatValue;

		// Token: 0x04003F71 RID: 16241
		public TMP_Text tooltipDelayPrimaryValue;

		// Token: 0x04003F72 RID: 16242
		public TMP_Text tooltipDelaySupplementalValue;

		// Token: 0x04003F73 RID: 16243
		public bool inGame;

		// Token: 0x04003F74 RID: 16244
		private bool initSnapAngle;

		// Token: 0x04003F75 RID: 16245
		public bool saveChanges = true;

		// Token: 0x04003F76 RID: 16246
		public static bool optionsMenuOpen;

		// Token: 0x04003F77 RID: 16247
		private List<TILocalizationTemplate> _templates = new List<TILocalizationTemplate>();

		// Token: 0x04003F78 RID: 16248
		private bool isInitializing = true;
	}
}
