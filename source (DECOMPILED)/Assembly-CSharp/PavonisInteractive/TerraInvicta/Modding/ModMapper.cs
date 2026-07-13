using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Modding
{
	// Token: 0x0200094F RID: 2383
	public class ModMapper
	{
		// Token: 0x06005A9F RID: 23199 RVA: 0x002B2B64 File Offset: 0x002B0D64
		public ModMapper()
		{
			this.SetupDirectories();
			this.SetupFiles();
			this.GetModMap();
		}

		// Token: 0x06005AA0 RID: 23200 RVA: 0x002B2BE4 File Offset: 0x002B0DE4
		private void SetupDirectories()
		{
			Debug.Log("Setting Up Directories");
			foreach (string text in this.requiredDirectories)
			{
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
			}
		}

		// Token: 0x06005AA1 RID: 23201 RVA: 0x002B2C4C File Offset: 0x002B0E4C
		private void SetupFiles()
		{
			Debug.Log("Setting Up Files");
			foreach (string text in this.requiredFiles)
			{
				if (!File.Exists(text))
				{
					StreamWriter streamWriter = new StreamWriter(text, false);
					streamWriter.Write("[]");
					streamWriter.Close();
				}
			}
		}

		// Token: 0x06005AA2 RID: 23202 RVA: 0x002B2CC4 File Offset: 0x002B0EC4
		public List<ModMap> GetModMap()
		{
			Debug.Log("Getting Mod Map");
			Debug.Log("Loading mod map.");
			string text = File.ReadAllText("Mods/Mods");
			try
			{
				this.cachedModMapList = JsonConvert.DeserializeObject<List<ModMap>>(text, new JsonConverter[]
				{
					new ExpandoObjectConverter()
				});
			}
			catch (Exception ex)
			{
				Debug.Log(ex);
				this.cachedModMapList = new List<ModMap>();
			}
			foreach (ModMap modMap in new List<ModMap>(this.cachedModMapList))
			{
				if (modMap.FilePath.Contains("ModInfo.json"))
				{
					this.cachedModMapList.Remove(modMap);
				}
			}
			return this.cachedModMapList;
		}

		// Token: 0x06005AA3 RID: 23203 RVA: 0x002B2D94 File Offset: 0x002B0F94
		public List<ModMap> ScanMods()
		{
			Debug.Log("Scanning Mods");
			Debug.Log("Scanning for new mods.");
			List<string> list = Directory.GetFiles("Mods/Enabled", "*", SearchOption.AllDirectories).ToList<string>();
			for (int i = 0; i < list.Count<string>(); i++)
			{
				list[i] = list[i].Replace("\\", "/");
			}
			foreach (string text in new List<string>(list))
			{
				if (text.Contains("ModInfo.json"))
				{
					list.Remove(text);
				}
			}
			foreach (string text2 in list)
			{
				HashAlgorithm hashAlgorithm = HashAlgorithm.Create();
				using (FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read))
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (byte b in hashAlgorithm.ComputeHash(fileStream))
					{
						stringBuilder.Append(b.ToString("X2"));
					}
					this.modMapList.Add(new ModMap
					{
						FilePath = text2,
						Hash = stringBuilder.ToString()
					});
				}
			}
			return this.modMapList;
		}

		// Token: 0x06005AA4 RID: 23204 RVA: 0x002B2F24 File Offset: 0x002B1124
		public bool IsModListCurrent()
		{
			Debug.Log("Checking If Mod Map Is Current");
			this.ScanMods();
			if (this.cachedModMapList == null || this.modMapList == null)
			{
				Debug.Log("Error loading mod list.");
				return false;
			}
			if (this.cachedModMapList.Count<ModMap>() == this.modMapList.Count<ModMap>())
			{
				using (List<ModMap>.Enumerator enumerator = this.cachedModMapList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ModMap cachedModMap = enumerator.Current;
						try
						{
							if (this.modMapList.Single<ModMap>((ModMap x) => x.FilePath == cachedModMap.FilePath).Hash != cachedModMap.Hash)
							{
								Debug.Log("New mods detected.");
								return false;
							}
						}
						catch (Exception ex)
						{
							Debug.Log("Error loading mods. Assuming change happened." + ex.Message);
							return false;
						}
					}
				}
				Debug.Log("No new mods detected.");
				return true;
			}
			Debug.Log("New mods detected.");
			return false;
		}

		// Token: 0x06005AA5 RID: 23205 RVA: 0x002B3040 File Offset: 0x002B1240
		public void UpdateModMap(List<ModMap> newModMap)
		{
			Debug.Log("Updating Mod Map");
			Debug.Log("Updating mod map.");
			this.modMapList = newModMap;
		}

		// Token: 0x06005AA6 RID: 23206 RVA: 0x002B305D File Offset: 0x002B125D
		public void UpdateModMap()
		{
			Debug.Log("Updating Mod Map");
			if (this.cachedModMapList == null)
			{
				this.ScanMods();
			}
			this.UpdateModMap(this.cachedModMapList);
		}

		// Token: 0x06005AA7 RID: 23207 RVA: 0x002B3084 File Offset: 0x002B1284
		public void SaveModMap()
		{
			Debug.Log("Saving Mod Map");
			Debug.Log("Saving mod map.");
			string text = JsonConvert.SerializeObject(this.modMapList, Formatting.Indented);
			File.WriteAllText("Mods/Mods", text);
		}

		// Token: 0x06005AA8 RID: 23208 RVA: 0x002B30C0 File Offset: 0x002B12C0
		public void MarkModAsValid(string modFilePath, bool valid = true)
		{
			Debug.Log("Marking Mods As Valid");
			foreach (ModMap modMap in this.modMapList)
			{
				if (modMap.FilePath == modFilePath)
				{
					modMap.Valid = valid;
				}
			}
		}

		// Token: 0x06005AA9 RID: 23209 RVA: 0x002B312C File Offset: 0x002B132C
		public void AddErrors(string modFilePath, List<string> errorMessages)
		{
			Debug.Log("Taking Note Of Mod Errors");
			foreach (ModMap modMap in this.modMapList)
			{
				if (modMap.FilePath == modFilePath)
				{
					modMap.errorMessages.AddRange(errorMessages);
				}
			}
		}

		// Token: 0x040040DC RID: 16604
		private List<ModMap> modMapList = new List<ModMap>();

		// Token: 0x040040DD RID: 16605
		private List<ModMap> cachedModMapList = new List<ModMap>();

		// Token: 0x040040DE RID: 16606
		private List<string> requiredDirectories = new List<string> { "Mods", "Mods/Enabled", "Mods/Disabled" };

		// Token: 0x040040DF RID: 16607
		private List<string> requiredFiles = new List<string> { "Mods/Mods" };
	}
}
