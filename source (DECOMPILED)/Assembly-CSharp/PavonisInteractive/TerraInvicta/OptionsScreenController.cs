using System;
using System.Text;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B2 RID: 2226
	public class OptionsScreenController : CanvasControllerBase, ICanvas
	{
		// Token: 0x060054E1 RID: 21729 RVA: 0x00268A9C File Offset: 0x00266C9C
		public override void Initialize()
		{
			base.Initialize();
			base.enabled = true;
			this.menu = base.GetComponent<MenuManager>();
			this.optionsHeaderText.SetText(Loc.T("UI.Options.Settings"));
			this.saveGameText.SetText(Loc.T("UI.Options.SaveGame"));
			this.loadGameText.SetText(Loc.T("UI.Options.LoadGame"));
			this.settingsText.SetText(Loc.T("UI.Options.Settings"));
			this.exitToMainMenuText.SetText(Loc.T("UI.Options.ExitToMainMenu"));
			this.exitGameText.SetText(Loc.T("UI.Options.ExitGame"));
			this.backtoGameText.SetText(Loc.T("UI.Options.BackToGame"));
			TMP_Text tmp_Text = this.codexButtonText;
			if (tmp_Text != null)
			{
				tmp_Text.SetText(Loc.T("UI.Codex.Title"));
			}
			this.mainMenuObject.SetActive(true);
			this.loadMenuObject.SetActive(true);
			this.saveMenuObject.SetActive(true);
			this.settingsMenuObject.SetActive(true);
			this.exitWithoutSaveWarningObject.SetActive(false);
			this.optionsSettingsHeader.SetText(Loc.T("UI.Options.Settings"));
			this.optionsVideoHeader.SetText(Loc.T("UI.Options.Video"));
			this.optionsGraphicsHeader.SetText(Loc.T("UI.Options.Graphics"));
			this.optionsAudioHeader.SetText(Loc.T("UI.Options.Audio"));
			this.optionsGameplayHeader.SetText(Loc.T("UI.Options.Gameplay"));
			this.optionsControlsHeader.SetText(Loc.T("UI.Options.Controls"));
			this.optionsNotificationsHeader.SetText(Loc.T("UI.Options.Notifications"));
			this.crashHeaderText.SetText(Loc.T("UI.Options.CrashHeader"));
			this.crashMainText.SetText(Loc.T("UI.Options.CrashDesc"));
			this.crashCloseButtonText.SetText(Loc.T("UI.Options.CrashCloseGame"));
			this.crashLogFolderButtonText.SetText(Loc.T("UI.Options.CrashLogFolder"));
			this.crashSaveFolderButtonText.SetText(Loc.T("UI.Options.CrashSaveFolder"));
			this.discordLinkText.SetText(Loc.T("UI.Options.DiscordCrashReports"));
			this.emailLinkText.SetText(Loc.T("UI.Options.SupportEmail"));
			this.emailLabelText.SetText(TIUtilities.CombineStrings(new string[]
			{
				Loc.T("UI.Options.EmailLabel"),
				" ",
				"support@pavonisinteractive.com"
			}));
			this.moddingText.SetText(TIUtilities.RedLine(Loc.T("UI.Options.CrashModding")));
			int num = TemplateManager.global.quotes;
			this.quotes = new string[num];
			for (int i = 0; i < num; i++)
			{
				this.quotes[i] = Loc.T(new StringBuilder("UI.Options.Quote").Append(i.ToString()).ToString());
			}
			SaveMenuController.Singleton = this.optionsMenuController.saveMenuController;
		}

		// Token: 0x060054E2 RID: 21730 RVA: 0x00268D7C File Offset: 0x00266F7C
		public override void Show()
		{
			base.Show();
			if (!base.gameTime.Paused)
			{
				this.bankedPause = true;
				base.gameTime.Pause();
			}
			this.saveGameButton.interactable = !SaveMenuController.SavingIsBlocked() && !GameControl.control.skirmishMode;
			if (TIGlobalValuesState.isSpaceCombatEnabled || GameControl.control.skirmishMode)
			{
				this.mainSaveGameButton.interactable = false;
			}
			else
			{
				this.mainSaveGameButton.interactable = true;
			}
			this.quoteText.SetText(this.quotes.SelectRandomItem<string>());
			this.menu.ShowMenu(this.menu.startMenu);
			this.difficultyText.SetText(new StringBuilder(Loc.T("UI.Options.DifficultyLabel")).Append(" ").Append(Loc.T("UI.Options.Difficulty" + GameStateManager.GlobalValues().difficulty.ToString())).Append(GameStateManager.GlobalValues().scenarioCustomizations.customDifficulty ? Loc.T("UI.Options.DifficultyCustom") : ""));
		}

		// Token: 0x060054E3 RID: 21731 RVA: 0x00268E9A File Offset: 0x0026709A
		public override void Hide()
		{
			base.Hide();
			this.menu.HideMenu();
			if (this.bankedPause)
			{
				base.gameTime.Play();
				this.bankedPause = false;
			}
			CoroutineDummy.Singleton.UnpauseAll();
		}

		// Token: 0x060054E4 RID: 21732 RVA: 0x00268ED1 File Offset: 0x002670D1
		public void OnReturnPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_UnPause", false, false);
			this.Hide();
			TIInputManager.acceptingInput = true;
		}

		// Token: 0x060054E5 RID: 21733 RVA: 0x00268EEC File Offset: 0x002670EC
		public void ExitToMainMenu()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_UnPause", false, false);
			base.gameTime.Pause();
			this.fullExiting = false;
			if (GameControl.control.skirmishMode)
			{
				this.Hide();
				base.enabled = false;
				GameControl.control.viewMgr.GotoView(ViewType.MainMenu);
				return;
			}
			if (!SaveMenuController.SavingIsBlocked())
			{
				this.ShowExitConfirmation(false);
				return;
			}
			this.ShowExitWarning();
		}

		// Token: 0x060054E6 RID: 21734 RVA: 0x00268F56 File Offset: 0x00267156
		public void PlayMenuButtonAudio()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
		}

		// Token: 0x060054E7 RID: 21735 RVA: 0x00268F64 File Offset: 0x00267164
		public void PlayMenuCloseAudio()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
		}

		// Token: 0x060054E8 RID: 21736 RVA: 0x00268F74 File Offset: 0x00267174
		public void ShowExceptionDialog(string message, string exception)
		{
			this.Show();
			this.moddingText.gameObject.SetActive(TIPlayerProfileManager.useMods || (TIGlobalValuesState.GlobalValues != null && TIGlobalValuesState.GlobalValues.moddingUsedAnytime));
			this.crashExceptionText.SetText(TIUtilities.CombineStrings(new string[] { message, "\n", exception }));
			this.crashPanel.SetActive(true);
		}

		// Token: 0x060054E9 RID: 21737 RVA: 0x00268FED File Offset: 0x002671ED
		public void ShowSaveFolder()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			TIUtilities.OpenFileSystemURL(CreateSaveFileScrollList.GetSaveFolderPath());
		}

		// Token: 0x060054EA RID: 21738 RVA: 0x00269005 File Offset: 0x00267205
		public void ShowLogFolder()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			TIUtilities.OpenFileSystemURL(Application.persistentDataPath);
		}

		// Token: 0x060054EB RID: 21739 RVA: 0x0026901D File Offset: 0x0026721D
		public void OnClickDiscordLink()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			TIUtilities.OpenWebURL("https://discord.gg/QnnSnj32bS");
		}

		// Token: 0x060054EC RID: 21740 RVA: 0x00269035 File Offset: 0x00267235
		public void OnClickEmailLink()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			GUIUtility.systemCopyBuffer = "support@pavonisinteractive.com";
			TIUtilities.OpenWebURL("mailto:support@pavonisinteractive.com");
		}

		// Token: 0x060054ED RID: 21741 RVA: 0x00269057 File Offset: 0x00267257
		public void ExitGameWithException()
		{
			Debug.Log("Closing Terra Invicta due to exception");
			Application.Quit();
		}

		// Token: 0x060054EE RID: 21742 RVA: 0x00269068 File Offset: 0x00267268
		public void ExitGame()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_UnPause", false, false);
			base.gameTime.Pause();
			this.fullExiting = true;
			if (GameControl.control.skirmishMode)
			{
				Debug.Log("Closing Terra Invicta");
				Application.Quit();
				return;
			}
			if (!SaveMenuController.SavingIsBlocked())
			{
				this.ShowExitConfirmation(true);
				return;
			}
			this.ShowExitWarning();
		}

		// Token: 0x060054EF RID: 21743 RVA: 0x002690C4 File Offset: 0x002672C4
		private void ShowExitConfirmation(bool fullExit)
		{
			if (fullExit)
			{
				this.exitWithoutSaveWarningText.SetText(Loc.T("UI.Options.QuitGameWarning"));
				this.exitWithoutSaveConfirm.SetText(Loc.T("UI.Options.QuitGame"));
			}
			else
			{
				this.exitWithoutSaveWarningText.SetText(Loc.T("UI.Options.QuitToMainMenuWarning"));
				this.exitWithoutSaveConfirm.SetText(Loc.T("UI.Options.QuitToMainMenu"));
			}
			this.exitWithoutSaveCancel.SetText(Loc.T("UI.Options.Cancel"));
			this.exitWithoutSaveWarningObject.SetActive(true);
			this.exitWarningMask.SetActive(true);
		}

		// Token: 0x060054F0 RID: 21744 RVA: 0x00269158 File Offset: 0x00267358
		private void ShowExitWarning()
		{
			this.exitWithoutSaveWarningText.SetText(Loc.T("UI.Options.SaveWarnCantSaveOnExit"));
			this.exitWithoutSaveConfirm.SetText(Loc.T("UI.Options.QuitAnyway"));
			this.exitWithoutSaveCancel.SetText(Loc.T("UI.Options.Cancel"));
			this.exitWithoutSaveWarningObject.SetActive(true);
			this.exitWarningMask.SetActive(true);
		}

		// Token: 0x060054F1 RID: 21745 RVA: 0x002691BC File Offset: 0x002673BC
		public void OnCancelExit()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.exitWithoutSaveWarningObject.SetActive(false);
			this.exitWarningMask.SetActive(false);
		}

		// Token: 0x060054F2 RID: 21746 RVA: 0x002691E4 File Offset: 0x002673E4
		public void OnConfirmExit()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			if (this.fullExiting)
			{
				if (!SaveMenuController.SavingIsBlocked() && !TIGlobalValuesState.isSpaceCombatEnabled)
				{
					GameStateManager.SaveAllGameStates(StartMenuController.exitSaveFilePath, true);
				}
				Debug.Log("Closing Terra Invicta");
				Application.Quit();
				return;
			}
			if (!SaveMenuController.SavingIsBlocked() && !TIGlobalValuesState.isSpaceCombatEnabled)
			{
				GameStateManager.SaveAllGameStates(StartMenuController.exitSaveFilePath, true);
			}
			AudioManager.StopAllEvents();
			this.Hide();
			base.enabled = false;
			GameControl.control.viewMgr.GotoView(ViewType.MainMenu);
		}

		// Token: 0x060054F3 RID: 21747 RVA: 0x0026926B File Offset: 0x0026746B
		public void OnCodexOpen()
		{
			CodexController.ShowCodexPanel("codex_welcome");
		}

		// Token: 0x060054F4 RID: 21748 RVA: 0x00269277 File Offset: 0x00267477
		public override void OnDestroy()
		{
			base.OnDestroy();
		}

		// Token: 0x060054F5 RID: 21749 RVA: 0x0026927F File Offset: 0x0026747F
		private void OnSkyboxChanged()
		{
		}

		// Token: 0x04003B06 RID: 15110
		private MenuManager menu;

		// Token: 0x04003B07 RID: 15111
		public OptionsMenuController optionsMenuController;

		// Token: 0x04003B08 RID: 15112
		public TMP_Text optionsHeaderText;

		// Token: 0x04003B09 RID: 15113
		public TMP_Text saveGameText;

		// Token: 0x04003B0A RID: 15114
		public TMP_Text loadGameText;

		// Token: 0x04003B0B RID: 15115
		public TMP_Text settingsText;

		// Token: 0x04003B0C RID: 15116
		public TMP_Text exitToMainMenuText;

		// Token: 0x04003B0D RID: 15117
		public TMP_Text exitGameText;

		// Token: 0x04003B0E RID: 15118
		public TMP_Text backtoGameText;

		// Token: 0x04003B0F RID: 15119
		public TMP_Text quoteText;

		// Token: 0x04003B10 RID: 15120
		public TMP_Text codexButtonText;

		// Token: 0x04003B11 RID: 15121
		public TMP_Text difficultyText;

		// Token: 0x04003B12 RID: 15122
		public GameObject mainMenuObject;

		// Token: 0x04003B13 RID: 15123
		public GameObject loadMenuObject;

		// Token: 0x04003B14 RID: 15124
		public GameObject saveMenuObject;

		// Token: 0x04003B15 RID: 15125
		public GameObject settingsMenuObject;

		// Token: 0x04003B16 RID: 15126
		public Button exitToMainMenuButton;

		// Token: 0x04003B17 RID: 15127
		public Button loadGameButton;

		// Token: 0x04003B18 RID: 15128
		public Button saveGameButton;

		// Token: 0x04003B19 RID: 15129
		public Button mainSaveGameButton;

		// Token: 0x04003B1A RID: 15130
		public Button mainLoadGameButton;

		// Token: 0x04003B1B RID: 15131
		public GameObject exitWithoutSaveWarningObject;

		// Token: 0x04003B1C RID: 15132
		public GameObject exitWarningMask;

		// Token: 0x04003B1D RID: 15133
		public TMP_Text exitWithoutSaveWarningText;

		// Token: 0x04003B1E RID: 15134
		public TMP_Text exitWithoutSaveConfirm;

		// Token: 0x04003B1F RID: 15135
		public TMP_Text exitWithoutSaveCancel;

		// Token: 0x04003B20 RID: 15136
		public TMP_Text optionsSettingsHeader;

		// Token: 0x04003B21 RID: 15137
		public TMP_Text optionsVideoHeader;

		// Token: 0x04003B22 RID: 15138
		public TMP_Text optionsGraphicsHeader;

		// Token: 0x04003B23 RID: 15139
		public TMP_Text optionsAudioHeader;

		// Token: 0x04003B24 RID: 15140
		public TMP_Text optionsGameplayHeader;

		// Token: 0x04003B25 RID: 15141
		public TMP_Text optionsControlsHeader;

		// Token: 0x04003B26 RID: 15142
		public TMP_Text optionsNotificationsHeader;

		// Token: 0x04003B27 RID: 15143
		public GameObject crashPanel;

		// Token: 0x04003B28 RID: 15144
		public TMP_Text crashHeaderText;

		// Token: 0x04003B29 RID: 15145
		public TMP_Text crashMainText;

		// Token: 0x04003B2A RID: 15146
		public TMP_Text crashExceptionText;

		// Token: 0x04003B2B RID: 15147
		public TMP_Text crashCloseButtonText;

		// Token: 0x04003B2C RID: 15148
		public TMP_Text crashSaveFolderButtonText;

		// Token: 0x04003B2D RID: 15149
		public TMP_Text crashLogFolderButtonText;

		// Token: 0x04003B2E RID: 15150
		public TMP_Text discordLinkText;

		// Token: 0x04003B2F RID: 15151
		public TMP_Text emailLinkText;

		// Token: 0x04003B30 RID: 15152
		public TMP_Text emailLabelText;

		// Token: 0x04003B31 RID: 15153
		public TMP_Text moddingText;

		// Token: 0x04003B32 RID: 15154
		public string[] quotes;

		// Token: 0x04003B33 RID: 15155
		private bool bankedPause;

		// Token: 0x04003B34 RID: 15156
		private bool fullExiting;

		// Token: 0x04003B35 RID: 15157
		public TMP_Text graphics_SkyboxOption;
	}
}
