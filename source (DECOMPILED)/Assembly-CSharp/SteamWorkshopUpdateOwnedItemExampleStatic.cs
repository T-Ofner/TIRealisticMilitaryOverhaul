using System;
using System.IO;
using LapinerTools.Steam;
using LapinerTools.Steam.Data;
using LapinerTools.Steam.UI;
using LapinerTools.uMyGUI;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200040C RID: 1036
public class SteamWorkshopUpdateOwnedItemExampleStatic : MonoBehaviour
{
	// Token: 0x06001527 RID: 5415 RVA: 0x00068435 File Offset: 0x00066635
	private void Start()
	{
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x00068437 File Offset: 0x00066637
	private void OnEnable()
	{
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x0006843C File Offset: 0x0006663C
	public void ShowOwnedModPopup()
	{
		SteamMainBase<SteamWorkshopMain>.Instance.IsDebugLogEnabled = true;
		if (SteamWorkshopUIUpload.Instance == null)
		{
			string text = "SteamWorkshopUpdateOwnedItemExampleStatic: you have no SteamWorkshopUIUpload in this scene! Please drag an drop the 'SteamWorkshopItemUpload' prefab from 'LapinerTools/Steam/Workshop' into your Canvas object!";
			Debug.LogError(text);
			((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText("Error", text);
			return;
		}
		uMyGUI_PopupManager.Instance.ShowPopup("loading");
		SteamMainBase<SteamWorkshopMain>.Instance.Sorting = new WorkshopSortMode(EWorkshopSource.OWNED);
		SteamMainBase<SteamWorkshopMain>.Instance.GetItemList(1U, new Action<WorkshopItemListEventArgs>(this.OnOwnedItemListLoaded));
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x000684C8 File Offset: 0x000666C8
	private void OnOwnedItemListLoaded(WorkshopItemListEventArgs p_itemListArgs)
	{
		uMyGUI_PopupManager.Instance.HidePopup("loading");
		if (p_itemListArgs.IsError)
		{
			return;
		}
		if (p_itemListArgs.ItemList.Items.Count > 0)
		{
			string[] array = new string[p_itemListArgs.ItemList.Items.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = p_itemListArgs.ItemList.Items[i].Name;
			}
			((uMyGUI_PopupDropdown)uMyGUI_PopupManager.Instance.ShowPopup("dropdown")).SetEntries(array).SetOnSelected(delegate(int p_selectedIndex)
			{
				this.OnOwnedItemSelectedForUpdate(p_itemListArgs.ItemList.Items[p_selectedIndex]);
			}).SetText("Select Item", "Select the item, which you want to update");
			return;
		}
		((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText(Loc.T("UI.StartScreen.Mods.ModWarningNoItemsFoundHeader"), Loc.T("UI.StartScreen.Mods.ModWarningNoItemsFoundDescription")).ShowButton("ok");
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x000685E0 File Offset: 0x000667E0
	private void OnOwnedItemSelectedForUpdate(WorkshopItem p_item)
	{
		uMyGUI_PopupManager.Instance.HidePopup("dropdown");
		if (!p_item.IsInstalled)
		{
			((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText("Not Installed", "This item is not installed. Please subscribe this item first!").ShowButton("ok");
			this.Start();
			return;
		}
		WorkshopItemUpdate workshopItemUpdate = new WorkshopItemUpdate(p_item);
		string text = Path.Combine(workshopItemUpdate.ContentPath, "ItemData.txt");
		if (!File.Exists(text))
		{
			string text2 = "Save your item/level/mod data here.\nIt does not need to be a text file. Any file type is supported (binary, images, etc...).\nYou can save multiple files, Steam items are folders (not single files).\n";
			File.WriteAllText(Path.Combine(workshopItemUpdate.ContentPath, "ItemData.txt"), text2);
		}
		if (File.Exists(text))
		{
			File.AppendAllText(text, "\nUpdate - " + DateTime.Now.ToString());
			SteamWorkshopUIUpload.Instance.SetItemData(workshopItemUpdate);
			return;
		}
		((uMyGUI_PopupText)uMyGUI_PopupManager.Instance.ShowPopup("text")).SetText("Not Installed", "This item is subscribed, but not installed. Please sync local files in Steam!").ShowButton("ok");
		this.Start();
	}
}
