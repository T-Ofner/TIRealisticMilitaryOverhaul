using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using Steamworks;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Modding
{
	// Token: 0x0200094D RID: 2381
	public class ModManager : MonoBehaviour
	{
		// Token: 0x06005A87 RID: 23175 RVA: 0x002B1C58 File Offset: 0x002AFE58
		private void Start()
		{
			this.modMenuController = base.GetComponent<ModMenuController>();
			if (!TIPlayerProfileManager.useMods)
			{
				return;
			}
			Debug.Log("Starting Mod Manager");
			this.modMapper = new ModMapper();
			this.jsonController = new JsonController();
		}

		// Token: 0x06005A88 RID: 23176 RVA: 0x002B1C8E File Offset: 0x002AFE8E
		public List<string> GetDisabledModFiles()
		{
			return this.disabledModFiles;
		}

		// Token: 0x06005A89 RID: 23177 RVA: 0x002B1C98 File Offset: 0x002AFE98
		public List<string> GetEnabledModFiles()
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
				Debug.Log("Adding Enabled Mod Directory: " + text);
			}
			string[] array4 = Directory.EnumerateDirectories("Mods/Disabled/").ToArray<string>();
			List<string> list2 = new List<string>();
			foreach (string text2 in array4)
			{
				list2.AddRange(Directory.GetFiles(text2, "*.*", SearchOption.AllDirectories).ToList<string>());
				ModManager.DisabledModDirectories.Add(text2);
				string[] array5 = new string[] { "Mods/Disabled/" };
				ModManager.DisabledModNames.Add(text2.Split(array5, StringSplitOptions.None)[1]);
				if (!Application.isEditor)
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
				Debug.Log(list[j]);
			}
			for (int k = 0; k < list2.Count; k++)
			{
				list2[k] = list2[k].Replace("\\", "/");
			}
			this.disabledModFiles = list2;
			return list;
		}

		// Token: 0x06005A8A RID: 23178 RVA: 0x002B1F08 File Offset: 0x002B0108
		public void DisableMod(string mod)
		{
			Debug.Log("Disabling: " + mod);
			if (!Directory.Exists(mod.Replace("Enabled", "Disabled")))
			{
				Directory.Move(mod, mod.Replace("Enabled", "Disabled"));
				Debug.Log("Successfully Moved Files");
				this.modMenuController.RefreshInstalledMods();
				return;
			}
			this.modMenuController.ShowModWarningDialog(Loc.T("UI.StartScreen.Mods.ModWarningHeaderBadState"), Loc.T("UI.StartScreen.Mods.ModWarningDescriptionBadState", new object[] { mod.Replace("Mods/Enabled/", "") }));
		}

		// Token: 0x06005A8B RID: 23179 RVA: 0x002B1FA0 File Offset: 0x002B01A0
		public void EnableMod(string mod)
		{
			Debug.Log("Enabling: " + mod);
			if (!Directory.Exists(mod.Replace("Disabled", "Enabled")))
			{
				Directory.Move(mod, mod.Replace("Disabled", "Enabled"));
				Debug.Log("Successfully Moved Files");
				this.modMenuController.RefreshInstalledMods();
				return;
			}
			this.modMenuController.ShowModWarningDialog(Loc.T("UI.StartScreen.Mods.ModWarningHeaderBadState"), Loc.T("UI.StartScreen.Mods.ModWarningDescriptionBadState", new object[] { mod.Replace("Mods/Enabled/", "") }));
		}

		// Token: 0x06005A8C RID: 23180 RVA: 0x002B2038 File Offset: 0x002B0238
		public void DeleteMod(string mod)
		{
			Debug.Log("Deleting: " + mod);
			string[] array = mod.Split(new char[] { '/' });
			string text = array[array.Length - 1];
			if (TIPlayerProfileManager.subscribedMods.ContainsKey(text))
			{
				string[] array2 = TIPlayerProfileManager.subscribedMods[text].Split(new char[] { '\\' });
				uint num;
				uint.TryParse(array2[array2.Length - 1], out num);
				SteamUGC.UnsubscribeItem(new PublishedFileId_t((ulong)num));
				TIPlayerProfileManager.subscribedMods.Remove(text);
				TIPlayerProfileManager.SavePlayerConfig();
			}
			if (mod.Contains("Mods/Disabled/"))
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(mod);
				if (Utilities.CanDeleteDirectory(directoryInfo))
				{
					try
					{
						foreach (FileInfo fileInfo in from x in directoryInfo.GetFiles()
							orderby x.Name == "ModInfo.json"
							select x)
						{
							fileInfo.Delete();
						}
						Directory.Delete(mod, true);
						Debug.Log("Successfully Deleted: " + mod);
						goto IL_01C4;
					}
					catch (Exception)
					{
						this.modMenuController.ShowModWarningDialog(Loc.T("UI.StartScreen.Mods.ModWarningHeaderDeleteFail"), Loc.T("UI.StartScreen.Mods.ModWarningDescriptionDeleteFail"));
						if (!TIPlayerProfileManager.modsToUninstall.ContainsKey(mod.Replace("Mods/Disabled/", "")))
						{
							TIPlayerProfileManager.modsToUninstall.Add(mod.Replace("Mods/Disabled/", ""), mod);
							TIPlayerProfileManager.SavePlayerConfig();
						}
						goto IL_01C4;
					}
				}
				this.modMenuController.ShowModWarningDialog(Loc.T("UI.StartScreen.Mods.ModWarningHeaderDeleteFail"), Loc.T("UI.StartScreen.Mods.ModWarningDescriptionDeleteFail"));
				if (!TIPlayerProfileManager.modsToUninstall.ContainsKey(mod.Replace("Mods/Disabled/", "")))
				{
					TIPlayerProfileManager.modsToUninstall.Add(mod.Replace("Mods/Disabled/", ""), mod);
					TIPlayerProfileManager.SavePlayerConfig();
				}
				IL_01C4:
				this.modMenuController.RefreshInstalledMods();
			}
		}

		// Token: 0x06005A8D RID: 23181 RVA: 0x002B2230 File Offset: 0x002B0430
		public static void TryRemoveMod(string mod)
		{
			Debug.Log("Disabling: " + mod);
			if (!Directory.Exists(mod.Replace("Enabled", "Disabled")))
			{
				Directory.Move(mod, mod.Replace("Enabled", "Disabled"));
				Debug.Log("Successfully Moved Files");
			}
		}

		// Token: 0x06005A8E RID: 23182 RVA: 0x002B2284 File Offset: 0x002B0484
		private void ResetOldMods()
		{
		}

		// Token: 0x06005A8F RID: 23183 RVA: 0x002B2288 File Offset: 0x002B0488
		public void LoadJsonMods()
		{
			this.jsonMods.Clear();
			Debug.Log("Setting Up Directories");
			foreach (string text in (from s in this.GetEnabledModFiles()
				where s.Contains(".json") && !s.Contains("ModInfo.json")
				select s).ToList<string>())
			{
				if (this.jsonController == null)
				{
					this.jsonController = new JsonController();
				}
				JsonMod jsonMod = this.jsonController.LoadJson(text);
				if (jsonMod == null)
				{
					Debug.LogWarning("Mod Manager Failed on: " + text);
					this.hitFailure = true;
					break;
				}
				this.jsonMods.Add(jsonMod);
				Debug.Log("Mod Template Found: " + jsonMod.ModFilePath);
			}
		}

		// Token: 0x06005A90 RID: 23184 RVA: 0x002B2374 File Offset: 0x002B0574
		public List<JsonMod> GetModsForTemplate(string fileName)
		{
			List<JsonMod> list = new List<JsonMod>();
			foreach (JsonMod jsonMod in this.jsonMods)
			{
				if (jsonMod.ModFileName == fileName + ".json")
				{
					list.Add(jsonMod);
				}
			}
			list = list.OrderBy<JsonMod, int>((JsonMod o) => o.LoadOrder).ToList<JsonMod>();
			return list;
		}

		// Token: 0x06005A91 RID: 23185 RVA: 0x002B2414 File Offset: 0x002B0614
		private void ActivateMods()
		{
			this.ActivateJsonMods();
		}

		// Token: 0x06005A92 RID: 23186 RVA: 0x002B241C File Offset: 0x002B061C
		private void ActivateJsonMods()
		{
		}

		// Token: 0x06005A93 RID: 23187 RVA: 0x002B2420 File Offset: 0x002B0620
		private void GetModsConflict(ModType modType)
		{
			Debug.Log("Getting Mod Conflicts");
			if (modType == ModType.Json)
			{
				HashSet<string> modsUsingSameFile = new HashSet<string>((from x in this.jsonMods
					group x by x.ModFileName into g
					where g.Count<JsonMod>() > 1
					select g.Key).ToList<string>());
				List<JsonMod> list = (from x in this.jsonMods
					where modsUsingSameFile.Contains(x.ModFileName)
					select (x)).ToList<JsonMod>();
				using (List<JsonMod>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						JsonMod outterJsonMod = enumerator.Current;
						using (List<JsonMod>.Enumerator enumerator2 = list.GetEnumerator())
						{
							Func<Mod, bool> <>9__11;
							while (enumerator2.MoveNext())
							{
								JsonMod innerJsonMod = enumerator2.Current;
								if (outterJsonMod != innerJsonMod)
								{
									HashSet<string> dataNames = outterJsonMod.GetDataNames();
									HashSet<string> innerJsonDataNames = innerJsonMod.GetDataNames();
									if (dataNames.Any<string>((string x) => innerJsonDataNames.Contains(x)))
									{
										Func<Mod, bool> <>9__12;
										foreach (string text in (from x in dataNames
											select (x) into g
											where innerJsonDataNames.Contains(g)
											select g).ToList<string>())
										{
											JObject jobject = outterJsonMod.GetJObject(text);
											JObject innerJsonModJObject = innerJsonMod.GetJObject(text);
											List<string> list2 = (from x in jobject.Properties()
												select x.Name into g
												where (from y in innerJsonModJObject.Properties()
													select y.Name).Contains(g)
												select g).ToList<string>();
											list2.Remove("dataName");
											foreach (string text2 in list2)
											{
												IEnumerable<Mod> enumerable = this.conflictingMods;
												Func<Mod, bool> func;
												if ((func = <>9__11) == null)
												{
													func = (<>9__11 = (Mod mod) => mod != outterJsonMod);
												}
												if (enumerable.Any<Mod>(func) || this.conflictingMods.Count<Mod>() == 0)
												{
													this.conflictingMods.Add(outterJsonMod);
												}
												IEnumerable<Mod> enumerable2 = this.conflictingMods;
												Func<Mod, bool> func2;
												if ((func2 = <>9__12) == null)
												{
													func2 = (<>9__12 = (Mod mod) => mod != innerJsonMod || this.conflictingMods.Count<Mod>() == 0);
												}
												if (enumerable2.Any<Mod>(func2))
												{
													this.conflictingMods.Add(innerJsonMod);
												}
												outterJsonMod.errorList.Add(string.Concat(new string[] { "Duplicate keys: ", text2, " in file: ", outterJsonMod.ModFilePath, ", ", innerJsonMod.ModFilePath }));
												innerJsonMod.errorList.Add(string.Concat(new string[] { "Duplicate keys: ", text2, " in file: ", innerJsonMod.ModFilePath, ", ", outterJsonMod.ModFilePath }));
												this.modMapper.AddErrors(outterJsonMod.ModFilePath, new List<string> { string.Concat(new string[] { "Duplicate keys: \"", text2, "\" in file: \"", outterJsonMod.ModFilePath, "\", \"", innerJsonMod.ModFilePath, "\"" }) });
												this.modMapper.AddErrors(innerJsonMod.ModFilePath, new List<string> { string.Concat(new string[] { "Duplicate keys: \"", text2, "\" in file: \"", innerJsonMod.ModFilePath, "\", \"", outterJsonMod.ModFilePath, "\"" }) });
												this.modMapper.MarkModAsValid(outterJsonMod.ModFilePath, false);
												this.modMapper.MarkModAsValid(innerJsonMod.ModFilePath, false);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x040040C4 RID: 16580
		private JsonController jsonController;

		// Token: 0x040040C5 RID: 16581
		private ModMenuController modMenuController;

		// Token: 0x040040C6 RID: 16582
		private ModMapper modMapper;

		// Token: 0x040040C7 RID: 16583
		public List<JsonMod> jsonMods = new List<JsonMod>();

		// Token: 0x040040C8 RID: 16584
		private HashSet<Mod> conflictingMods = new HashSet<Mod>();

		// Token: 0x040040C9 RID: 16585
		private string localizationPath = Application.streamingAssetsPath + "/Localization/";

		// Token: 0x040040CA RID: 16586
		private List<string> disabledModFiles = new List<string>();

		// Token: 0x040040CB RID: 16587
		public static List<string> ModDirectories = new List<string>();

		// Token: 0x040040CC RID: 16588
		public static List<string> DisabledModDirectories = new List<string>();

		// Token: 0x040040CD RID: 16589
		public static List<string> ModAssetBundles = new List<string>();

		// Token: 0x040040CE RID: 16590
		public static List<string> ModAssetBundleManifestFiles = new List<string>();

		// Token: 0x040040CF RID: 16591
		public static List<string> ModNames = new List<string>();

		// Token: 0x040040D0 RID: 16592
		public static List<string> DisabledModNames = new List<string>();

		// Token: 0x040040D1 RID: 16593
		public static bool checkedForModUpdates;

		// Token: 0x040040D2 RID: 16594
		public static List<string> dlcDirectories = new List<string>();

		// Token: 0x040040D3 RID: 16595
		public static List<string> dlcAssetbundles = new List<string>();

		// Token: 0x040040D4 RID: 16596
		public static List<string> dlcAssetbundleManifestFiles = new List<string>();

		// Token: 0x040040D5 RID: 16597
		public static List<string> dlcNames = new List<string>();

		// Token: 0x040040D6 RID: 16598
		private bool hitFailure;

		// Token: 0x040040D7 RID: 16599
		public static readonly string[] WorkshopTags = new string[] { "None", "Balance", "Gameplay", "Total Conversion", "Translation", "UI", "Councilors", "Ships", "Utilities" };
	}
}
