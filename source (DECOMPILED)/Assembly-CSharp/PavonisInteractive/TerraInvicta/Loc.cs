using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Systems.Bootstrap;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006EE RID: 1774
	public static class Loc
	{
		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06002A0E RID: 10766 RVA: 0x000E45A0 File Offset: 0x000E27A0
		// (remove) Token: 0x06002A0F RID: 10767 RVA: 0x000E45D4 File Offset: 0x000E27D4
		public static event Action OnLanguageChangedEvent;

		// Token: 0x06002A10 RID: 10768 RVA: 0x000E4607 File Offset: 0x000E2807
		static Loc()
		{
			if (Application.isPlaying)
			{
				Loc.localizationManager = GlobalInstaller.container.Resolve<LocalizationManager>();
			}
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x000E461F File Offset: 0x000E281F
		public static string T(string key)
		{
			return Loc.localizationManager.Find(key);
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x000E462C File Offset: 0x000E282C
		public static string T(string key, params object[] args)
		{
			return Loc.localizationManager.Find(key, args);
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x000E463A File Offset: 0x000E283A
		public static ICollection<string> Languages()
		{
			return Loc.localizationManager.Languages();
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x000E4646 File Offset: 0x000E2846
		public static List<string> FindAllKeys(string substring)
		{
			return Loc.localizationManager.FindAllKeys(substring);
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x000E4653 File Offset: 0x000E2853
		public static void SetLanguage(string name)
		{
			if (Application.isPlaying)
			{
				Loc.localizationManager.SetLanguage(name);
				Action onLanguageChangedEvent = Loc.OnLanguageChangedEvent;
				if (onLanguageChangedEvent == null)
				{
					return;
				}
				onLanguageChangedEvent();
			}
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x000E4678 File Offset: 0x000E2878
		public static string defaultLanguage()
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			if (systemLanguage <= SystemLanguage.French)
			{
				if (systemLanguage == SystemLanguage.Czech)
				{
					return "cze";
				}
				if (systemLanguage == SystemLanguage.English)
				{
					return "en";
				}
				if (systemLanguage == SystemLanguage.French)
				{
					return "fr";
				}
			}
			else
			{
				if (systemLanguage == SystemLanguage.German)
				{
					return "deu";
				}
				switch (systemLanguage)
				{
				case SystemLanguage.Italian:
					return "ita";
				case SystemLanguage.Japanese:
					return "jpn";
				case SystemLanguage.Korean:
					return "kor";
				case SystemLanguage.Latvian:
				case SystemLanguage.Lithuanian:
				case SystemLanguage.Norwegian:
				case SystemLanguage.Romanian:
					break;
				case SystemLanguage.Polish:
					return "pol";
				case SystemLanguage.Portuguese:
					return "por";
				case SystemLanguage.Russian:
					return "rus";
				default:
					switch (systemLanguage)
					{
					case SystemLanguage.Spanish:
						return "esp";
					case SystemLanguage.Ukrainian:
						return "ukr";
					case SystemLanguage.ChineseSimplified:
						return "chs";
					case SystemLanguage.ChineseTraditional:
						return "cht";
					case SystemLanguage.Unknown:
						return "en";
					}
					break;
				}
			}
			return "en";
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x000E476C File Offset: 0x000E296C
		public static string GetDefaultLanguageKey()
		{
			string text = Loc.defaultLanguage();
			if (Loc.localizationManager.IsLanguageActive(text))
			{
				return text;
			}
			return "en";
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x000E4793 File Offset: 0x000E2993
		public static string CurrentLanguage
		{
			get
			{
				return Loc.localizationManager.currentLanguageKey;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06002A19 RID: 10777 RVA: 0x000E479F File Offset: 0x000E299F
		public static TILocalizationTemplate currentLocalizationTemplate
		{
			get
			{
				return Loc.localizationManager.currentLocalizationTemplate;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06002A1A RID: 10778 RVA: 0x000E47AB File Offset: 0x000E29AB
		public static TILocalizationTemplate priorLocalizationTemplate
		{
			get
			{
				return Loc.localizationManager.priorLocalizationTemplate;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06002A1B RID: 10779 RVA: 0x000E47B7 File Offset: 0x000E29B7
		public static TMP_FontAsset CurrentHeaderFont
		{
			get
			{
				return Loc.localizationManager.GetHeaderFontAsset();
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06002A1C RID: 10780 RVA: 0x000E47C3 File Offset: 0x000E29C3
		public static TMP_FontAsset CurrentBodyFont
		{
			get
			{
				return Loc.localizationManager.GetBodyFontAsset();
			}
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x000E47D0 File Offset: 0x000E29D0
		public static void SwapFonts(GameObject gameObject)
		{
			if (!Loc.currentLocalizationTemplate.requiresFontChange)
			{
				TILocalizationTemplate priorLocalizationTemplate = Loc.priorLocalizationTemplate;
				if (priorLocalizationTemplate == null || !priorLocalizationTemplate.requiresFontChange)
				{
					return;
				}
			}
			TextMeshProUGUI[] componentsInChildren = gameObject.GetComponentsInChildren<TextMeshProUGUI>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].font.name.ToUpperInvariant().Contains("-HEADER"))
				{
					componentsInChildren[i].font = Loc.CurrentHeaderFont;
				}
				else
				{
					componentsInChildren[i].font = Loc.CurrentBodyFont;
				}
			}
		}

		// Token: 0x04002014 RID: 8212
		private static readonly LocalizationManager localizationManager;
	}
}
