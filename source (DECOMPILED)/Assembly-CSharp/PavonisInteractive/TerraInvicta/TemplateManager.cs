using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Newtonsoft.Json.Linq;
using PavonisInteractive.TerraInvicta.Modding;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006FF RID: 1791
	public class TemplateManager
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06002A54 RID: 10836 RVA: 0x000E5ADD File Offset: 0x000E3CDD
		public bool Initialized
		{
			get
			{
				return this.initialized;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06002A55 RID: 10837 RVA: 0x000E5AE8 File Offset: 0x000E3CE8
		public static TIGlobalConfig global
		{
			get
			{
				if (TemplateManager.self._global != null)
				{
					return TemplateManager.self._global;
				}
				foreach (TIGlobalConfig tiglobalConfig in TemplateManager.IterateByClass<TIGlobalConfig>(false))
				{
					TemplateManager.self._global = tiglobalConfig;
				}
				return TemplateManager.self._global;
			}
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x000E5B5C File Offset: 0x000E3D5C
		public void LoadMetaOnly(string templatePath)
		{
			TemplateManager.RegisterFileBasedTemplate(string.Join("/", new string[] { templatePath, "TIMetaTemplate.json" }), false);
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x000E5B80 File Offset: 0x000E3D80
		public void Initialize(string templatePath)
		{
			if (this.initialized)
			{
				return;
			}
			Log.Time("<color=#00cc00>LoadTime:</color> Load All Templates", delegate
			{
				if (!Application.isEditor && Directory.Exists("DLC_Content"))
				{
					ModTemplateManager.LoadJsonFromDLC();
				}
				TIPlayerProfileManager.LoadPlayerConfig(true);
				if (TIPlayerProfileManager.useMods && !TIPlayerProfileManager.loadingFailureDueToMods)
				{
					TemplateManager.StageModTemplates();
				}
				TemplateManager.RegisterFileBasedTemplates(templatePath, false);
				if (TIPlayerProfileManager.useMods)
				{
					this.LoadNonVanillaModTemplates();
				}
				if (!TemplateManager.self.foundGlobal)
				{
					TemplateManager.Add<TIGlobalConfig>(new TIGlobalConfig(TIGlobalConfig.globalName), false);
				}
				TemplateManager.ValidateAllTemplates();
			}, true, true);
			this.initialized = true;
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x000E5BC9 File Offset: 0x000E3DC9
		public static void InitializeStaticManagers()
		{
			PolicyManager.Initialize();
			OperationsManager.Initalize();
			ShipCommandsManager.Initialize();
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x000E5BDA File Offset: 0x000E3DDA
		public static void ClearAllTemplates()
		{
			TemplateManager.self.templatesByName.Clear();
			TemplateManager.self.templatesByType.Clear();
			TemplateManager.cachedHabModuleTemplates = null;
			TemplateManager.self._global = null;
			TemplateManager.self.initialized = false;
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x000E5C16 File Offset: 0x000E3E16
		private static void StageModTemplates()
		{
			TIPlayerProfileManager.VerifyModDirectories();
			ModTemplateManager.LoadJsonMods();
			Debug.Log("Done Staging Mod Templates");
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x000E5C2C File Offset: 0x000E3E2C
		private void LoadNonVanillaModTemplates()
		{
			foreach (JsonMod jsonMod in ModTemplateManager.jsonMods)
			{
				if (!jsonMod.foundVanillaMatch)
				{
					Debug.Log("Adding non vanilla template: " + jsonMod.ModFileName);
					Type type = TemplateManager.FindDataTemplateType(jsonMod.ModFileName.Replace(".json", ""), null);
					if (type != null)
					{
						TIDataTemplate[] array = FSSaveLoad.LoadDataTemplates(jsonMod.ModFilePath, type.MakeArrayType());
						if (array != null)
						{
							foreach (TIDataTemplate tidataTemplate in array)
							{
								if (tidataTemplate.dataName != null)
								{
									TemplateManager.Add(tidataTemplate, type, false);
								}
								else
								{
									Debug.Log("Attempting to add template of type " + type.ToString() + " with null dataName;");
								}
							}
						}
						else
						{
							Debug.LogError("Failed to deserialize a modded non-vanilla template: " + jsonMod.ModFilePath + ", Type : " + type.Name);
						}
					}
					else
					{
						Debug.LogError("Failed to find Type for a modded non-vanilla template: " + jsonMod.ModFilePath);
					}
				}
			}
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x000E5D60 File Offset: 0x000E3F60
		public static IEnumerable<T> IterateByClass<T>(bool allowChild = true) where T : TIDataTemplate
		{
			Dictionary<string, TIDataTemplate> dictionary;
			if (allowChild)
			{
				Type tType = typeof(T);
				foreach (KeyValuePair<Type, Dictionary<string, TIDataTemplate>> keyValuePair in TemplateManager.self.templatesByType)
				{
					if (tType.IsAssignableFrom(keyValuePair.Key))
					{
						dictionary = TemplateManager.self.templatesByType[keyValuePair.Key];
						foreach (KeyValuePair<string, TIDataTemplate> keyValuePair2 in dictionary)
						{
							yield return keyValuePair2.Value as T;
						}
						Dictionary<string, TIDataTemplate>.Enumerator enumerator2 = default(Dictionary<string, TIDataTemplate>.Enumerator);
					}
				}
				IEnumerator<KeyValuePair<Type, Dictionary<string, TIDataTemplate>>> enumerator = null;
				tType = null;
			}
			else if (TemplateManager.self.templatesByType.TryGetValue(typeof(T), out dictionary))
			{
				foreach (KeyValuePair<string, TIDataTemplate> keyValuePair3 in dictionary)
				{
					yield return keyValuePair3.Value as T;
				}
				Dictionary<string, TIDataTemplate>.Enumerator enumerator2 = default(Dictionary<string, TIDataTemplate>.Enumerator);
			}
			yield break;
			yield break;
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x000E5D70 File Offset: 0x000E3F70
		public static void Add<T>(T newTemplate, bool replaceDuplicate = false) where T : TIDataTemplate
		{
			TemplateManager.Add(newTemplate, typeof(T), replaceDuplicate);
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x000E5D88 File Offset: 0x000E3F88
		public static void Add(TIDataTemplate newTemplate, Type type, bool replaceDuplicate = false)
		{
			string text;
			if (!newTemplate.IsValid(out text))
			{
				if (TIPlayerProfileManager.useMods)
				{
					TIPlayerProfileManager.HandleModFailure();
				}
				throw new Exception("Cannot add invalid template: " + text);
			}
			if (newTemplate.disable)
			{
				Dictionary<string, TIDataTemplate> dictionary = TemplateManager.self.templatesByType[typeof(TIMetaTemplate)];
				bool flag = false;
				using (Dictionary<string, TIDataTemplate>.ValueCollection.Enumerator enumerator = dictionary.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((TIMetaTemplate)enumerator.Current).templateNames.Contains(newTemplate.dataName))
						{
							flag = true;
							Log.Error("Can't disable " + newTemplate.dataName + " because it's in a metatemplate", Array.Empty<object>());
							break;
						}
					}
				}
				if (!flag)
				{
					return;
				}
			}
			Dictionary<string, TIDataTemplate> dictionary2;
			if (TemplateManager.self.templatesByType.TryGetValue(type, out dictionary2))
			{
				if (dictionary2.ContainsKey(newTemplate.dataName))
				{
					if (!replaceDuplicate)
					{
						return;
					}
					dictionary2.Remove(newTemplate.dataName);
				}
				dictionary2.Add(newTemplate.dataName, newTemplate);
			}
			else
			{
				TemplateManager.self.templatesByType[type] = new Dictionary<string, TIDataTemplate> { { newTemplate.dataName, newTemplate } };
			}
			Dictionary<Type, TIDataTemplate> dictionary3;
			if (TemplateManager.self.templatesByName.TryGetValue(newTemplate.dataName, out dictionary3))
			{
				if (dictionary3.ContainsKey(type))
				{
					if (!replaceDuplicate)
					{
						return;
					}
					dictionary3.Remove(type);
				}
				dictionary3.Add(type, newTemplate);
				return;
			}
			TemplateManager.self.templatesByName[newTemplate.dataName] = new Dictionary<Type, TIDataTemplate> { { type, newTemplate } };
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x000E5F1C File Offset: 0x000E411C
		public static void Remove<T>(TIDataTemplate templateToRemove) where T : TIDataTemplate
		{
			TemplateManager.Remove(templateToRemove, typeof(T));
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x000E5F30 File Offset: 0x000E4130
		public static void Remove(TIDataTemplate templateToRemove, Type type)
		{
			Dictionary<string, TIDataTemplate> dictionary;
			if (TemplateManager.self.templatesByType.TryGetValue(type, out dictionary))
			{
				dictionary.Remove(templateToRemove.dataName);
			}
			Dictionary<Type, TIDataTemplate> dictionary2;
			if (TemplateManager.self.templatesByName.TryGetValue(templateToRemove.dataName, out dictionary2))
			{
				dictionary2.Remove(type);
			}
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x000E5F7F File Offset: 0x000E417F
		public static void RegisterEmptyParentTemplates(Type type)
		{
			TemplateManager.self.templatesByType[type] = new Dictionary<string, TIDataTemplate>();
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x000E5F96 File Offset: 0x000E4196
		public static T[] GetAllTemplates<T>(bool allowChild = true) where T : TIDataTemplate
		{
			return TemplateManager.IterateByClass<T>(allowChild).ToArray<T>();
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06002A63 RID: 10851 RVA: 0x000E5FA3 File Offset: 0x000E41A3
		public static IEnumerable<TIHabModuleTemplate> HabModuleTemplates
		{
			get
			{
				if (TemplateManager.cachedHabModuleTemplates == null)
				{
					TemplateManager.cachedHabModuleTemplates = TemplateManager.IterateByClass<TIHabModuleTemplate>(true).ToList<TIHabModuleTemplate>();
				}
				return TemplateManager.cachedHabModuleTemplates;
			}
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x000E5FC1 File Offset: 0x000E41C1
		public static T Find<T>(string templateName, bool allowChild = false) where T : TIDataTemplate
		{
			return TemplateManager.Find(templateName, typeof(T), allowChild) as T;
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x000E5FE0 File Offset: 0x000E41E0
		internal static TIDataTemplate Find(string templateName, Type T, bool allowChild = false)
		{
			if (string.IsNullOrEmpty(templateName))
			{
				return null;
			}
			TIDataTemplate tidataTemplate = null;
			Dictionary<Type, TIDataTemplate> dictionary;
			TemplateManager.self.templatesByName.TryGetValue(templateName, out dictionary);
			if (!allowChild)
			{
				if (T == null)
				{
					Debug.Log(templateName);
				}
				if (dictionary != null)
				{
					dictionary.TryGetValue(T, out tidataTemplate);
				}
				return tidataTemplate;
			}
			tidataTemplate = TemplateManager.Find(templateName, T, false);
			if (tidataTemplate != null)
			{
				return tidataTemplate;
			}
			if (dictionary == null)
			{
				return null;
			}
			foreach (TIDataTemplate tidataTemplate2 in dictionary.Values)
			{
				if (T.IsInstanceOfType(tidataTemplate2))
				{
					return tidataTemplate2;
				}
			}
			return null;
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x000E6094 File Offset: 0x000E4294
		private static void ValidateAllTemplates()
		{
			using (IEnumerator<TIDataTemplate> enumerator = TemplateManager.IterateByClass<TIDataTemplate>(true).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text;
					if (!enumerator.Current.IsValid(out text))
					{
						Debug.Log(text);
					}
				}
			}
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x000E60E8 File Offset: 0x000E42E8
		private static void RegisterFileBasedTemplates(string templatePath, bool replaceDuplicates = false)
		{
			if (!Directory.Exists(templatePath))
			{
				Log.Error("TemplateManager.InitTemplates -- could not find template path " + templatePath, Array.Empty<object>());
				return;
			}
			string[] array = (from x in Directory.GetFiles(templatePath, "*.json")
				orderby x.Contains("TIMetaTemplate.json") descending
				select x).ToArray<string>();
			for (int i = 0; i < array.Length; i++)
			{
				TemplateManager.RegisterFileBasedTemplate(array[i], replaceDuplicates);
			}
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x000E6160 File Offset: 0x000E4360
		private static void RegisterFileBasedTemplate(string templateFile, bool replaceDuplicates = false)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(templateFile);
			Type type = TemplateManager.FindDataTemplateType(fileNameWithoutExtension, null);
			if (type == typeof(TIGlobalConfig))
			{
				TemplateManager.self.foundGlobal = true;
			}
			if (type == null)
			{
				Debug.LogError("templateType is null for " + templateFile);
				return;
			}
			TIDataTemplate[] array;
			if (TIPlayerProfileManager.useMods)
			{
				List<JsonMod> modsForTemplate = ModTemplateManager.GetModsForTemplate(fileNameWithoutExtension);
				if (modsForTemplate.Count > 0)
				{
					List<JObject> list = TemplateManager.jController.LoadJson(templateFile).FileContents;
					foreach (JsonMod jsonMod in modsForTemplate)
					{
						MergeArrayHandling mergeArrayHandling = MergeArrayHandling.Merge;
						if (jsonMod.TemplatesToConcatArrays != null && jsonMod.TemplatesToConcatArrays.Contains(fileNameWithoutExtension + ".json"))
						{
							mergeArrayHandling = MergeArrayHandling.Concat;
						}
						if (jsonMod.TemplatesToReplaceArrays != null && jsonMod.TemplatesToReplaceArrays.Contains(fileNameWithoutExtension + ".json"))
						{
							mergeArrayHandling = MergeArrayHandling.Replace;
						}
						if (jsonMod.TemplatesToReplace != null && jsonMod.TemplatesToReplace.Contains(fileNameWithoutExtension + ".json"))
						{
							list = jsonMod.FileContents;
						}
						else
						{
							list = TemplateManager.jController.CombineJson(list, jsonMod.FileContents, mergeArrayHandling);
						}
						Debug.Log("Successfully Merged Mod Template: " + jsonMod.ModFilePath);
						jsonMod.SetFoundMatch();
					}
					array = FSSaveLoad.LoadDataTemplatesFromString(TemplateManager.jController.jObjectListToString(list), type.MakeArrayType());
				}
				else
				{
					array = FSSaveLoad.LoadDataTemplates(templateFile, type.MakeArrayType());
				}
			}
			else
			{
				array = FSSaveLoad.LoadDataTemplates(templateFile, type.MakeArrayType());
			}
			foreach (TIDataTemplate tidataTemplate in array)
			{
				if (tidataTemplate.dataName != null)
				{
					TemplateManager.Add(tidataTemplate, type, replaceDuplicates);
				}
				else
				{
					Debug.Log("Attempting to add template of type " + type.ToString() + " with null dataName;");
				}
			}
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x000E6354 File Offset: 0x000E4554
		private static void RegisterClassBasedTemplates()
		{
			Type builderType = typeof(ITemplateBuilder);
			foreach (Type type in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany<Assembly, Type>((Assembly s) => s.GetTypes())
				where builderType.IsAssignableFrom(p) && p.IsClass && !p.IsAbstract
				select p)
			{
				foreach (TIDataTemplate tidataTemplate in (Activator.CreateInstance(type) as ITemplateBuilder).BuildTemplates())
				{
					Type type2 = tidataTemplate.GetType();
					if (tidataTemplate.dataName != null && type2 != null)
					{
						TemplateManager.Add(tidataTemplate, type2, false);
					}
					else
					{
						Debug.Log("Attempting to add template of type " + type2.ToString() + " with null dataName;");
					}
				}
			}
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x000E6470 File Offset: 0x000E4670
		private static Type FindDataTemplateType(string templateName, Assembly assembly = null)
		{
			if (assembly == null)
			{
				assembly = Assembly.GetExecutingAssembly();
			}
			Type type = assembly.GetType(templateName);
			if (type == null)
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				for (int i = 0; i < assemblies.Length; i++)
				{
					type = assemblies[i].GetType(templateName);
					if (type != null)
					{
						return type;
					}
				}
				if (type == null)
				{
					Debug.LogWarning("Did not find Type for: " + templateName + " in extended assembly search");
				}
			}
			if (type == null)
			{
				Debug.LogWarning("Did not find Type for: " + templateName);
			}
			return type;
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x000E6504 File Offset: 0x000E4704
		public static string GenerateDataName(string coreString = "generatedDataTemplate")
		{
			List<string> list = new List<string>(TemplateManager.self.templatesByName.Keys);
			bool flag = true;
			string text = string.Empty;
			while (flag)
			{
				flag = false;
				text = new StringBuilder(coreString).Append(TemplateManager.self.newTemplateValue).ToString();
				if (list.Contains(text))
				{
					flag = true;
					TemplateManager.self.newTemplateValue++;
				}
			}
			return text;
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x000E656E File Offset: 0x000E476E
		public static void AddSkirmishModeTemplate(TISpaceShipTemplate template)
		{
			TemplateManager.self.skirmishModeTemplates.Add(template);
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x000E6580 File Offset: 0x000E4780
		public static void ClearSkirmishModeTemplates()
		{
			foreach (TISpaceShipTemplate tispaceShipTemplate in TemplateManager.self.skirmishModeTemplates)
			{
				TemplateManager.self.skirmishModeTemplates.ForEach(delegate(TISpaceShipTemplate x)
				{
					x.factionName = null;
				});
				if (TemplateManager.self.templatesByName.ContainsKey(tispaceShipTemplate.dataName))
				{
					TemplateManager.self.templatesByName[tispaceShipTemplate.dataName].Remove(typeof(TISpaceShipTemplate));
				}
				if (TemplateManager.self.templatesByType.ContainsKey(typeof(TISpaceShipTemplate)))
				{
					TemplateManager.self.templatesByType[typeof(TISpaceShipTemplate)].Remove(tispaceShipTemplate.dataName);
				}
			}
			TemplateManager.self.skirmishModeTemplates.Clear();
		}

		// Token: 0x04002033 RID: 8243
		public static readonly TemplateManager self = new TemplateManager();

		// Token: 0x04002034 RID: 8244
		private readonly IDictionary<Type, Dictionary<string, TIDataTemplate>> templatesByType = new Dictionary<Type, Dictionary<string, TIDataTemplate>>();

		// Token: 0x04002035 RID: 8245
		private readonly IDictionary<string, Dictionary<Type, TIDataTemplate>> templatesByName = new Dictionary<string, Dictionary<Type, TIDataTemplate>>();

		// Token: 0x04002036 RID: 8246
		private List<TISpaceShipTemplate> skirmishModeTemplates = new List<TISpaceShipTemplate>();

		// Token: 0x04002037 RID: 8247
		private bool foundGlobal;

		// Token: 0x04002038 RID: 8248
		private bool initialized;

		// Token: 0x04002039 RID: 8249
		private TIGlobalConfig _global;

		// Token: 0x0400203A RID: 8250
		private static JsonController jController = new JsonController();

		// Token: 0x0400203B RID: 8251
		private static List<TIHabModuleTemplate> cachedHabModuleTemplates = null;

		// Token: 0x0400203C RID: 8252
		private int newTemplateValue;
	}
}
