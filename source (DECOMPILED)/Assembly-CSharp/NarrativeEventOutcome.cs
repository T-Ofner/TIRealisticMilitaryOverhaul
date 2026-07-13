using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020002A1 RID: 673
public struct NarrativeEventOutcome
{
	// Token: 0x06000940 RID: 2368 RVA: 0x0002E60B File Offset: 0x0002C80B
	public bool ReportOutcome(TIGameState targetState)
	{
		return true;
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x0002E610 File Offset: 0x0002C810
	public float GetModifiedWeight(TIFactionState actingFaction, TIGameState target, TIGameState secondary)
	{
		if (this.weight <= 0f)
		{
			return 0f;
		}
		float num = this.weight;
		if (actingFaction != null && this.facWtMod != null)
		{
			foreach (NarrativeEventWeightModifier narrativeEventWeightModifier in this.facWtMod)
			{
				if (narrativeEventWeightModifier.condition != null && NarrativeEventOption.PassesActorCondition(actingFaction, narrativeEventWeightModifier.condition))
				{
					num += narrativeEventWeightModifier.value;
				}
			}
		}
		if (this.tarWtMod != null)
		{
			foreach (NarrativeEventWeightModifier narrativeEventWeightModifier2 in this.tarWtMod)
			{
				if (narrativeEventWeightModifier2.condition != null && NarrativeEventOption.PassesTargetCondition(target, narrativeEventWeightModifier2.condition))
				{
					num += narrativeEventWeightModifier2.value;
				}
			}
		}
		if (this.secWtMod != null && secondary != null)
		{
			foreach (NarrativeEventWeightModifier narrativeEventWeightModifier3 in this.secWtMod)
			{
				if (narrativeEventWeightModifier3.condition != null && NarrativeEventOption.PassesTargetCondition(secondary, narrativeEventWeightModifier3.condition))
				{
					num += narrativeEventWeightModifier3.value;
				}
			}
		}
		return num;
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x0002E778 File Offset: 0x0002C978
	public TIResourcesCost GetCosts(TIGameState targetState)
	{
		return this.costBuilder.ToResourcesCost(this.GetCostMultiplier(targetState));
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x0002E78C File Offset: 0x0002C98C
	public TIResourcesCost GetRawCosts()
	{
		return this.costBuilder.ToResourcesCost(1f);
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000944 RID: 2372 RVA: 0x0002E79E File Offset: 0x0002C99E
	public TIProjectTemplate projectGranted
	{
		get
		{
			if (!string.IsNullOrEmpty(this.projectGrantedTemplateName))
			{
				TIProjectTemplate tiprojectTemplate = TemplateManager.Find<TIProjectTemplate>(this.projectGrantedTemplateName, false);
				if (tiprojectTemplate == null)
				{
					Log.Error("Bad projectTemplateName" + this.projectGrantedTemplateName + "in NarrativeEventOutcome", Array.Empty<object>());
				}
				return tiprojectTemplate;
			}
			return null;
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000945 RID: 2373 RVA: 0x0002E7DD File Offset: 0x0002C9DD
	public TIOrgTemplate orgGranted
	{
		get
		{
			if (!string.IsNullOrEmpty(this.orgGrantedTemplateName))
			{
				TIOrgTemplate tiorgTemplate = TemplateManager.Find<TIOrgTemplate>(this.orgGrantedTemplateName, false);
				if (tiorgTemplate == null)
				{
					Log.Error("Bad orgTemplateName " + this.orgGrantedTemplateName + " in NarrativeEventOutcome", Array.Empty<object>());
				}
				return tiorgTemplate;
			}
			return null;
		}
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06000946 RID: 2374 RVA: 0x0002E81C File Offset: 0x0002CA1C
	public List<TINarrativeEventTemplate> eventsToAdd
	{
		get
		{
			List<TINarrativeEventTemplate> list = new List<TINarrativeEventTemplate>();
			if (this.addNarrativeEvents != null)
			{
				foreach (string text in this.addNarrativeEvents)
				{
					if (!string.IsNullOrEmpty(text))
					{
						TINarrativeEventTemplate tinarrativeEventTemplate = TemplateManager.Find<TINarrativeEventTemplate>(text, false);
						if (!list.Contains(tinarrativeEventTemplate))
						{
							list.Add(tinarrativeEventTemplate);
						}
					}
				}
			}
			return list;
		}
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x06000947 RID: 2375 RVA: 0x0002E898 File Offset: 0x0002CA98
	public List<TINarrativeEventTemplate> eventsToRemove
	{
		get
		{
			List<TINarrativeEventTemplate> list = new List<TINarrativeEventTemplate>();
			if (this.removeNarrativeEvents != null)
			{
				foreach (string text in this.removeNarrativeEvents)
				{
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(TemplateManager.Find<TINarrativeEventTemplate>(text, false));
					}
				}
			}
			return list;
		}
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x06000948 RID: 2376 RVA: 0x0002E908 File Offset: 0x0002CB08
	public List<TIEffectTemplate> effectTemplates
	{
		get
		{
			List<TIEffectTemplate> list = new List<TIEffectTemplate>();
			if (this.effectTemplateNames != null)
			{
				foreach (string text in this.effectTemplateNames)
				{
					if (!string.IsNullOrEmpty(text))
					{
						TIEffectTemplate tieffectTemplate = TemplateManager.Find<TIEffectTemplate>(text, false);
						if (tieffectTemplate == null)
						{
							Log.Error("Bad effectTemplateName " + text + " in NarrativeEventOption", Array.Empty<object>());
						}
						list.Add(tieffectTemplate);
					}
				}
			}
			return list;
		}
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x06000949 RID: 2377 RVA: 0x0002E998 File Offset: 0x0002CB98
	public List<TIEffectTemplate> delayedEffectTemplates
	{
		get
		{
			List<TIEffectTemplate> list = new List<TIEffectTemplate>();
			if (this.delayedEffectTemplateNames != null)
			{
				foreach (string text in this.delayedEffectTemplateNames)
				{
					if (!string.IsNullOrEmpty(text))
					{
						TIEffectTemplate tieffectTemplate = TemplateManager.Find<TIEffectTemplate>(text, false);
						if (tieffectTemplate == null)
						{
							Log.Error("Bad effectTemplateName " + text + " in NarrativeEventOption", Array.Empty<object>());
						}
						list.Add(tieffectTemplate);
					}
				}
			}
			return list;
		}
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x0002EA28 File Offset: 0x0002CC28
	public float GetCostMultiplier(TIGameState targetState)
	{
		switch (this.costMultiplier)
		{
		case CostMultiplier.region_popMillions:
		{
			TIRegionState ref_region = targetState.ref_region;
			if (ref_region == null)
			{
				return 10f;
			}
			return ref_region.populationInMillions;
		}
		case CostMultiplier.nation_numControlPoints:
		{
			TINationState ref_nation = targetState.ref_nation;
			return (float)((ref_nation != null) ? ref_nation.numControlPoints : 1);
		}
		case CostMultiplier.nation_numRegions:
		{
			TINationState ref_nation2 = targetState.ref_nation;
			return (float)((ref_nation2 != null) ? ref_nation2.regions.Count : 1);
		}
		case CostMultiplier.nation_spaceProgramSize:
			if (targetState.ref_nation != null)
			{
				return Mathf.Max(1f, targetState.ref_nation.boostIncome_year_dekatons / 5f) + (float)targetState.ref_nation.missionControl / 2f + (float)targetState.ref_nation.regions.Count<TIRegionState>((TIRegionState x) => x.antiSpaceDefenses);
			}
			return 1f;
		case CostMultiplier.nation_democracy:
		{
			TINationState ref_nation3 = targetState.ref_nation;
			if (ref_nation3 == null)
			{
				return 10f;
			}
			return ref_nation3.democracy;
		}
		case CostMultiplier.nation_autocracy:
		{
			float num = (float)10;
			TINationState ref_nation4 = targetState.ref_nation;
			return (num - ((ref_nation4 != null) ? new float?(ref_nation4.democracy) : null)).GetValueOrDefault();
		}
		case CostMultiplier.nation_miltech:
		{
			TINationState ref_nation5 = targetState.ref_nation;
			if (ref_nation5 == null)
			{
				return 3.5f;
			}
			return ref_nation5.militaryTechLevel;
		}
		case CostMultiplier.nation_education:
		{
			TINationState ref_nation6 = targetState.ref_nation;
			if (ref_nation6 == null)
			{
				return 6f;
			}
			return ref_nation6.education;
		}
		case CostMultiplier.global_campaignDuration:
			return Mathf.Max(1f, TITimeState.CampaignDuration_years_Exact() / TemplateManager.global.duration_scaling_divisor);
		case CostMultiplier.global_GDP:
			return Mathf.Pow((float)TIGlobalValuesState.globalGDP, 0.33f) / 30000f;
		case CostMultiplier.global_fissionTechLevel_discount:
			return Mathf.Max((10f - TIEffectsState.SumEffectsModifiers(Context.GlobalFissionTechLevel, targetState.ref_faction, 0f, null)) / 10f, 0.5f);
		case CostMultiplier.global_fusionTechLevel_discount:
			return Mathf.Max((10f - TIEffectsState.SumEffectsModifiers(Context.GlobalFusionTechLevel, targetState.ref_faction, 0f, null)) / 10f, 0.5f);
		case CostMultiplier.hab_tier:
		{
			TIHabState ref_hab = targetState.ref_hab;
			return (float)((ref_hab != null) ? ref_hab.tier : 1);
		}
		case CostMultiplier.hab_sectors:
		{
			TIHabState ref_hab2 = targetState.ref_hab;
			return (float)((ref_hab2 != null) ? ref_hab2.sectors.Count : 1);
		}
		case CostMultiplier.hab_modules:
		{
			TIHabState ref_hab3 = targetState.ref_hab;
			return (float)((ref_hab3 != null) ? ref_hab3.numCompletedModules : 1);
		}
		case CostMultiplier.faction_numControlPointsWeighted:
		{
			TIFactionState ref_faction = targetState.ref_faction;
			if (ref_faction == null)
			{
				return 1f;
			}
			return ref_faction.GetAnnualControlPointMaintenanceCost();
		}
		case CostMultiplier.army_miltech:
		{
			TIArmyState ref_army = targetState.ref_army;
			if (ref_army == null)
			{
				return 3.5f;
			}
			return ref_army.techLevel;
		}
		case CostMultiplier.globalTemperatureAnomaly_C:
			return Mathf.Max(1f, Mathf.Abs(TIGlobalValuesState.GlobalValues.temperatureAnomaly_C));
		case CostMultiplier.globalSeaLevelAnomaly_cm:
			return Mathf.Max(1f, TIGlobalValuesState.GlobalValues.globalSeaLevelAnomaly_cm);
		default:
			return 1f;
		}
	}

	// Token: 0x040007B4 RID: 1972
	public ResourceCostBuilder costBuilder;

	// Token: 0x040007B5 RID: 1973
	public CostMultiplier costMultiplier;

	// Token: 0x040007B6 RID: 1974
	public List<string> effectTemplateNames;

	// Token: 0x040007B7 RID: 1975
	public List<string> delayedEffectTemplateNames;

	// Token: 0x040007B8 RID: 1976
	public List<string> addNarrativeEvents;

	// Token: 0x040007B9 RID: 1977
	public List<string> removeNarrativeEvents;

	// Token: 0x040007BA RID: 1978
	public string projectGrantedTemplateName;

	// Token: 0x040007BB RID: 1979
	public string orgGrantedTemplateName;

	// Token: 0x040007BC RID: 1980
	public float weight;

	// Token: 0x040007BD RID: 1981
	public List<NarrativeEventWeightModifier> facWtMod;

	// Token: 0x040007BE RID: 1982
	public List<NarrativeEventWeightModifier> tarWtMod;

	// Token: 0x040007BF RID: 1983
	public List<NarrativeEventWeightModifier> secWtMod;

	// Token: 0x040007C0 RID: 1984
	public bool AIFavored;

	// Token: 0x040007C1 RID: 1985
	public bool forceAlert;
}
