using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006EF RID: 1775
	public class LocalizationManager
	{
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06002A1E RID: 10782 RVA: 0x000E484C File Offset: 0x000E2A4C
		// (set) Token: 0x06002A1F RID: 10783 RVA: 0x000E4854 File Offset: 0x000E2A54
		public TILocalizationTemplate currentLocalizationTemplate { get; private set; }

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06002A20 RID: 10784 RVA: 0x000E485D File Offset: 0x000E2A5D
		// (set) Token: 0x06002A21 RID: 10785 RVA: 0x000E4865 File Offset: 0x000E2A65
		public TILocalizationTemplate priorLocalizationTemplate { get; private set; }

		// Token: 0x06002A22 RID: 10786 RVA: 0x000E4870 File Offset: 0x000E2A70
		public LocalizationManager()
		{
			this.languages = new Dictionary<string, IDictionary<string, string>>();
			Log.Time("<color=#00cc00>LoadTime:</color> Initialize Localization", delegate
			{
				string text = Application.streamingAssetsPath + "/Localization";
				if (!Directory.Exists("Mods/Enabled"))
				{
					Directory.CreateDirectory("Mods/Enabled");
				}
				if (!Directory.Exists("Mods/Disabled"))
				{
					Directory.CreateDirectory("Mods/Disabled");
				}
				string text2 = "Mods/Enabled";
				if (!Directory.Exists(text))
				{
					Log.Warn("No localization path found at: " + text, Array.Empty<object>());
					return;
				}
				for (int i = 0; i < 22; i++)
				{
					this.testArgs.Add(i.ToString());
				}
				TILocalizationTemplate[] allTemplates = TemplateManager.GetAllTemplates<TILocalizationTemplate>(true);
				List<string> list = new List<string>();
				foreach (string text3 in Directory.EnumerateFiles(text2, "*", SearchOption.AllDirectories))
				{
					string[] array = Path.GetFileName(text3).Split(new char[] { '.' });
					if (array.Length >= 2)
					{
						string newExtension = array[1];
						if (!list.Contains(newExtension) && allTemplates.Any<TILocalizationTemplate>((TILocalizationTemplate x) => x.dataName == newExtension))
						{
							list.Add(newExtension);
						}
					}
				}
				foreach (TILocalizationTemplate tilocalizationTemplate in allTemplates)
				{
					if (!Directory.Exists(TIUtilities.CombineStrings(new string[] { text, "/", tilocalizationTemplate.dataName })) && list.Contains(tilocalizationTemplate.dataName))
					{
						Directory.CreateDirectory(TIUtilities.CombineStrings(new string[] { text, "/", tilocalizationTemplate.dataName }));
					}
				}
				foreach (string text4 in Directory.EnumerateDirectories(text))
				{
					this.locs = new Dictionary<string, string>();
					foreach (string text5 in Directory.EnumerateFiles(text4))
					{
						if (!text5.EndsWith("meta"))
						{
							this.ProcessLocEntry(text5, false);
						}
					}
					foreach (string text6 in Directory.EnumerateFiles(text2, "*." + Path.GetFileName(text4), SearchOption.AllDirectories))
					{
						if (!text6.EndsWith("meta"))
						{
							this.ProcessLocEntry(text6, true);
						}
					}
					if (this.locs.Any<KeyValuePair<string, string>>())
					{
						this.languages.Add(Path.GetFileName(text4), this.locs);
					}
				}
				Log.Info(string.Format("Loaded {0} languages", this.languages.Count), Array.Empty<object>());
			}, true, true);
			if (this.logInvalidEntryError)
			{
				Log.Error(this.badStringErrors.ToString(), Array.Empty<object>());
			}
			if (this.logInvalidEntryWarning)
			{
				Log.Warn(this.badStringWarnings.ToString(), Array.Empty<object>());
			}
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x000E4920 File Offset: 0x000E2B20
		private void ProcessLocEntry(string filename, bool moddedLoc = false)
		{
			int num = 0;
			foreach (string text in File.ReadLines(filename))
			{
				num++;
				if (!string.IsNullOrWhiteSpace(text))
				{
					int num2 = text.IndexOf("=", StringComparison.Ordinal);
					if (num2 < 1)
					{
						this.LogInvalidEntry(filename, num, text, 1, false);
					}
					else
					{
						string text2 = text.Substring(0, num2);
						string text3 = text.Substring(num2 + 1, text.Length - num2 - 1);
						text3 = Regex.Replace(text3, "\\t", "");
						text3 = new StringBuilder(text3).Replace("<br/>", Environment.NewLine).Replace("\n", Environment.NewLine).Replace("<h>", "<color=#EC9933>")
							.Replace("</h>", "</color>")
							.Replace("<rcol>", new StringBuilder("<line-height=0.01%>").Append(Environment.NewLine).Append("<align=\"right\">").ToString())
							.Replace("</rcol>", "</align></line-height>")
							.ToString();
						if (text3.Contains("//"))
						{
							int num3 = text3.IndexOf("//", StringComparison.Ordinal);
							text3 = text3.Substring(0, num3);
						}
						text3 = text3.TrimEnd(new char[] { ' ' });
						text3 = text3.Replace("<sp>", " ").ToString();
						if (string.IsNullOrWhiteSpace(text2))
						{
							this.LogInvalidEntry(filename, num, text, 2, false);
						}
						else if (string.IsNullOrWhiteSpace(text3))
						{
							this.LogInvalidEntry(filename, num, text, 3, false);
						}
						else
						{
							text3 = text3.Replace("<skip/>", string.Empty);
							if (this.locs.ContainsKey(text2))
							{
								if (moddedLoc)
								{
									this.locs.Remove(text2);
									this.locs.Add(text2, text3);
								}
								else
								{
									this.LogInvalidEntry(filename, num, text, 4, true);
								}
							}
							else
							{
								this.locs.Add(text2, text3);
							}
						}
					}
				}
			}
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x000E4B44 File Offset: 0x000E2D44
		public void SetLanguage(string name)
		{
			if (this.currentLanguageKey == name)
			{
				return;
			}
			IDictionary<string, string> dictionary;
			if (this.languages.TryGetValue(name, out dictionary))
			{
				this.currentLanguage = dictionary;
				this.currentLanguageKey = name;
				this.priorLocalizationTemplate = this.currentLocalizationTemplate;
				this.currentLocalizationTemplate = TemplateManager.Find<TILocalizationTemplate>(name, false);
				if (this.currentLocalizationTemplate == null)
				{
					Log.Error("Can't find loc template: " + name, Array.Empty<object>());
					return;
				}
			}
			else
			{
				Log.Error("Unknown language: " + name, Array.Empty<object>());
			}
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x000E4BCC File Offset: 0x000E2DCC
		public bool IsLanguageActive(string name)
		{
			TILocalizationTemplate tilocalizationTemplate = TemplateManager.Find<TILocalizationTemplate>(name, false);
			return tilocalizationTemplate != null && tilocalizationTemplate.active;
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x000E4BEC File Offset: 0x000E2DEC
		public ICollection<string> Languages()
		{
			return this.languages.Keys;
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x000E4BF9 File Offset: 0x000E2DF9
		public string Find(string key)
		{
			return this.GetKeyValue(key);
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x000E4C04 File Offset: 0x000E2E04
		public string Find(string key, params object[] args)
		{
			string keyValue = this.GetKeyValue(key);
			string[] array = keyValue.Split(new char[] { '{' });
			int num = 0;
			for (int i = 1; i < array.Length; i++)
			{
				int num2;
				if (array[i].Length > 1 && int.TryParse(array[i].Substring(0, 1), out num2) && num2 > num)
				{
					num = num2;
				}
			}
			if (num + 1 <= args.Length || args.Length == 0)
			{
				if (keyValue == key)
				{
					return key;
				}
				try
				{
					return string.Format(keyValue, args);
				}
				catch
				{
					Debug.LogError("Bad string formatting in " + key);
					return key;
				}
			}
			Debug.LogWarning("Too many arg tags in loc string: : " + key);
			return key;
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x000E4CC0 File Offset: 0x000E2EC0
		public string Test(string value, params object[] args)
		{
			string[] array = value.Split(new char[] { '{' });
			int num = 0;
			for (int i = 1; i < array.Length; i++)
			{
				int num2;
				if (array[i].Length > 1 && int.TryParse(array[i].Substring(0, 1), out num2) && num2 > num)
				{
					num = num2;
				}
			}
			if (num + 1 <= args.Length || args.Length == 0)
			{
				return string.Format(value, args);
			}
			Debug.LogWarning("Too many arg tags in loc string: : " + value);
			return value;
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x000E4D38 File Offset: 0x000E2F38
		public List<string> FindAllKeys(string substring)
		{
			return this.currentLanguage.Keys.Where<string>((string x) => x.Contains(substring)).ToList<string>();
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x000E4D73 File Offset: 0x000E2F73
		public TMP_FontAsset GetHeaderFontAsset()
		{
			if (this.currentFontKey != this.currentLanguageKey)
			{
				this.LoadRequiredLanguageFonts(this.currentLanguageKey);
				this.currentFontKey = this.currentLanguageKey;
			}
			return this.languageHeaderFont;
		}

		// Token: 0x06002A2C RID: 10796 RVA: 0x000E4DA6 File Offset: 0x000E2FA6
		public TMP_FontAsset GetBodyFontAsset()
		{
			if (this.currentFontKey != this.currentLanguageKey)
			{
				this.LoadRequiredLanguageFonts(this.currentLanguageKey);
				this.currentFontKey = this.currentLanguageKey;
			}
			return this.languageBodyFont;
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x000E4DDC File Offset: 0x000E2FDC
		public void LoadRequiredLanguageFonts(string name)
		{
			if (this.currentLocalizationTemplate == null)
			{
				Log.Error("Unknown language: " + name, Array.Empty<object>());
				return;
			}
			this.languageHeaderFont = Resources.Load<TMP_FontAsset>("All Fonts/" + this.currentLocalizationTemplate.headlineFontPath);
			if (this.languageHeaderFont == null)
			{
				this.languageHeaderFont = Resources.Load<TMP_FontAsset>("All Fonts/" + TemplateManager.Find<TILocalizationTemplate>("en", false).headlineFontPath);
			}
			if (this.languageHeaderFont == null)
			{
				Log.Error("No header font asset found: " + name, Array.Empty<object>());
				return;
			}
			this.languageBodyFont = Resources.Load<TMP_FontAsset>("All Fonts/" + this.currentLocalizationTemplate.bodyTextFontPath);
			if (this.languageBodyFont == null)
			{
				this.languageBodyFont = Resources.Load<TMP_FontAsset>("All Fonts/" + TemplateManager.Find<TILocalizationTemplate>("en", false).bodyTextFontPath);
			}
			if (this.languageBodyFont == null)
			{
				Log.Error("No body font asset found: " + name, Array.Empty<object>());
			}
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x000E4EF8 File Offset: 0x000E30F8
		private void LogInvalidEntry(string filename, int lineNumber, string line, int errorCode, bool error = false)
		{
			if (error && this.logInvalidEntryError)
			{
				this.badStringErrors.Append("Invalid localization entry ({0}:{1}) : {2}").Append(" ").Append(Path.GetFileName(filename))
					.Append(" ")
					.Append(lineNumber)
					.Append(" ")
					.Append(line)
					.Append(" EC: ")
					.Append(errorCode)
					.AppendLine();
				return;
			}
			if (this.logInvalidEntryWarning)
			{
				this.badStringWarnings.Append("Invalid localization entry ({0}:{1}) : {2}").Append(" ").Append(Path.GetFileName(filename))
					.Append(" ")
					.Append(lineNumber)
					.Append(" ")
					.Append(line)
					.Append(" EC: ")
					.Append(errorCode)
					.AppendLine();
			}
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x000E4FD4 File Offset: 0x000E31D4
		private string GetKeyValue(string key)
		{
			if (this.currentLanguage == null)
			{
				Log.Error("No Language Set", Array.Empty<object>());
				return key;
			}
			string text;
			if (this.currentLanguage.TryGetValue(key, out text))
			{
				return text;
			}
			string text2;
			if (!this.currentLocalizationTemplate.core && this.languages["en"].TryGetValue(key, out text2))
			{
				return text2;
			}
			return key;
		}

		// Token: 0x04002015 RID: 8213
		public string currentLanguageKey;

		// Token: 0x04002016 RID: 8214
		public string currentFontKey;

		// Token: 0x04002017 RID: 8215
		private TMP_FontAsset languageHeaderFont;

		// Token: 0x04002018 RID: 8216
		private TMP_FontAsset languageBodyFont;

		// Token: 0x0400201B RID: 8219
		private const string InvalidEntry = "Invalid localization entry ({0}:{1}) : {2}";

		// Token: 0x0400201C RID: 8220
		private readonly IDictionary<string, IDictionary<string, string>> languages;

		// Token: 0x0400201D RID: 8221
		private IDictionary<string, string> currentLanguage;

		// Token: 0x0400201E RID: 8222
		private bool logInvalidEntryError;

		// Token: 0x0400201F RID: 8223
		private bool logInvalidEntryWarning;

		// Token: 0x04002020 RID: 8224
		private List<string> testArgs = new List<string>();

		// Token: 0x04002021 RID: 8225
		private Dictionary<string, string> locs = new Dictionary<string, string>();

		// Token: 0x04002022 RID: 8226
		private StringBuilder badStringErrors = new StringBuilder("Loc Errors").AppendLine();

		// Token: 0x04002023 RID: 8227
		private StringBuilder badStringWarnings = new StringBuilder("Loc Warnings").AppendLine();
	}
}
