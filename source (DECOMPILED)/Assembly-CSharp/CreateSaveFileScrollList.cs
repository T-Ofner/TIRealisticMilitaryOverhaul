using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using PavonisInteractive.TerraInvicta;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200043F RID: 1087
public class CreateSaveFileScrollList : MonoBehaviour
{
	// Token: 0x060016A7 RID: 5799 RVA: 0x00074641 File Offset: 0x00072841
	private void Start()
	{
		this.normalSprite = this.loadSaveGameButton.GetComponent<Image>().sprite;
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x00074659 File Offset: 0x00072859
	public void OnApplicationQuit()
	{
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x0007465B File Offset: 0x0007285B
	public void SetSelectionCallback(CreateSaveFileScrollList.SelectionCallback selFn)
	{
		this.currentCallbackFn = selFn;
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x00074664 File Offset: 0x00072864
	public void PopulateList()
	{
		if (this.contentPanel != null)
		{
			foreach (object obj in this.contentPanel)
			{
				global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
		}
		List<SaveFile> list = new List<SaveFile>();
		string[] array;
		if (TIPlayerProfileManager.compressSaves)
		{
			array = Directory.GetFiles(CreateSaveFileScrollList.GetSaveFolderPath(), "*.gz");
		}
		else
		{
			array = Directory.GetFiles(CreateSaveFileScrollList.GetSaveFolderPath(), "*.json");
		}
		foreach (string text in array)
		{
			string text2 = Path.GetFileNameWithoutExtension(text);
			if (text2 != null && text2 != "")
			{
				SaveFile saveFile;
				saveFile.name = text2;
				saveFile.dateTime = File.GetLastWriteTime(text);
				saveFile.path = text;
				list.Add(saveFile);
			}
			if (text2.ToLower().Contains("save"))
			{
				int num = text2.IndexOf("_");
				if (num > 0)
				{
					text2 = text2.Substring(0, num);
				}
				string text3 = new Regex("[^\\d]").Replace(text2, "");
				int num2 = 1;
				int.TryParse(text3, out num2);
				if (num2 > this.lastSaveFileIndex)
				{
					this.lastSaveFileIndex = num2;
				}
			}
		}
		if (list != null)
		{
			list = list.OrderByDescending<SaveFile, DateTime>((SaveFile x) => x.dateTime).ToList<SaveFile>();
			foreach (SaveFile saveFile2 in list)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.loadSaveGameButton, this.contentPanel);
				gameObject.name = saveFile2.name + "Button";
				LoadSaveButton button = gameObject.GetComponent<LoadSaveButton>();
				button.SetSaveFileInfo(saveFile2);
				button.button.onClick.AddListener(delegate
				{
					this.SelectSaveFile(button);
				});
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x000748D0 File Offset: 0x00072AD0
	public static string GetSaveFolderPath()
	{
		string text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments).Replace("\\", "/");
		text += "/My Games/TerraInvicta/Saves/";
		if (TIPlayerProfileManager.useAlternateSavePath)
		{
			text = TIPlayerProfileManager.alternateSavePath;
		}
		return text;
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x00074910 File Offset: 0x00072B10
	public void SelectSaveFile(LoadSaveButton saveButton)
	{
		if (this.selectedButton != null)
		{
			this.selectedButton.button.GetComponent<Image>().sprite = this.normalSprite;
		}
		this.selectedButton = saveButton;
		if (this.selectedButton != null)
		{
			TIMetadataState timetadataState = TIMetadataState.LoadMetaData(this.selectedButton.saveInfo.path, true);
			this.metadataScreenController.RefreshUIWithMetaData(timetadataState, this.selectedButton.saveInfo.name);
		}
		if (this.selectedButton != null)
		{
			this.selectedButton.button.GetComponent<Image>().sprite = this.highlightedSprite;
			this.currentCallbackFn(new SaveFile?(this.selectedButton.saveInfo));
			return;
		}
		if (this.currentCallbackFn != null)
		{
			this.currentCallbackFn(null);
		}
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x000749F0 File Offset: 0x00072BF0
	private void OnEnable()
	{
		string saveFolderPath = CreateSaveFileScrollList.GetSaveFolderPath();
		if (!Directory.Exists(saveFolderPath))
		{
			try
			{
				Directory.CreateDirectory(saveFolderPath);
			}
			catch
			{
				Debug.Log("Unable to create directory at " + saveFolderPath);
			}
		}
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x00074A38 File Offset: 0x00072C38
	private void OnDisable()
	{
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x00074A3A File Offset: 0x00072C3A
	private void OnChanged(object source, FileSystemEventArgs e)
	{
		this.PopulateList();
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x00074A42 File Offset: 0x00072C42
	private void OnRenamed(object source, RenamedEventArgs e)
	{
	}

	// Token: 0x040014DE RID: 5342
	private Sprite normalSprite;

	// Token: 0x040014DF RID: 5343
	public Sprite highlightedSprite;

	// Token: 0x040014E0 RID: 5344
	public GameObject loadSaveGameButton;

	// Token: 0x040014E1 RID: 5345
	public Transform contentPanel;

	// Token: 0x040014E2 RID: 5346
	public LoadSaveButton selectedButton;

	// Token: 0x040014E3 RID: 5347
	public MetadataScreenController metadataScreenController;

	// Token: 0x040014E4 RID: 5348
	public CreateSaveFileScrollList.SelectionCallback currentCallbackFn;

	// Token: 0x040014E5 RID: 5349
	public int lastSaveFileIndex;

	// Token: 0x02000C2F RID: 3119
	// (Invoke) Token: 0x06006B90 RID: 27536
	public delegate void SelectionCallback(SaveFile? saveInfo);
}
