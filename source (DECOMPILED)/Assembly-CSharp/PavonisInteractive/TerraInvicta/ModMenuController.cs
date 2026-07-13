using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LapinerTools.Steam.UI;
using LapinerTools.uMyGUI;
using Microsoft.CSharp.RuntimeBinder;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Modding;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007D4 RID: 2004
	public class ModMenuController : MonoBehaviour
	{
		// Token: 0x0600484C RID: 18508 RVA: 0x001DA417 File Offset: 0x001D8617
		private void Start()
		{
			this.Initialize();
		}

		// Token: 0x0600484D RID: 18509 RVA: 0x001DA420 File Offset: 0x001D8620
		private void Initialize()
		{
			this.LoadLocalizedText();
			this.useModsToggle.isOn = TIPlayerProfileManager.GetValue("UseMods") == "True";
			this.init = true;
			if (!TIPlayerProfileManager.useMods || !SteamManager.Initialized)
			{
				return;
			}
			this.steamWorkshopBrowsePanel.SetActive(true);
			this.RefreshInstalledMods();
		}

		// Token: 0x0600484E RID: 18510 RVA: 0x001DA47C File Offset: 0x001D867C
		public void LoadLocalizedText()
		{
			this.moddingTitleText.SetText(Loc.T("UI.StartScreen.Mods"));
			this.tabWorkshopBrowseText.SetText(Loc.T("UI.StartScreen.Mods.WorkshopBrowse"));
			this.tabWorkshopUploadText.SetText(Loc.T("UI.StartScreen.Mods.UploadToSteamWorkshop"));
			this.modsRefreshText.SetText(Loc.T("UI.StartScreen.Mods.ManualRefresh"));
			this.WorkshopUploadTitleText.SetText(Loc.T("UI.StartScreen.Mods.UploadToSteamWorkshop"));
			this.modNameLabelText.SetText(Loc.T("UI.StartScreen.Mods.WorkshopUploadModName"));
			this.modDescLabelText.SetText(Loc.T("UI.StartScreen.Mods.WorkshopUploadModDesc"));
			this.modTagLabelText.SetText(Loc.T("UI.StartScreen.Mods.SelectTag"));
			this.modExplorerHereText.SetText(Loc.T("UI.StartScreen.Mods.WorkshopUploadModFolder"));
			this.modUploadText.SetText(Loc.T("UI.StartScreen.Mods.WorkshopUploadSubmit"));
			this.modUploadHelpText.SetText(Loc.T("UI.StartScreen.Mods.WorkshopUploadModHelp"));
			this.modUseModsText.SetText(Loc.T("UI.StartScreen.Mods.UseMods"));
			this.modUseModsDescriptionText.SetText(Loc.T("UI.StartScreen.Mods.UseModsDescription"));
			this.modUpdateButtonText.SetText(Loc.T("UI.StartScreen.Mods.UpdateMod"));
		}

		// Token: 0x0600484F RID: 18511 RVA: 0x001DA5B0 File Offset: 0x001D87B0
		public void SetSteamWorkshopTabs()
		{
			this.mainModPanel.SetActive(true);
			this.RefreshInstalledMods();
			this.steamWorkshopUploadPanel.SetActive(false);
			this.steamWorkshopBrowsePanel.SetActive(false);
			this.tabWorkshopBrowseText.transform.parent.gameObject.SetActive(false);
			this.tabWorkshopUploadText.transform.parent.gameObject.SetActive(false);
			this.tabWorkshopBrowseText.transform.parent.gameObject.SetActive(SteamManager.Initialized);
			this.tabWorkshopUploadText.transform.parent.gameObject.SetActive(SteamManager.Initialized);
		}

		// Token: 0x06004850 RID: 18512 RVA: 0x001DA65B File Offset: 0x001D885B
		public void OnClickBackToMainPanel()
		{
			this.steamWorkshopUploadPanel.SetActive(false);
			this.steamWorkshopBrowsePanel.SetActive(false);
			this.mainModPanel.SetActive(true);
		}

		// Token: 0x06004851 RID: 18513 RVA: 0x001DA681 File Offset: 0x001D8881
		public void OnToggleUseMods()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			TIPlayerProfileManager.useMods = this.useModsToggle.isOn;
			if (this.init)
			{
				TIPlayerProfileManager.SavePlayerConfig();
			}
		}

		// Token: 0x06004852 RID: 18514 RVA: 0x001DA6AC File Offset: 0x001D88AC
		public void OnClickTabSteamWorkshopUpload()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SwitchTabInTabbedPane", false, false);
			this.mainModPanel.SetActive(false);
			this.steamWorkshopUploadPanel.SetActive(true);
			this.steamWorkshopBrowsePanel.SetActive(false);
		}

		// Token: 0x06004853 RID: 18515 RVA: 0x001DA6E0 File Offset: 0x001D88E0
		public void OnClickTabSteamWorkshopBrowse()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SwitchTabInTabbedPane", false, false);
			this.modManager.GetEnabledModFiles();
			this.mainModPanel.SetActive(false);
			this.steamWorkshopUploadPanel.SetActive(false);
			if (this.pulledPublishedItems)
			{
				this.pulledPublishedItems = false;
				this.workshopBrowser.PulledPublishedItems();
			}
			this.workshopBrowser.LoadItems(1);
			this.steamWorkshopBrowsePanel.SetActive(true);
		}

		// Token: 0x06004854 RID: 18516 RVA: 0x001DA74F File Offset: 0x001D894F
		public void OnClickUpdateOwnedItem()
		{
			this.pulledPublishedItems = true;
			this.ownedItemPopup.ShowOwnedModPopup();
		}

		// Token: 0x06004855 RID: 18517 RVA: 0x001DA764 File Offset: 0x001D8964
		public void ShowModWarningDialog(string warningHeader, string warningDesc)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Decline", false, false);
			this.modWarningObject.SetActive(true);
			this.modWarningHeaderText.SetText(warningHeader);
			this.modWarningDescriptionText.SetText(warningDesc);
			this.modWarningConfirmText.SetText(Loc.T("UI.Councilor.Orgs.AcknowledgeButton"));
		}

		// Token: 0x06004856 RID: 18518 RVA: 0x001DA7B6 File Offset: 0x001D89B6
		public void OnClickCloseModWarningDialog()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.modWarningObject.SetActive(false);
		}

		// Token: 0x06004857 RID: 18519 RVA: 0x001DA7D0 File Offset: 0x001D89D0
		public void OnClickRefreshInstalledMods()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.RefreshInstalledMods();
		}

		// Token: 0x06004858 RID: 18520 RVA: 0x001DA7E4 File Offset: 0x001D89E4
		public void RefreshInstalledMods()
		{
			ModManager component = base.GetComponent<ModManager>();
			component.enabled = true;
			List<string> enabledModFiles = component.GetEnabledModFiles();
			List<string> disabledModFiles = component.GetDisabledModFiles();
			int num = 0;
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			string[] array = new string[] { "/ModInfo.json" };
			foreach (string text in enabledModFiles)
			{
				if (text.Contains("ModInfo.json"))
				{
					num++;
					list.Add(text);
				}
			}
			foreach (string text2 in disabledModFiles)
			{
				if (text2.Contains("ModInfo.json"))
				{
					num++;
					list2.Add(text2);
				}
			}
			this.modListManager.SetListSize<ModItemListItemController>(num, false, false);
			int num2 = 0;
			using (IEnumerator<object> enumerator2 = this.modListManager.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (ModMenuController.<>o__42.<>p__0 == null)
					{
						ModMenuController.<>o__42.<>p__0 = CallSite<Func<CallSite, object, ModItemListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ModItemListItemController), typeof(ModMenuController)));
					}
					ModItemListItemController modItemListItemController = ModMenuController.<>o__42.<>p__0.Target(ModMenuController.<>o__42.<>p__0, enumerator2.Current);
					if (num2 < list.Count)
					{
						modItemListItemController.Init(this);
						string text3 = list[num2].Split(array, StringSplitOptions.None)[0];
						modItemListItemController.modName.text = text3;
						bool flag = TIPlayerProfileManager.subscribedMods.ContainsKey(text3.Replace("Mods/Enabled/", ""));
						modItemListItemController.UpdateListItem(ModItemListItemController.ModStatus.Enabled, flag);
					}
					else
					{
						modItemListItemController.Init(this);
						string text4 = list2[num2 - list.Count].Split(array, StringSplitOptions.None)[0];
						modItemListItemController.modName.text = text4;
						bool flag2 = TIPlayerProfileManager.subscribedMods.ContainsKey(text4.Replace("Mods/Disabled/", ""));
						modItemListItemController.UpdateListItem(ModItemListItemController.ModStatus.Disabled, flag2);
					}
					num2++;
				}
			}
		}

		// Token: 0x06004859 RID: 18521 RVA: 0x001DAA48 File Offset: 0x001D8C48
		public void PlayCloseModMenuAudio()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
		}

		// Token: 0x04002954 RID: 10580
		public ModManager modManager;

		// Token: 0x04002955 RID: 10581
		public ListManagerBase modListManager;

		// Token: 0x04002956 RID: 10582
		public SteamWorkshopUpdateOwnedItemExampleStatic ownedItemPopup;

		// Token: 0x04002957 RID: 10583
		public SteamWorkshopUIBrowse workshopBrowser;

		// Token: 0x04002958 RID: 10584
		private uMyGUI_Dropdown ownedModDropdown;

		// Token: 0x04002959 RID: 10585
		public GameObject mainModPanel;

		// Token: 0x0400295A RID: 10586
		public GameObject steamWorkshopUploadPanel;

		// Token: 0x0400295B RID: 10587
		public GameObject steamWorkshopBrowsePanel;

		// Token: 0x0400295C RID: 10588
		public GameObject modWarningObject;

		// Token: 0x0400295D RID: 10589
		public Toggle useModsToggle;

		// Token: 0x0400295E RID: 10590
		public TMP_Text moddingTitleText;

		// Token: 0x0400295F RID: 10591
		public TMP_Text tabWorkshopBrowseText;

		// Token: 0x04002960 RID: 10592
		public TMP_Text tabWorkshopUploadText;

		// Token: 0x04002961 RID: 10593
		public TMP_Text modsRefreshText;

		// Token: 0x04002962 RID: 10594
		public TMP_Text WorkshopUploadTitleText;

		// Token: 0x04002963 RID: 10595
		public TMP_Text modNameLabelText;

		// Token: 0x04002964 RID: 10596
		public TMP_Text modDescLabelText;

		// Token: 0x04002965 RID: 10597
		public TMP_Text modTagLabelText;

		// Token: 0x04002966 RID: 10598
		public TMP_Text modExplorerHereText;

		// Token: 0x04002967 RID: 10599
		public TMP_Text modUploadText;

		// Token: 0x04002968 RID: 10600
		public TMP_Text modUploadHelpText;

		// Token: 0x04002969 RID: 10601
		public TMP_Text modUseModsText;

		// Token: 0x0400296A RID: 10602
		public TMP_Text modUseModsDescriptionText;

		// Token: 0x0400296B RID: 10603
		public TMP_Text modWarningHeaderText;

		// Token: 0x0400296C RID: 10604
		public TMP_Text modWarningDescriptionText;

		// Token: 0x0400296D RID: 10605
		public TMP_Text modWarningConfirmText;

		// Token: 0x0400296E RID: 10606
		public TMP_Text modUpdateButtonText;

		// Token: 0x0400296F RID: 10607
		public TMP_Text modSearchPlaceholderText;

		// Token: 0x04002970 RID: 10608
		private bool init;

		// Token: 0x04002971 RID: 10609
		private bool pulledPublishedItems;
	}
}
