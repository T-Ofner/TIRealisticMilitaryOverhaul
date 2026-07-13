using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Modding;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006F0 RID: 1776
	public class NamelistManager
	{
		// Token: 0x06002A31 RID: 10801 RVA: 0x000E5344 File Offset: 0x000E3544
		public NamelistManager()
		{
			Log.Time("<color=#00cc00>LoadTime:</color> Load Namelists", delegate
			{
				this.LoadNamelists(true);
			}, true, true);
			Loc.OnLanguageChangedEvent += this.OnLanguageChangedEvent;
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x000E5378 File Offset: 0x000E3578
		public void LoadNamelists(bool startup)
		{
			if (startup)
			{
				TIPlayerProfileManager.LoadPlayerConfig(true);
			}
			if (TIPlayerProfileManager.useMods && !TIPlayerProfileManager.loadingFailureDueToMods)
			{
				this.StageModNameLists();
			}
			this.namelists = new Dictionary<Type, INamelist>();
			try
			{
				this.Load<CouncilorName>(new CouncilorNameParser());
				this.Load<OrgName>(new OrgNameParser());
				this.Load<SpaceAssetName>(new SpaceAssetNameParser());
			}
			catch (Exception ex) when (TIPlayerProfileManager.useMods && !TIPlayerProfileManager.loadingFailureDueToMods)
			{
				TIPlayerProfileManager.HandleModFailure();
				Debug.LogError("Mod Manager failed to parse Namelists: " + ex.Message);
				StartMenuController startMenuController = global::UnityEngine.Object.FindObjectOfType<StartMenuController>();
				if (startMenuController != null)
				{
					startMenuController.BankModFailureWarning("UI.StartScreen.Mods.ModWarningHeaderFailGeneral", "UI.StartScreen.Mods.ModWarningDescriptionFailGeneral", ex.Message, string.Join("\n", ModTemplateManager.nameListModPaths));
				}
			}
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x000E5458 File Offset: 0x000E3658
		private void OnLanguageChangedEvent()
		{
			this.LoadNamelists(false);
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x000E5461 File Offset: 0x000E3661
		public bool TryGetName<TKey>(TKey key, out string name) where TKey : INamelistKey<TKey>
		{
			name = this.GetName<TKey>(key);
			return !string.IsNullOrEmpty(name);
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x000E5478 File Offset: 0x000E3678
		public string GetName<TKey>(TKey key) where TKey : INamelistKey<TKey>
		{
			INamelist namelist;
			if (this.namelists.TryGetValue(typeof(TKey), out namelist))
			{
				return ((INamelist<TKey>)namelist).GetName(key);
			}
			return "NoNameList";
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x000E54B0 File Offset: 0x000E36B0
		private void Load<TKey>(INamelistParser<TKey> parser) where TKey : INamelistKey<TKey>
		{
			string text = Application.streamingAssetsPath + "/Namelists";
			if (Error.IsDirectoryMissing(text))
			{
				return;
			}
			Type typeFromHandle = typeof(TKey);
			string text2 = text + "/" + typeFromHandle.Name + ".csv";
			List<string> list = new List<string>();
			if (TIPlayerProfileManager.useMods)
			{
				foreach (string text3 in ModTemplateManager.nameListModPaths)
				{
					if (text3.Contains(typeFromHandle.Name + ".csv"))
					{
						if (JsonController.IsReplaceableModFile(text3.Split(new string[] { typeFromHandle.Name + ".csv" }, StringSplitOptions.None)[0], text3))
						{
							text2 = text3;
						}
						else
						{
							list.Add(text3);
						}
					}
				}
			}
			if (Error.IsFileMissing(text2))
			{
				return;
			}
			Namelist<TKey> namelist = new Namelist<TKey>(text2, parser, list);
			this.namelists.Add(typeFromHandle, namelist);
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x000E55BC File Offset: 0x000E37BC
		private void StageModNameLists()
		{
			Debug.Log("Staging Mod Namelists");
			TIPlayerProfileManager.VerifyModDirectories();
			ModTemplateManager.LoadNameListMods();
			Debug.Log("Done Staging Mod Namelists");
		}

		// Token: 0x04002024 RID: 8228
		private Dictionary<Type, INamelist> namelists;
	}
}
