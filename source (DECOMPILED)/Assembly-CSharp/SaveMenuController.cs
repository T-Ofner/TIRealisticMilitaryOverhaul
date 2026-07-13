using System;
using System.IO;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200042C RID: 1068
public class SaveMenuController : MenuController
{
	// Token: 0x06001619 RID: 5657 RVA: 0x00070CE8 File Offset: 0x0006EEE8
	private void Start()
	{
		this.saveList.SetSelectionCallback(new CreateSaveFileScrollList.SelectionCallback(this.SaveFileSelected));
		this.saveList.PopulateList();
		this.SaveGameHeader.SetText(Loc.T("UI.Save.Header"));
		this.ReturnText.SetText(Loc.T("UI.Save.Return"));
		this.DeleteText.SetText(Loc.T("UI.Save.Delete"));
		this.SaveText.SetText(Loc.T("UI.Save.Save"));
		this.savingScreen.SetActive(false);
		this.savingText.SetText(Loc.T("UI.Save.Saving"));
		this.deletePanelObject.SetActive(false);
		this.confirmDeleteButtonText.SetText(Loc.T("UI.Load.Delete"));
		this.cancelDeleteButtonText.SetText(Loc.T("UI.Load.Cancel"));
		this.InvalidSaveNameText.SetText(Loc.T("UI.Options.SaveNameInvalid"));
		this.InvalidSaveNameText.enabled = false;
		this.savingFailedOverlay.SetActive(false);
		this.thisCanvasGroup = base.GetComponent<CanvasGroup>();
	}

