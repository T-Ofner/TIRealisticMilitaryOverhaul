using System;
using System.IO;
using System.Threading;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.Bootstrap;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F5 RID: 2293
	public class LoadMenuController : MenuController
	{
		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060057A1 RID: 22433 RVA: 0x00281D9E File Offset: 0x0027FF9E
		public StartMenuController startMenuController
		{
			get
			{
				return base.GetComponentInParent<StartMenuController>();
			}
		}

		// Token: 0x060057A2 RID: 22434 RVA: 0x00281DA8 File Offset: 0x0027FFA8
		private void Start()
		{
			if (SceneManager.self.onSolarSystem)
			{
				this.sceneManager = SolarSystemInstaller.container.Resolve<SceneManager>();
			}
			else if (SceneManager.self.onStartScreen)
			{
				this.sceneManager = StartScreenInstaller.container.Resolve<SceneManager>();
			}
			this.saveList.SetSelectionCallback(new CreateSaveFileScrollList.SelectionCallback(this.SaveFileSelected));
			this.saveList.PopulateList();
			this.loadingScreen.SetActive(false);
			this.deletePanelObject.SetActive(false);
			this.selectedFilename.SetText(string.Empty);
			this.LoadLocalizedText();
			this.openSaveFolderButton.gameObject.SetActive(Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor);
			Loc.OnLanguageChangedEvent += this.OnLanguageChangedEvent;
			GameControl.eventManager.AddListener<SaveFilesChangedEvent>(new EventManager.EventDelegate<SaveFilesChangedEvent>(this.UpdateList), null, null, true, false);
			if (!this.importMode)
			{
				this.EnterLoadMode();
			}
			this.thisCanvasGroup = base.GetComponent<CanvasGroup>();
		}

		// Token: 0x060057A3 RID: 22435 RVA: 0x00281EA8 File Offset: 0x002800A8
		private void LoadLocalizedText()
		{
			this.loadHeader.SetText(Loc.T("UI.Load.Header"));
			this.loadButtonText.SetText(Loc.T("UI.Load.Load"));
			this.deleteButtonText.SetText(Loc.T("UI.Load.Delete"));
			this.confirmDeleteText.SetText(Loc.T("UI.Load.ConfirmDeletionQuery"));
			this.confirmDeleteButtonText.SetText(Loc.T("UI.Load.Delete"));
			this.cancelDeleteButtonText.SetText(Loc.T("UI.Load.Cancel"));
			this.openSaveFolderText.SetText(Loc.T("UI.StartScreen.OpenSaveFolder"));
			if (this.isImportingAvailable)
			{
				this.importingPopupText.text = Loc.T("UI.Import.Importing");
			}
		}

		// Token: 0x060057A4 RID: 22436 RVA: 0x00281F65 File Offset: 0x00280165
		private void OnLanguageChangedEvent()
		{
			this.LoadLocalizedText();
			Loc.SwapFonts(base.gameObject);
		}

		// Token: 0x060057A5 RID: 22437 RVA: 0x00281F78 File Offset: 0x00280178
		private void Update()
		{
			if (this.isImporting)
			{
				this.secondsSinceLastWorkCycle += Time.deltaTime;
				if (this.secondsSinceLastWorkCycle > 1f)
				{
					this.importingPopupText.text = Loc.T("UI.Import.Importing") + new string('.', this.workCycleCount = (this.workCycleCount + 1) % 4);
					this.secondsSinceLastWorkCycle = 0f;
				}
				if (this.importedSaveStructure != null)
				{
					this.isImporting = false;
					Action<SaveStructure> action = this.importCallback;
					this.startMenuController.menuManager.HideMenu();
					action(this.importedSaveStructure);
					this.importedSaveStructure = null;
				}
			}
		}

		// Token: 0x060057A6 RID: 22438 RVA: 0x00282025 File Offset: 0x00280225
		private void OnEnable()
		{
			this.saveList.PopulateList();
		}

		// Token: 0x060057A7 RID: 22439 RVA: 0x00282032 File Offset: 0x00280232
		private void OnDestroy()
		{
			Loc.OnLanguageChangedEvent -= this.OnLanguageChangedEvent;
			GameControl.eventManager.RemoveListener<SaveFilesChangedEvent>(new EventManager.EventDelegate<SaveFilesChangedEvent>(this.UpdateList), null);
		}

		// Token: 0x060057A8 RID: 22440 RVA: 0x0028205C File Offset: 0x0028025C
		private void OnApplicationFocus(bool focus)
		{
			CanvasGroup canvasGroup = this.thisCanvasGroup;
			if (canvasGroup != null && canvasGroup.alpha == (float)1 && focus)
			{
				this.saveList.PopulateList();
			}
		}

		// Token: 0x060057A9 RID: 22441 RVA: 0x00282084 File Offset: 0x00280284
		public override void OnClose()
		{
			base.OnClose();
			if (this.importMode)
			{
				this.isImporting = false;
				if (this.cancelImportCallback != null)
				{
					this.cancelImportCallback();
				}
				this.EnterLoadMode();
				this.startMenuController.buttonsCanvasGroup.interactable = true;
			}
		}

		// Token: 0x060057AA RID: 22442 RVA: 0x002820D0 File Offset: 0x002802D0
		private void UpdateList(SaveFilesChangedEvent e)
		{
			CanvasGroup canvasGroup = this.thisCanvasGroup;
			if (canvasGroup != null && canvasGroup.alpha == (float)1)
			{
				this.saveList.PopulateList();
			}
		}

		// Token: 0x060057AB RID: 22443 RVA: 0x002820F8 File Offset: 0x002802F8
		private void SaveFileSelected(SaveFile? saveFileButton)
		{
			if (saveFileButton == null)
			{
				this.loadButton.interactable = false;
				this.deleteButton.interactable = false;
				this.selectedFilename.SetText(string.Empty);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.loadButton.interactable = true;
			this.deleteButton.interactable = true;
			this.selectedFilename.SetText(this.saveList.selectedButton.saveInfo.name);
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060057AC RID: 22444 RVA: 0x0028217B File Offset: 0x0028037B
		private bool isImportingAvailable
		{
			get
			{
				return this.importingPopup != null;
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x060057AD RID: 22445 RVA: 0x00282189 File Offset: 0x00280389
		// (set) Token: 0x060057AE RID: 22446 RVA: 0x002821A5 File Offset: 0x002803A5
		private bool isImporting
		{
			get
			{
				return this.isImportingAvailable && this.importingPopup.gameObject.activeSelf;
			}
			set
			{
				this.importingPopup.gameObject.SetActive(value);
				this.startMenuController.canvasGroup.interactable = !value;
			}
		}

		// Token: 0x060057AF RID: 22447 RVA: 0x002821CC File Offset: 0x002803CC
		public void LoadSaveFile()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			LoadSaveButton selectedButton = this.saveList.selectedButton;
			if (selectedButton == null)
			{
				return;
			}
			this.LoadSaveFilePath(selectedButton.saveInfo.path);
		}

		// Token: 0x060057B0 RID: 22448 RVA: 0x0028220C File Offset: 0x0028040C
		public void LoadSaveFilePath(string saveFilePath)
		{
			if (this.importMode)
			{
				this.isImporting = true;
				new Thread(delegate
				{
					this.importedSaveStructure = SaveStructure.Load(saveFilePath);
				}).Start();
				return;
			}
			this.loadingScreen.SetActive(true);
			GameControl.control.skirmishMode = false;
			TIArmyState.FinishBakingJourneyHeuristic();
			GameControl.control.viewMgr.ClearGameData(true);
			this.sceneManager.LoadScene("SolarSystemScene", delegate(DiContainer container)
			{
				container.BindInstance<string>(saveFilePath).WhenInjectedInto<SolarSystemBootstrap>();
			});
		}

		// Token: 0x060057B1 RID: 22449 RVA: 0x0028229C File Offset: 0x0028049C
		public void AskConfirmDeletion()
		{
			if (this.importMode)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
				this.startMenuController.menuManager.HideMenu();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Query", false, false);
			if (this.saveList.selectedButton == null)
			{
				return;
			}
			this.confirmDeleteText.SetText(Loc.T("UI.Load.ConfirmDeletionQuery", new object[] { this.saveList.selectedButton.saveInfo.name }));
			this.deletePanelObject.SetActive(true);
		}

		// Token: 0x060057B2 RID: 22450 RVA: 0x00282330 File Offset: 0x00280530
		public void OnConfirmDelete()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Decline", false, false);
			this.DeleteSaveFile();
			this.SaveFileSelected(null);
			this.metadataScreenController.ClearUI();
		}

		// Token: 0x060057B3 RID: 22451 RVA: 0x00282369 File Offset: 0x00280569
		public void OnCancelDelete()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.deletePanelObject.SetActive(false);
		}

		// Token: 0x060057B4 RID: 22452 RVA: 0x00282384 File Offset: 0x00280584
		public void DeleteSaveFile()
		{
			LoadSaveButton selectedButton = this.saveList.selectedButton;
			if (selectedButton == null)
			{
				return;
			}
			Debug.Log("Trying to delete " + selectedButton.saveInfo.path);
			File.Delete(selectedButton.saveInfo.path);
			this.deletePanelObject.SetActive(false);
			GameControl.eventManager.TriggerEvent(new SaveFilesChangedEvent(), null, Array.Empty<object>());
			if (this.continueButton != null)
			{
				this.continueButton.interactable = File.Exists(StartMenuController.continueSaveFilepath);
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x060057B5 RID: 22453 RVA: 0x00282415 File Offset: 0x00280615
		public bool importMode
		{
			get
			{
				return this.importCallback != null;
			}
		}

		// Token: 0x060057B6 RID: 22454 RVA: 0x00282420 File Offset: 0x00280620
		public void EnterImportMode(Action<SaveStructure> importCallback_, Action cancelImportCallback_ = null)
		{
			if (!this.isImportingAvailable)
			{
				return;
			}
			this.importCallback = importCallback_;
			this.cancelImportCallback = cancelImportCallback_;
			this.loadHeader.SetText(Loc.T("UI.Import.Header"));
			this.loadButtonText.SetText(Loc.T("UI.Import.Import"));
			this.deleteButtonText.SetText(Loc.T("UI.Load.Cancel"));
			this.startMenuController.menuManager.ShowMenu(base.menu);
			this.startMenuController.buttonsCanvasGroup.interactable = false;
		}

		// Token: 0x060057B7 RID: 22455 RVA: 0x002824AC File Offset: 0x002806AC
		public void EnterLoadMode()
		{
			this.importCallback = null;
			this.cancelImportCallback = null;
			this.loadHeader.SetText(Loc.T("UI.Load.Header"));
			this.loadButtonText.SetText(Loc.T("UI.Load.Load"));
			this.deleteButtonText.SetText(Loc.T("UI.Load.Delete"));
		}

		// Token: 0x060057B8 RID: 22456 RVA: 0x00282506 File Offset: 0x00280706
		public void OnOpenSaveFolderClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
			TIUtilities.OpenFileSystemURL(CreateSaveFileScrollList.GetSaveFolderPath());
		}

		// Token: 0x04003F19 RID: 16153
		public CreateSaveFileScrollList saveList;

		// Token: 0x04003F1A RID: 16154
		public Button loadButton;

		// Token: 0x04003F1B RID: 16155
		public Button deleteButton;

		// Token: 0x04003F1C RID: 16156
		public Button continueButton;

		// Token: 0x04003F1D RID: 16157
		public Button openSaveFolderButton;

		// Token: 0x04003F1E RID: 16158
		public MetadataScreenController metadataScreenController;

		// Token: 0x04003F1F RID: 16159
		private SceneManager sceneManager;

		// Token: 0x04003F20 RID: 16160
		public TMP_Text loadHeader;

		// Token: 0x04003F21 RID: 16161
		public TMP_Text loadButtonText;

		// Token: 0x04003F22 RID: 16162
		public TMP_Text deleteButtonText;

		// Token: 0x04003F23 RID: 16163
		public TMP_Text openSaveFolderText;

		// Token: 0x04003F24 RID: 16164
		public GameObject loadingScreen;

		// Token: 0x04003F25 RID: 16165
		public TMP_Text loadingText;

		// Token: 0x04003F26 RID: 16166
		public GameObject deletePanelObject;

		// Token: 0x04003F27 RID: 16167
		public TMP_Text confirmDeleteText;

		// Token: 0x04003F28 RID: 16168
		public TMP_Text confirmDeleteButtonText;

		// Token: 0x04003F29 RID: 16169
		public TMP_Text cancelDeleteButtonText;

		// Token: 0x04003F2A RID: 16170
		public TMP_Text selectedFilename;

		// Token: 0x04003F2B RID: 16171
		public GameObject importingPopup;

		// Token: 0x04003F2C RID: 16172
		public TMP_Text importingPopupText;

		// Token: 0x04003F2D RID: 16173
		private CanvasGroup thisCanvasGroup;

		// Token: 0x04003F2E RID: 16174
		private int workCycleCount;

		// Token: 0x04003F2F RID: 16175
		private float secondsSinceLastWorkCycle;

		// Token: 0x04003F30 RID: 16176
		private SaveStructure importedSaveStructure;

		// Token: 0x04003F31 RID: 16177
		private Action<SaveStructure> importCallback;

		// Token: 0x04003F32 RID: 16178
		private Action cancelImportCallback;
	}
}
