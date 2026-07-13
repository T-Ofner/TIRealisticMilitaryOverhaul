using System;
using System.Collections.Generic;
using System.IO;
using LapinerTools.Steam;
using LapinerTools.Steam.Data;
using LapinerTools.Steam.UI;
using LapinerTools.uMyGUI;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200040B RID: 1035
public class SteamWorkshopUpdateItemFromFolderExampleStatic : MonoBehaviour
{
	// Token: 0x06001524 RID: 5412 RVA: 0x00068238 File Offset: 0x00066438
	private void Start()
	{
		SteamMainBase<SteamWorkshopMain>.Instance.IsDebugLogEnabled = true;
		if (SteamWorkshopUIUpload.Instance == null)
		{
			string text = "SteamWorkshopUpdateItemFromFolderExampleStatic: you have no SteamWorkshopUIUpload in this scene! Please drag an drop the 'SteamWorkshopItemUpload' prefab from 'LapinerTools/Steam/Workshop' into your Canvas object!";
			Debug.LogError(text);
			((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText("Error", text);
			return;
		}
		List<WorkshopItemUpdate> itemsAvailableForUpdate = new List<WorkshopItemUpdate>();
		foreach (string text2 in Directory.GetDirectories(Application.persistentDataPath))
		{
			WorkshopItemUpdate itemUpdateFromFolder = SteamMainBase<SteamWorkshopMain>.Instance.GetItemUpdateFromFolder(text2);
			if (itemUpdateFromFolder != null)
			{
				itemsAvailableForUpdate.Add(itemUpdateFromFolder);
			}
		}
		if (itemsAvailableForUpdate.Count > 0)
		{
			string[] array = new string[itemsAvailableForUpdate.Count];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = itemsAvailableForUpdate[j].Name;
			}
			((uMyGUI_PopupDropdown)uMyGUI_PopupManager.Instance.ShowPopup("dropdown")).SetEntries(array).SetOnSelected(delegate(int p_selectedIndex)
			{
				this.OnExistingItemSelectedForUpdate(itemsAvailableForUpdate[p_selectedIndex]);
			}).SetText("Select Item", "Select the item, which you want to update");
			return;
		}
		((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText(Loc.T("UI.StartScreen.Mods.ModWarningNoItemsFoundHeader"), Loc.T("UI.StartScreen.Mods.ModWarningNoItemsFoundDescription")).ShowButton("ok");
	}

	// Token: 0x06001525 RID: 5413 RVA: 0x000683A0 File Offset: 0x000665A0
	private void OnExistingItemSelectedForUpdate(WorkshopItemUpdate p_updateExistingItem)
	{
		uMyGUI_PopupManager.Instance.HidePopup("dropdown");
		string text = Path.Combine(p_updateExistingItem.ContentPath, "ItemData.txt");
		if (File.Exists(text))
		{
			File.AppendAllText(text, "\nUpdate - " + DateTime.Now.ToString());
			SteamWorkshopUIUpload.Instance.SetItemData(p_updateExistingItem);
			return;
		}
		((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText("Content File Is Missing", "Have you changed this item's data?!").ShowButton("ok");
	}
}