	// Token: 0x0600161A RID: 5658 RVA: 0x00070DFC File Offset: 0x0006EFFC
	private void Awake()
	{
		this.saveFileString = this.GetDefaultSaveFileString();
		this.saveFileName.text = this.saveFileString;
		this.saveButton.interactable = !SaveMenuController.SavingIsBlocked();
		GameControl.eventManager.AddListener<SaveFilesChangedEvent>(new EventManager.EventDelegate<SaveFilesChangedEvent>(this.UpdateList), null, null, true, false);
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x00070E53 File Offset: 0x0006F053
	private void OnEnable()
	{
		this.saveList.PopulateList();
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x00070E60 File Offset: 0x0006F060
	private void OnDestroy()
	{
		GameControl.eventManager.RemoveListener<SaveFilesChangedEvent>(new EventManager.EventDelegate<SaveFilesChangedEvent>(this.UpdateList), null);
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x00070E79 File Offset: 0x0006F079
	private void UpdateList(SaveFilesChangedEvent e)
	{
		if (this.thisCanvasGroup != null && this.thisCanvasGroup.alpha == 1f)
		{
			this.saveList.PopulateList();
		}
	}

	// Token: 0x0600161E RID: 5662 RVA: 0x00070EA6 File Offset: 0x0006F0A6
	public override void OnOpen()
	{
		this.saveFileString = this.GetDefaultSaveFileString();
		this.saveFileName.text = this.saveFileString;
		this.saveButton.interactable = !SaveMenuController.SavingIsBlocked();
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x00070ED8 File Offset: 0x0006F0D8
	private string GetDefaultSaveFileString()
	{
		return string.Concat(new string[]
		{
			GameControl.control.activePlayer.ideology.ideology.ToString(),
			"save",
			(this.saveList.lastSaveFileIndex + 1).ToString("D5"),
			"_",
			TITimeState.Now().year.ToString(),
			"-",
			TITimeState.Now().month.ToString(),
			"-",
			TITimeState.Now().day.ToString()
		});
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x00070F88 File Offset: 0x0006F188
	private void SaveFileSelected(SaveFile? selectedSaveInfo)
	{
		if (selectedSaveInfo == null)
		{
			if (string.IsNullOrEmpty(this.saveFileString))
			{
				this.saveButton.interactable = false;
			}
			this.deleteButton.interactable = false;
			this.saveFileName.textComponent.text = string.Empty;
			return;
		}
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
		this.saveButton.interactable = !SaveMenuController.SavingIsBlocked();
		this.deleteButton.interactable = true;
		this.saveFileString = selectedSaveInfo.Value.name;
		this.saveFileName.SetTextWithoutNotify(this.saveFileString);
		this.saveFileName.textComponent.text = this.saveFileString;
	}

	// Token: 0x06001621 RID: 5665 RVA: 0x00071040 File Offset: 0x0006F240
	public bool ValidSaveFileName(string proposedName)
	{
		return !string.IsNullOrEmpty(proposedName) && proposedName.Length < 58 && proposedName.IndexOfAny(Path.GetInvalidPathChars()) < 0 && proposedName.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && proposedName.IndexOfAny(new char[] { '.' }) < 0 && this.CompressedFilenameAvailable(proposedName);
	}

	// Token: 0x06001622 RID: 5666 RVA: 0x00071098 File Offset: 0x0006F298
	private bool CompressedFilenameAvailable(string proposedName)
	{
		string text = CreateSaveFileScrollList.GetSaveFolderPath() + this.saveFileName.text + ".json";
		return !TIPlayerProfileManager.compressSaves || !File.Exists(text);
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x000710D2 File Offset: 0x0006F2D2
	public void TextEntryMode_Enter()
	{
		TIInputManager.BlockKeybindings();
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x000710D9 File Offset: 0x0006F2D9
	public void TextEntryMode_End()
	{
		TIInputManager.RestoreKeybindings();
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x000710E0 File Offset: 0x0006F2E0
	public void NewFileNameTyped(string newName)
	{
		newName = this.saveFileName.textComponent.text;
		if (this.ValidSaveFileName(newName))
		{
			this.saveList.SelectSaveFile(null);
			this.saveFileString = newName;
			this.saveButton.interactable = !SaveMenuController.SavingIsBlocked();
			this.InvalidSaveNameText.enabled = false;
			return;
		}
		this.saveButton.interactable = false;
		this.InvalidSaveNameText.enabled = true;
		this.saveFileString = string.Empty;
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x00071160 File Offset: 0x0006F360
	public void WriteSaveFile()
	{
		this.savingScreen.SetActive(true);
		LoadSaveButton loadSaveButton = this.saveList.selectedButton;
		if (TIPlayerProfileManager.compressSaves)
		{
			loadSaveButton = null;
		}
		string text = string.Empty;
		bool flag = true;
		if (loadSaveButton == null)
		{
			if (this.ValidSaveFileName(this.saveFileName.text))
			{
				text = TIUtilities.GetSaveFilePath(this.saveFileName.text);
				Debug.Log("Creating new savefile at path : " + text);
			}
			else
			{
				flag = false;
			}
		}
		else
		{
			text = loadSaveButton.saveInfo.path;
			Debug.Log("Overwriting savefile at path : " + text);
		}
		if (flag)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			if (GameStateManager.SaveAllGameStates(text, false))
			{
				this.returnButton.onClick.Invoke();
			}
		}
		this.savingScreen.SetActive(false);
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x0007122C File Offset: 0x0006F42C
	public void DisplaySavingFailedDialog(string errorMessage)
	{
		this.savingFailedDialog.Show(errorMessage);
		this.savingFailedOverlay.SetActive(true);
		this.optionsScreen.Show();
		base.GetComponentInParent<MenuManager>().ShowMenu(base.menu);
		this.saveList.PopulateList();
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x00071278 File Offset: 0x0006F478
	public void AskConfirmDeletion()
	{
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Query", false, false);
		this.confirmDeleteText.SetText(Loc.T("UI.Load.ConfirmDeletionQuery", new object[] { this.saveList.selectedButton.saveInfo.name }));
		this.deletePanelObject.SetActive(true);
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x000712D0 File Offset: 0x0006F4D0
	public void OnConfirmDelete()
	{
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
		this.DeleteSaveFile();
		this.metadataScreenController.ClearUI();
	}

	// Token: 0x0600162A RID: 5674 RVA: 0x000712EF File Offset: 0x0006F4EF
	public void OnCancelDelete()
	{
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
		this.deletePanelObject.SetActive(false);
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x0007130C File Offset: 0x0006F50C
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
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x0007137A File Offset: 0x0006F57A
	private void OnApplicationFocus(bool focus)
	{
		CanvasGroup canvasGroup = this.thisCanvasGroup;
		if (canvasGroup != null && canvasGroup.alpha == (float)1 && focus)
		{
			this.saveList.PopulateList();
		}
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x000713A1 File Offset: 0x0006F5A1
	public static bool SavingIsBlocked()
	{
		if (TIPromptQueueState.ActivePlayerHasSaveBlockingPrompt())
		{
			return true;
		}
		TISpaceCombatState currentActiveCombat = TISpaceCombatState.CurrentActiveCombat;
		return currentActiveCombat != null && currentActiveCombat.autoresolving;
	}

	// Token: 0x0400143F RID: 5183
	public static SaveMenuController Singleton;

	// Token: 0x04001440 RID: 5184
	public OptionsScreenController optionsScreen;

	// Token: 0x04001441 RID: 5185
	public CreateSaveFileScrollList saveList;

	// Token: 0x04001442 RID: 5186
	public Button returnButton;

	// Token: 0x04001443 RID: 5187
	public Button deleteButton;

	// Token: 0x04001444 RID: 5188
	public Button saveButton;

	// Token: 0x04001445 RID: 5189
	public MetadataScreenController metadataScreenController;

	// Token: 0x04001446 RID: 5190
	public TMP_InputField saveFileName;

	// Token: 0x04001447 RID: 5191
	private string saveFileString;

	// Token: 0x04001448 RID: 5192
	public TMP_Text SaveGameHeader;

	// Token: 0x04001449 RID: 5193
	public TMP_Text ReturnText;

	// Token: 0x0400144A RID: 5194
	public TMP_Text DeleteText;

	// Token: 0x0400144B RID: 5195
	public TMP_Text SaveText;

	// Token: 0x0400144C RID: 5196
	public TMP_Text InvalidSaveNameText;

	// Token: 0x0400144D RID: 5197
	public GameObject savingScreen;

	// Token: 0x0400144E RID: 5198
	public TMP_Text savingText;

	// Token: 0x0400144F RID: 5199
	public GameObject deletePanelObject;

	// Token: 0x04001450 RID: 5200
	public TMP_Text confirmDeleteText;

	// Token: 0x04001451 RID: 5201
	public TMP_Text confirmDeleteButtonText;

	// Token: 0x04001452 RID: 5202
	public TMP_Text cancelDeleteButtonText;

	// Token: 0x04001453 RID: 5203
	private CanvasGroup thisCanvasGroup;

	// Token: 0x04001454 RID: 5204
	public GameObject savingFailedOverlay;

	// Token: 0x04001455 RID: 5205
	public SavingFailedDialog savingFailedDialog;
}
