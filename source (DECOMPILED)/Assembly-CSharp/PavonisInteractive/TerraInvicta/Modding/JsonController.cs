using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Modding
{
	// Token: 0x0200094C RID: 2380
	public class JsonController
	{
		// Token: 0x06005A7E RID: 23166 RVA: 0x002B1678 File Offset: 0x002AF878
		public JsonMod LoadJson(string jsonPath)
		{
			string text = File.ReadAllText(jsonPath);
			JsonMod jsonMod = new JsonMod();
			jsonMod.ModFilePath = jsonPath;
			jsonMod.ModFileName = Path.GetFileName(jsonPath);
			this.GetModSettings(jsonPath, jsonMod);
			try
			{
				jsonMod.FileContents = JsonConvert.DeserializeObject<List<JObject>>(text, new JsonConverter[]
				{
					new ExpandoObjectConverter()
				});
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Mod Manager failed to parse Json: " + jsonPath + " " + ex.Message);
				StartMenuController startMenuController = global::UnityEngine.Object.FindObjectOfType<StartMenuController>();
				if (startMenuController != null)
				{
					startMenuController.BankModFailureWarning("UI.StartScreen.Mods.ModWarningHeaderFailLoadJson", "UI.StartScreen.Mods.ModWarningDescriptionFailLoadJson", jsonPath, ex.Message);
				}
				return null;
			}
			return jsonMod;
		}

		// Token: 0x06005A7F RID: 23167 RVA: 0x002B1724 File Offset: 0x002AF924
		public JsonMod LoadJsonString(string jString)
		{
			JsonMod jsonMod = new JsonMod();
			try
			{
				jsonMod.FileContents = JsonConvert.DeserializeObject<List<JObject>>(jString, new JsonConverter[]
				{
					new ExpandoObjectConverter()
				});
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Mod Manager failed to parse Json:  " + ex.Message);
				return null;
			}
			return jsonMod;
		}

		// Token: 0x06005A80 RID: 23168 RVA: 0x002B1784 File Offset: 0x002AF984
		public void GetModSettings(string modPath, JsonMod mod)
		{
			string text = Path.GetDirectoryName(modPath) + "\\ModInfo.json";
			string text2 = "";
			if (File.Exists(text))
			{
				text2 = File.ReadAllText(text);
			}
			JsonMod jsonMod;
			try
			{
				jsonMod = JsonConvert.DeserializeObject<JsonMod>(text2, new JsonConverter[]
				{
					new ExpandoObjectConverter()
				});
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Mod Manager failed to parse Json: " + modPath + " " + ex.Message);
				StartMenuController startMenuController = global::UnityEngine.Object.FindObjectOfType<StartMenuController>();
				if (startMenuController != null)
				{
					startMenuController.BankModFailureWarning("UI.StartScreen.Mods.ModWarningHeaderFailLoadJson", "UI.StartScreen.Mods.ModWarningDescriptionFailLoadJson", text, ex.Message);
				}
				return;
			}
			if (jsonMod != null)
			{
				mod.TemplatesToConcatArrays = jsonMod.TemplatesToConcatArrays;
				mod.TemplatesToReplaceArrays = jsonMod.TemplatesToReplaceArrays;
				mod.LoadOrder = jsonMod.LoadOrder;
				mod.TemplatesToReplace = jsonMod.TemplatesToReplace;
			}
		}

		// Token: 0x06005A81 RID: 23169 RVA: 0x002B185C File Offset: 0x002AFA5C
		public static bool IsReplaceableModFile(string modPath, string modFile)
		{
			string text = Path.GetDirectoryName(modPath) + "\\ModInfo.json";
			string text2 = "";
			if (File.Exists(text))
			{
				text2 = File.ReadAllText(text);
			}
			JsonMod jsonMod;
			try
			{
				jsonMod = JsonConvert.DeserializeObject<JsonMod>(text2, new JsonConverter[]
				{
					new ExpandoObjectConverter()
				});
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Mod Manager failed to parse Json: " + modPath + " " + ex.Message);
				StartMenuController startMenuController = global::UnityEngine.Object.FindObjectOfType<StartMenuController>();
				if (startMenuController != null)
				{
					startMenuController.BankModFailureWarning("UI.StartScreen.Mods.ModWarningHeaderFailLoadJson", "UI.StartScreen.Mods.ModWarningDescriptionFailLoadJson", text, ex.Message);
				}
				return false;
			}
			return jsonMod != null && jsonMod.TemplatesToReplace != null && jsonMod.TemplatesToReplace.Contains(modFile.Split(new string[] { modPath }, StringSplitOptions.None)[1]);
		}

		// Token: 0x06005A82 RID: 23170 RVA: 0x002B1934 File Offset: 0x002AFB34
		public static int GetModLoadOrder(string modPath)
		{
			string text = Path.GetDirectoryName(modPath) + "\\ModInfo.json";
			string text2 = "";
			if (File.Exists(text))
			{
				text2 = File.ReadAllText(text);
			}
			JsonMod jsonMod;
			try
			{
				jsonMod = JsonConvert.DeserializeObject<JsonMod>(text2, new JsonConverter[]
				{
					new ExpandoObjectConverter()
				});
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Mod Manager failed to parse Json: " + modPath + " " + ex.Message);
				StartMenuController startMenuController = global::UnityEngine.Object.FindObjectOfType<StartMenuController>();
				if (startMenuController != null)
				{
					startMenuController.BankModFailureWarning("UI.StartScreen.Mods.ModWarningHeaderFailLoadJson", "UI.StartScreen.Mods.ModWarningDescriptionFailLoadJson", text, ex.Message);
				}
				return 0;
			}
			if (jsonMod != null)
			{
				return jsonMod.LoadOrder;
			}
			return 0;
		}

		// Token: 0x06005A83 RID: 23171 RVA: 0x002B19E8 File Offset: 0x002AFBE8
		public bool WriteJson(dynamic jsonContents, string jsonPath)
		{
			if (JsonController.<>o__5.<>p__1 == null)
			{
				JsonController.<>o__5.<>p__1 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(JsonController)));
			}
			Func<CallSite, object, string> target = JsonController.<>o__5.<>p__1.Target;
			CallSite <>p__ = JsonController.<>o__5.<>p__1;
			if (JsonController.<>o__5.<>p__0 == null)
			{
				JsonController.<>o__5.<>p__0 = CallSite<Func<CallSite, Type, object, Formatting, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(JsonController), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			string text = target(<>p__, JsonController.<>o__5.<>p__0.Target(JsonController.<>o__5.<>p__0, typeof(JsonConvert), jsonContents, Formatting.Indented));
			File.WriteAllText(jsonPath, text);
			return true;
		}

		// Token: 0x06005A84 RID: 23172 RVA: 0x002B1AAC File Offset: 0x002AFCAC
		public string jObjectListToString(List<JObject> jObjectList)
		{
			StringBuilder stringBuilder = new StringBuilder("[");
			foreach (JObject jobject in jObjectList)
			{
				stringBuilder.Append(jobject.ToString());
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06005A85 RID: 23173 RVA: 0x002B1B20 File Offset: 0x002AFD20
		public List<JObject> CombineJson(List<JObject> originalJson, List<JObject> replaceJson, MergeArrayHandling mergeArrayMode = MergeArrayHandling.Merge)
		{
			try
			{
				using (List<JObject>.Enumerator enumerator = replaceJson.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						JObject replaceJsonContent = enumerator.Current;
						List<JObject> list = (from x in originalJson
							select (x) into x
							where x["dataName"].ToString() == replaceJsonContent["dataName"].ToString()
							select x).ToList<JObject>();
						foreach (JObject jobject in list)
						{
							int num = originalJson.IndexOf(jobject);
							originalJson[num].Merge(replaceJsonContent, new JsonMergeSettings
							{
								MergeArrayHandling = mergeArrayMode,
								PropertyNameComparison = StringComparison.Ordinal,
								MergeNullValueHandling = MergeNullValueHandling.Ignore
							});
						}
						if (list.Count<JObject>() == 0)
						{
							originalJson.Add(replaceJsonContent);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				throw;
			}
			return originalJson;
		}
	}
}
