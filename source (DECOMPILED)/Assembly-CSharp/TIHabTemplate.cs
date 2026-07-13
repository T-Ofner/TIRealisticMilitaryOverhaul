using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000364 RID: 868
public class TIHabTemplate : TISpaceAssetTemplate
{
	// Token: 0x06000FB0 RID: 4016 RVA: 0x000517D8 File Offset: 0x0004F9D8
	public void SetDisplayName(string set)
	{
		this._displayName = set;
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x000517E4 File Offset: 0x0004F9E4
	public override TIGameState CreateGameState()
	{
		this.objectType = SpaceObjectType.Hab;
		this.modelScale = 1000f;
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TIHabState>();
		}
		return tigameState;
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x0005181C File Offset: 0x0004FA1C
	public List<TIHabModuleTemplate> AllModuleTemplates(bool uniquesOnly)
	{
		List<TIHabModuleTemplate> list = new List<TIHabModuleTemplate>();
		SectorTemplate[] array = this.sectors;
		for (int i = 0; i < array.Length; i++)
		{
			foreach (string text in array[i].habModuleNames)
			{
				if (!string.IsNullOrEmpty(text))
				{
					TIHabModuleTemplate tihabModuleTemplate = TemplateManager.Find<TIHabModuleTemplate>(text, false);
					if (tihabModuleTemplate != null)
					{
						if (uniquesOnly)
						{
							list.AddUnique(tihabModuleTemplate);
						}
						else
						{
							list.Add(tihabModuleTemplate);
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x00051897 File Offset: 0x0004FA97
	public TIHabSiteState habSiteState
	{
		get
		{
			return GameStateManager.FindByTemplate<TIHabSiteState>(this.habSite, false);
		}
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x000518A5 File Offset: 0x0004FAA5
	public TINaturalSpaceObjectState naturalSpaceObject
	{
		get
		{
			if (this.habType != HabType.Station)
			{
				return this.habSiteState.parentBody;
			}
			return base.orbit.barycenter;
		}
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x000518C8 File Offset: 0x0004FAC8
	public string simpleBenefitsString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<TIHabModuleTemplate> list = this.AllModuleTemplates(true);
			FactionResource[] factionResources = Enums.FactionResources;
			for (int i = 0; i < factionResources.Length; i++)
			{
				FactionResource resource = factionResources[i];
				if (list.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.MonthlyResourceIncome(resource, null, null) > 0f))
				{
					stringBuilder.Append(TIUtilities.InlineResourceStr(resource));
				}
			}
			TechCategory[] techCategories = Enums.TechCategories;
			for (int i = 0; i < techCategories.Length; i++)
			{
				TechCategory category = techCategories[i];
				if (list.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.GetTechBonusByCategory(category) > 0f))
				{
					stringBuilder.Append(TIGenericTechTemplate.categoryInlineSprite(category));
				}
			}
			if (list.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.allowsResupply))
			{
				stringBuilder.Append(TemplateManager.global.habResupplyPresentInlineSpritePath);
			}
			if (list.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.allowsShipConstruction))
			{
				stringBuilder.Append(TemplateManager.global.habShipyardPresentInlineSpritePath);
			}
			if (list.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.moduleConstructionSpeedModifier > 1f))
			{
				stringBuilder.Append(TemplateManager.global.habModuleConstructionInlineSpritePath);
			}
			if (list.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.spaceCombatModule))
			{
				stringBuilder.Append(TemplateManager.global.habDefenseScoreInlineSpritePath);
			}
			if (list.Any<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.CombatTroops()))
			{
				stringBuilder.Append(TemplateManager.global.spaceAssaultValueInlineSpritePath);
			}
			return stringBuilder.ToString();
		}
	}

	// Token: 0x04000FBB RID: 4027
	public HabType habType;

	// Token: 0x04000FBC RID: 4028
	public int tier;

	// Token: 0x04000FBD RID: 4029
	public bool alien;

	// Token: 0x04000FBE RID: 4030
	public string habSite;

	// Token: 0x04000FBF RID: 4031
	public SectorTemplate[] sectors;
}
