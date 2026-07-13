using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003F7 RID: 1015
public class TIMetaTemplate : TIDataTemplate
{
	// Token: 0x060014CD RID: 5325 RVA: 0x000657AF File Offset: 0x000639AF
	public TIMetaTemplate()
	{
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x000657B7 File Offset: 0x000639B7
	public TIMetaTemplate(string templateName)
		: base(templateName)
	{
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x000657C0 File Offset: 0x000639C0
	public static void LoadMetaTemplates(IEnumerable<string> names)
	{
		Log.Time("<color=#00cc00>LoadTime:</color> Load MetaTemplates", delegate
		{
			foreach (string text in names)
			{
				TIMetaTemplate.LoadMetaTemplate(text);
			}
			TIMetaTemplate.PostLoadMetaTemplates();
		}, true, true);
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x000657F4 File Offset: 0x000639F4
	public static List<TIDataTemplate> GetTemplatesOfTypeFromMeta(string metaTemplateName, Type t)
	{
		List<TIDataTemplate> list = new List<TIDataTemplate>();
		foreach (string text in TemplateManager.Find<TIMetaTemplate>(metaTemplateName, false).templateNames)
		{
			TIDataTemplate tidataTemplate = TemplateManager.Find<TIDataTemplate>(text, true);
			if (tidataTemplate == null)
			{
				Log.Error("Can't find template " + text + " in metaTemplateName", Array.Empty<object>());
			}
			else if (tidataTemplate.GetType() == typeof(TIMetaTemplate))
			{
				list.AddRange(TIMetaTemplate.GetTemplatesOfTypeFromMeta(text, t));
			}
			else
			{
				TIDataTemplate tidataTemplate2 = TemplateManager.Find(text, t, true);
				if (tidataTemplate2 != null)
				{
					list.Add(tidataTemplate2);
				}
			}
		}
		return list;
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x000658B0 File Offset: 0x00063AB0
	private static void LoadMetaTemplate(string metaTemplateName)
	{
		TIMetaTemplate timetaTemplate = TemplateManager.Find<TIMetaTemplate>(metaTemplateName, false);
		if (Error.IsNull<TIMetaTemplate>(timetaTemplate, "Could not find MetaTemplate {0}", new object[] { metaTemplateName }))
		{
			return;
		}
		Type type = timetaTemplate.templateType;
		foreach (string text in timetaTemplate.templateNames)
		{
			if (type == typeof(TIMetaTemplate))
			{
				TIMetaTemplate.LoadMetaTemplate(text);
			}
			else
			{
				TIDataTemplate tidataTemplate = TemplateManager.Find(text, type, true);
				if (!Error.IsNull<TIDataTemplate>(tidataTemplate, "Could not find template for {0} {1}", new object[] { type, text }) && (GameControl.control.skirmishMode || (((!(type == typeof(TIFactionTemplate)) && !(type == typeof(TIPlayerTemplate))) || TIMetaTemplate.ValidateFaction(tidataTemplate, type)) && (!(type == typeof(TISpaceFleetTemplate)) || TIMetaTemplate.ValidateFleet(tidataTemplate, type)) && (!(type == typeof(TIHabTemplate)) || TIMetaTemplate.ValidateHab(tidataTemplate, type)))))
				{
					TIGameState tigameState = tidataTemplate.CreateGameState();
					tigameState.exists = true;
					if (!Error.IsNull<TIGameState>(tigameState, "Failed to create GameState for {0} {1}", new object[] { type, text }))
					{
						tigameState.InitWithTemplate(tidataTemplate);
					}
				}
			}
		}
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x00065A24 File Offset: 0x00063C24
	public static void PostLoadMetaTemplates()
	{
		List<TIGameState> list = new List<TIGameState>();
		foreach (TIGameState tigameState in GameStateManager.IterateByClass<TIGameState>(true))
		{
			list.Add(tigameState);
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].PostGameStateCreateInit_OnCreationOnly_1();
		}
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x00065A94 File Offset: 0x00063C94
	private static bool ValidateFaction(TIDataTemplate template, Type templateType)
	{
		return (!(templateType == typeof(TIFactionTemplate)) || GameControl.control.scenarioCustomizationsStartup.selectedFactionsForScenario.Contains(template.dataName)) && (!(templateType == typeof(TIPlayerTemplate)) || GameControl.control.scenarioCustomizationsStartup.selectedFactionsForScenario.Contains((template as TIPlayerTemplate).council));
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x00065B08 File Offset: 0x00063D08
	private static bool ValidateFleet(TIDataTemplate template, Type templateType)
	{
		return (!(template.dataName == "alienInvasionFleet72020") || GameControl.control.scenarioCustomizationsStartup.addAlienAssaultCarrierFleet) && (GameStateManager.Time().template.distributeFactionlessHabsAndFleets || GameControl.control.scenarioCustomizationsStartup.selectedFactionsForScenario.Contains((template as TISpaceFleetTemplate).factionName));
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x00065B70 File Offset: 0x00063D70
	private static bool ValidateHab(TIDataTemplate template, Type templateType)
	{
		return GameStateManager.Time().template.distributeFactionlessHabsAndFleets || GameControl.control.scenarioCustomizationsStartup.selectedFactionsForScenario.Contains((template as TIHabTemplate).sectors[0].faction);
	}

	// Token: 0x0400122E RID: 4654
	public Type templateType;

	// Token: 0x0400122F RID: 4655
	public List<string> templateNames;

	// Token: 0x04001230 RID: 4656
	public int listPriority;

	// Token: 0x04001231 RID: 4657
	public int optionPriority;

	// Token: 0x04001232 RID: 4658
	public bool isNewCampaignOption;

	// Token: 0x04001233 RID: 4659
	public bool tutorialAllowed;

	// Token: 0x04001234 RID: 4660
	public string newCampaignOptionCategory;

	// Token: 0x04001235 RID: 4661
	public string scenarioPrefix;

	// Token: 0x04001236 RID: 4662
	public List<string> templatesToUseDefaultLocalization;
}
