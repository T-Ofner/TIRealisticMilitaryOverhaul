using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FMOD.Studio;
using FMODUnity;
using PavonisInteractive.TerraInvicta.Modding;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007D5 RID: 2005
	public class ModTemplateManager
	{
		// Token: 0x0600485B RID: 18523 RVA: 0x001DAA60 File Offset: 0x001D8C60
		public static void LoadJsonFromDLC()
		{
			ModTemplateManager.jsonDLCs.Clear();
			foreach (string text in (from s in ModTemplateManager.GetDLCContent(true)
				where s.Contains(".json") && !s.Contains("ModInfo.json")
				select s).ToList<string>())
			{
				if (ModTemplateManager.jsonController == null)
				{
					ModTemplateManager.jsonController = new JsonController();
				}
				JsonMod jsonMod = ModTemplateManager.jsonController.LoadJson(text);
				if (jsonMod == null)
				{
					Debug.LogWarning("Mod Manager Failed loading DLC content on: " + text);
					break;
				}
				ModTemplateManager.jsonMods.Add(jsonMod);
				Debug.Log("DLC Template Found: " + jsonMod.ModFilePath);
			}
		}

		// Token: 0x0600485C RID: 18524 RVA: 0x001DAB34 File Offset: 0x001D8D34
		public static void LoadJsonMods()
		{
			ModTemplateManager.jsonMods.Clear();
			Debug.Log("Setting Up Directories");
			foreach (string text in (from s in ModTemplateManager.GetEnabledModFiles(true)
				where s.Contains(".json") && !s.Contains("ModInfo.json")
				select s).ToList<string>())
			{
				if (ModTemplateManager.jsonController == null)
				{
					ModTemplateManager.jsonController = new JsonController();
				}
				JsonMod jsonMod = ModTemplateManager.jsonController.LoadJson(text);
				if (jsonMod == null)
				{
					Debug.LogWarning("Mod Manager Failed on: " + text);
					break;
				}
				ModTemplateManager.jsonMods.Add(jsonMod);
				Debug.Log("Mod Template Found: " + jsonMod.ModFilePath);
			}
		}

		// Token: 0x0600485D RID: 18525 RVA: 0x001DAC14 File Offset: 0x001D8E14
		public static void LoadNameListMods()
		{
			ModTemplateManager.nameListModPaths.Clear();
			List<string> list = (from s in ModTemplateManager.GetEnabledModFiles(false)
				where s.Contains("CouncilorName.csv") || s.Contains("OrgName.csv") || s.Contains("SpaceAssetName.csv")
				select s).ToList<string>();
			List<ModTemplateManager.NameListModInfo> list2 = new List<ModTemplateManager.NameListModInfo>();
			new List<int>();
			new List<string>();
			foreach (string text in list)
			{
				if (text == null)
				{
					Debug.LogWarning("Mod Manager Failed on: " + text);
					return;
				}
				list2.Add(new ModTemplateManager.NameListModInfo
				{
					path = text,
					loadOrder = JsonController.GetModLoadOrder(text)
				});
				Debug.Log("NameList Mod Template Found: " + text);
			}
			list2 = list2.OrderBy<ModTemplateManager.NameListModInfo, int>((ModTemplateManager.NameListModInfo o) => o.loadOrder).ToList<ModTemplateManager.NameListModInfo>();
			foreach (ModTemplateManager.NameListModInfo nameListModInfo in list2)
			{
				ModTemplateManager.nameListModPaths.Add(nameListModInfo.path);
			}
		}

		// Token: 0x0600485E RID: 18526 RVA: 0x001DAD64 File Offset: 0x001D8F64
		public static void LoadFMODBankMods()
		{
			ModTemplateManager.FMODBankModPaths.Clear();
			List<string> list = (from s in ModTemplateManager.GetEnabledModFiles(false)
				where s.Contains(".bank") && !s.Contains(".guids")
				select s).ToList<string>();
			List<ModTemplateManager.FmodBankModInfo> list2 = new List<ModTemplateManager.FmodBankModInfo>();
			new List<int>();
			new List<string>();
			foreach (string text in list)
			{
				if (text == null)
				{
					Debug.LogWarning("Mod Manager Failed on: " + text);
					return;
				}
				list2.Add(new ModTemplateManager.FmodBankModInfo
				{
					path = text,
					loadOrder = JsonController.GetModLoadOrder(text)
				});
				Debug.Log("Audio Bank Mod Found: " + text);
			}
			list2 = list2.OrderBy<ModTemplateManager.FmodBankModInfo, int>((ModTemplateManager.FmodBankModInfo o) => o.loadOrder).ToList<ModTemplateManager.FmodBankModInfo>();
			foreach (ModTemplateManager.FmodBankModInfo fmodBankModInfo in list2)
			{
				ModTemplateManager.FMODBankModPaths.Add(fmodBankModInfo.path);
			}
			foreach (string text2 in ModTemplateManager.FMODBankModPaths)
			{
				Debug.Log("Loading mod audio bank " + text2);
				Bank bank;
				RuntimeManager.StudioSystem.loadBankFile(text2, LOAD_BANK_FLAGS.NORMAL, out bank);
			}
		}

		// Token: 0x0600485F RID: 18527 RVA: 0x001DAF14 File Offset: 0x001D9114
		public static List<JsonMod> GetModsForTemplate(string fileName)
		{
			List<JsonMod> list = new List<JsonMod>();
			foreach (JsonMod jsonMod in ModTemplateManager.jsonMods)
			{
				if (jsonMod.ModFileName == fileName + ".json")
				{
					list.Add(jsonMod);
				}
			}
			list = list.OrderBy<JsonMod, int>((JsonMod o) => o.LoadOrder).ToList<JsonMod>();
			return list;
		}

		// Token: 0x06004860 RID: 18528 RVA: 0x001DAFB0 File Offset: 0x001D91B0
		public static List<string> GetDLCContent(bool logging = true)
		{
			ModManager.dlcDirectories.Clear();
			ModManager.dlcNames.Clear();
			ModManager.dlcAssetbundles.Clear();
			ModManager.dlcAssetbundleManifestFiles.Clear();
			if (!Directory.Exists("DLC_Content"))
			{
				return null;
			}
			if (logging)
			{
				Debug.Log("Getting All DLC Content");
			}
			List<string> list = new List<string>();
			string[] array = Directory.EnumerateDirectories("DLC_Content/").ToArray<string>();
			List<string> list2 = new List<string>();
			foreach (string text in array)
			{
				list2.AddRange(Directory.GetFiles(text, "*.*", SearchOption.AllDirectories).ToList<string>());
				ModManager.dlcDirectories.Add(text);
				string[] array3 = new string[] { "DLC_Content/" };
				ModManager.dlcNames.Add(text.Split(array3, StringSplitOptions.None)[1]);
				if (logging)
				{
					Debug.Log("Adding DLC Directory: " + text);
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				list2[j] = list2[j].Replace("\\", "/");
				if (list2[j].Contains(".manifest") && !list2[j].Contains(".meta"))
				{
					ModManager.dlcAssetbundleManifestFiles.Add(list2[j]);
					ModManager.dlcAssetbundles.Add(list2[j].Replace(".manifest", ""));
				}
				if (logging)
				{
					Debug.Log(list2[j]);
				}
			}
			return list;
		}

		// Token: 0x06004861 RID: 18529 RVA: 0x001DB134 File Offset: 0x001D9334
		public static List<string> GetEnabledModFiles(bool logging = true)
		{
			Debug.Log("Getting All Mod Files");
			ModManager.ModDirectories.Clear();
			ModManager.ModAssetBundleManifestFiles.Clear();
			ModManager.ModAssetBundles.Clear();
			ModManager.ModNames.Clear();
			ModManager.DisabledModDirectories.Clear();
			ModManager.DisabledModNames.Clear();
			if (!Directory.Exists("Mods/Enabled"))
			{
				Directory.CreateDirectory("Mods/Enabled");
			}
			if (!Directory.Exists("Mods/Disabled"))
			{
				Directory.CreateDirectory("Mods/Disabled");
			}
			string[] array = Directory.EnumerateDirectories("Mods/Enabled/").ToArray<string>();
			List<string> list = new List<string>();
			foreach (string text in array)
			{
				list.AddRange(Directory.GetFiles(text, "*.*", SearchOption.AllDirectories).ToList<string>());
				ModManager.ModDirectories.Add(text);
				string[] array3 = new string[] { "Mods/Enabled/" };
				ModManager.ModNames.Add(text.Split(array3, StringSplitOptions.None)[1]);
				if (logging)
				{
					Debug.Log("Adding Enabled Mod Directory: " + text);
				}
			}
			string[] array4 = Directory.EnumerateDirectories("Mods/Disabled/").ToArray<string>();
			List<string> list2 = new List<string>();
			foreach (string text2 in array4)
			{
				list2.AddRange(Directory.GetFiles(text2, "*.*", SearchOption.AllDirectories).ToList<string>());
				ModManager.DisabledModDirectories.Add(text2);
				string[] array5 = new string[] { "Mods/Disabled/" };
				ModManager.DisabledModNames.Add(text2.Split(array5, StringSplitOptions.None)[1]);
				if (!Application.isEditor && logging)
				{
					Debug.Log("Adding Disabled Mod Directory: " + text2);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j] = list[j].Replace("\\", "/");
				if (list[j].Contains(".manifest") && !list[j].Contains(".meta"))
				{
					ModManager.ModAssetBundleManifestFiles.Add(list[j]);
					ModManager.ModAssetBundles.Add(list[j].Replace(".manifest", ""));
				}
				if (logging)
				{
					Debug.Log(list[j]);
				}
			}
			for (int k = 0; k < list2.Count; k++)
			{
				list2[k] = list2[k].Replace("\\", "/");
			}
			ModTemplateManager.disabledModFiles = list2;
			return list;
		}

		// Token: 0x04002972 RID: 10610
		public static List<JsonMod> jsonMods = new List<JsonMod>();

		// Token: 0x04002973 RID: 10611
		public static List<JsonMod> jsonDLCs = new List<JsonMod>();

		// Token: 0x04002974 RID: 10612
		private static JsonController jsonController;

		// Token: 0x04002975 RID: 10613
		private static List<string> disabledModFiles = new List<string>();

		// Token: 0x04002976 RID: 10614
		public static List<string> nameListModPaths = new List<string>();

		// Token: 0x04002977 RID: 10615
		public static List<string> FMODBankModPaths = new List<string>();

		// Token: 0x02000F7E RID: 3966
		public class NameListModInfo
		{
			// Token: 0x04005DE9 RID: 24041
			public string path;

			// Token: 0x04005DEA RID: 24042
			public int loadOrder;
		}

		// Token: 0x02000F7F RID: 3967
		public class FmodBankModInfo
		{
			// Token: 0x04005DEB RID: 24043
			public string path;

			// Token: 0x04005DEC RID: 24044
			public int loadOrder;
		}
	}
}
