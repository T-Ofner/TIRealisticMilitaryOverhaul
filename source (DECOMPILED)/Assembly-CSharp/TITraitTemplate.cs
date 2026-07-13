using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200028F RID: 655
public class TITraitTemplate : TIDataTemplate
{
	// Token: 0x06000900 RID: 2304 RVA: 0x0002AA9C File Offset: 0x00028C9C
	public bool CouncilorCanAddByAugment(TICouncilorState councilor)
	{
		return (this.XPCost > 0 || this.moneyCost > 0 || this.influenceCost > 0 || this.opsCost > 0 || this.boostCost > 0 || this.requiredProject != null) && !councilor.traits.Contains(this);
	}

	// Token: 0x06000901 RID: 2305 RVA: 0x0002AAEF File Offset: 0x00028CEF
	public bool CouncilorCanRemoveByAugment(TICouncilorState councilor)
	{
		return (this.XPCost < 0 || this.moneyCost < 0 || this.influenceCost < 0 || this.opsCost < 0 || this.boostCost < 0) && councilor.traits.Contains(this);
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x06000902 RID: 2306 RVA: 0x0002AB2C File Offset: 0x00028D2C
	public TIProjectTemplate requiredProject
	{
		get
		{
			return TemplateManager.Find<TIProjectTemplate>(this.projectDataName, true);
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000903 RID: 2307 RVA: 0x0002AB3A File Offset: 0x00028D3A
	public TITraitTemplate requiredTraitForUpgrade
	{
		get
		{
			return TemplateManager.Find<TITraitTemplate>(this.upgradesFrom, true);
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000904 RID: 2308 RVA: 0x0002AB48 File Offset: 0x00028D48
	public string description
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x06000905 RID: 2309 RVA: 0x0002AB79 File Offset: 0x00028D79
	public bool isGovernmentTrait
	{
		get
		{
			return this.specialTraitRule == SpecialTraitRule.Government;
		}
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06000906 RID: 2310 RVA: 0x0002AB84 File Offset: 0x00028D84
	public bool isCriminalTrait
	{
		get
		{
			return this.specialTraitRule == SpecialTraitRule.Criminal;
		}
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000907 RID: 2311 RVA: 0x0002AB90 File Offset: 0x00028D90
	public bool incomeTrait
	{
		get
		{
			if (this.incomeMoney == 0f && this.incomeInfluence == 0f && this.incomeOps == 0f && this.incomeBoost == 0f && this.incomeResearch == 0f && this.incomeProjects == 0)
			{
				return this.techBonuses.Any<TechBonus>((TechBonus x) => x.bonus != 0f);
			}
			return true;
		}
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x0002AC14 File Offset: 0x00028E14
	public bool CouncilorCanHave(TICouncilorState councilor, TIFactionState forFaction)
	{
		if (councilor.GetIndividualTraitChance(this, forFaction) > 0f && !councilor.traits.Contains(this))
		{
			int? num = this.grouping;
			int num2 = 0;
			return ((num.GetValueOrDefault() == num2) & (num != null)) || councilor.traits.None<TITraitTemplate>(delegate(TITraitTemplate x)
			{
				int? num3 = x.grouping;
				int? num4 = this.grouping;
				return (num3.GetValueOrDefault() == num4.GetValueOrDefault()) & (num3 != null == (num4 != null));
			});
		}
		return false;
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000909 RID: 2313 RVA: 0x0002AC78 File Offset: 0x00028E78
	public List<TIMissionTemplate> RestrictedMissions
	{
		get
		{
			if (this._restrictedMissions == null)
			{
				this._restrictedMissions = new List<TIMissionTemplate>();
				foreach (string text in this.restrictedMissionNames)
				{
					if (!string.IsNullOrEmpty(text))
					{
						TIMissionTemplate timissionTemplate = TemplateManager.Find<TIMissionTemplate>(text, false);
						if (timissionTemplate != null)
						{
							this._restrictedMissions.Add(timissionTemplate);
						}
						else
						{
							Log.Error("Bad mission name in restrictedMissionNames in " + base.dataName, Array.Empty<object>());
						}
					}
				}
			}
			return this._restrictedMissions;
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x0600090A RID: 2314 RVA: 0x0002AD18 File Offset: 0x00028F18
	public List<TIMissionTemplate> MissionsGranted
	{
		get
		{
			if (this._missionsGranted == null)
			{
				this._missionsGranted = new List<TIMissionTemplate>();
				foreach (string text in this.missionsGrantedNames)
				{
					if (!string.IsNullOrEmpty(text))
					{
						TIMissionTemplate timissionTemplate = TemplateManager.Find<TIMissionTemplate>(text, false);
						if (timissionTemplate != null)
						{
							this._missionsGranted.Add(timissionTemplate);
						}
						else
						{
							Log.Error("Bad mission name in missionsGrantedNames in " + base.dataName, Array.Empty<object>());
						}
					}
				}
			}
			return this._missionsGranted;
		}
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x0002ADB8 File Offset: 0x00028FB8
	public bool RerollTrait(TICouncilorState councilor, TIFactionState forFaction)
	{
		if (!string.IsNullOrEmpty(this.rerollTrait))
		{
			TITraitTemplate traitToReroll = TemplateManager.Find<TITraitTemplate>(this.rerollTrait, false);
			if (traitToReroll != null)
			{
				if (councilor.traits.Contains(traitToReroll) && this.rerollTraitBonus < 0f)
				{
					float num = councilor.GetIndividualTraitChance(traitToReroll, forFaction) + this.rerollTraitBonus;
					if (TIUtilities.RandomFloatValue() * 100f > num)
					{
						councilor.RemoveTrait(traitToReroll);
						return true;
					}
				}
				else if (!councilor.traits.Contains(traitToReroll) && this.rerollTraitBonus >= 0f)
				{
					int? num2 = traitToReroll.grouping;
					int num3 = 0;
					if (((num2.GetValueOrDefault() == num3) & (num2 != null)) || councilor.traits.None<TITraitTemplate>(delegate(TITraitTemplate x)
					{
						int? num5 = x.grouping;
						int? num6 = traitToReroll.grouping;
						return (num5.GetValueOrDefault() == num6.GetValueOrDefault()) & (num5 != null == (num6 != null));
					}))
					{
						float num4 = councilor.GetIndividualTraitChance(traitToReroll, forFaction) + this.rerollTraitBonus;
						if (TIUtilities.RandomFloatValue() * 100f <= num4)
						{
							councilor.AddTrait(traitToReroll, false);
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x0002AEE0 File Offset: 0x000290E0
	public string GetPerValueString(StatModVariable statModVariable)
	{
		switch (statModVariable)
		{
		case StatModVariable.MyFactionAtrocities:
			return Loc.T("UI.Traits.MyFactionAtrocities");
		case StatModVariable.Loyalty:
			return TIUtilities.GetAttributeString(CouncilorAttribute.Loyalty);
		case StatModVariable.MyFactionCouncilors:
			return Loc.T("UI.Traits.MyFactionCouncilors");
		case StatModVariable.MyFactionTurnedCouncilors:
			return Loc.T("UI.Traits.MyFactionTurnedCouncilors");
		case StatModVariable.MyFactionArmies:
			return Loc.T("UI.Traits.MyFactionArmies");
		case StatModVariable.MyFactionArmiesLost:
			return Loc.T("UI.Traits.MyFactionArmiesLost");
		case StatModVariable.MyFactionAliensRemoved:
			return Loc.T("UI.Traits.MyFactionAliensRemoved");
		case StatModVariable.MyFactionMaxProjects:
			return Loc.T("UI.Traits.MyFactionMaxProjects");
		case StatModVariable.HomeNationWars:
			return Loc.T("UI.Traits.HomeNationWars");
		case StatModVariable.HomeNationFederationMembers:
			return Loc.T("UI.Traits.HomeNationFederationMembers");
		case StatModVariable.HomeNationUnrest:
			return Loc.T("UI.Traits.HomeNationUnrest", new object[] { TemplateManager.global.unrestInlineSpritePath });
		case StatModVariable.HomeNationArmies:
			return Loc.T("UI.Traits.HomeNationArmies");
		case StatModVariable.HomeNationDemocracy:
			return Loc.T("UI.Traits.HomeNationDemocracy", new object[] { TemplateManager.global.democracyInlineSpritePath });
		case StatModVariable.HomeNationEducation:
			return Loc.T("UI.Traits.HomeNationEducation", new object[] { TemplateManager.global.educationInlineSpritePath });
		case StatModVariable.HomeNationMiltech:
			return Loc.T("UI.Traits.HomeNationMiltech", new object[] { TemplateManager.global.miltechInlineSpritePath });
		case StatModVariable.GlobalMaxMiltech:
			return Loc.T("UI.Traits.GlobalMaxMiltech", new object[] { TemplateManager.global.miltechInlineSpritePath });
		case StatModVariable.GlobalTemperatureAnomaly:
			return Loc.T("UI.Traits.GlobalTemperatureAnomaly");
		}
		return "Missing pervalue string";
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x0600090D RID: 2317 RVA: 0x0002B060 File Offset: 0x00029260
	public string fullTraitSummary
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(1200);
			stringBuilder.AppendLine(this.displayName);
			stringBuilder.AppendLine(this.description);
			StringBuilder stringBuilder2 = new StringBuilder(256);
			if (this.specialTraitRule != SpecialTraitRule.None)
			{
				string text = Loc.T(new StringBuilder("UI.Traits.").Append(this.specialTraitRule.ToString()).ToString(), new object[]
				{
					this.specialTraitRuleValue,
					(this.specialTraitRuleValue / 100f).ToPercent("P0")
				});
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.AppendLine(text);
				}
			}
			bool flag = false;
			if (this.incomeMoney != 0f)
			{
				stringBuilder2.Append(TemplateManager.global.moneyInlineSpritePath + this.incomeMoney.ToString());
				flag = true;
			}
			if (this.incomeInfluence != 0f)
			{
				stringBuilder2.Append(TemplateManager.global.influenceInlineSpritePath + this.incomeInfluence.ToString());
				flag = true;
			}
			if (this.incomeOps != 0f)
			{
				stringBuilder2.Append(TemplateManager.global.opsInlineSpritePath + this.incomeOps.ToString());
				flag = true;
			}
			if (this.incomeBoost != 0f)
			{
				stringBuilder2.Append(TemplateManager.global.boostInlineSpritePath + this.incomeBoost.ToString());
				flag = true;
			}
			if (this.incomeResearch != 0f)
			{
				stringBuilder2.Append(TemplateManager.global.researchInlineSpritePath + this.incomeResearch.ToString());
				flag = true;
			}
			if (this.incomeProjects != 0)
			{
				stringBuilder2.Append(TemplateManager.global.projectsInlineSpritePath + this.incomeProjects.ToString());
				flag = true;
			}
			if (flag)
			{
				string text2 = Loc.T("UI.Councilor.MonthlyIncome", new object[] { stringBuilder2.ToString() });
				stringBuilder.AppendLine(text2);
			}
			if (this.detectionInvBonus > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Traits.DetectionBonus", new object[] { this.detectionInvBonus }));
			}
			else if (this.detectionInvBonus < 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Traits.DetectionMalus", new object[] { this.detectionInvBonus }));
			}
			if (this.detectionEspBonus > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Traits.EnemyDetectionMalus", new object[] { this.detectionEspBonus }));
			}
			else if (this.detectionEspBonus < 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Traits.EnemyDetectionBonus", new object[] { this.detectionEspBonus }));
			}
			foreach (StatModifier statModifier in this.statMods)
			{
				stringBuilder2.Clear();
				if (statModifier.stat != CouncilorAttribute.None)
				{
					string attributeString = TIUtilities.GetAttributeString(statModifier.stat);
					switch (statModifier.operation)
					{
					case StatModSetOperation.SetToFixedValue:
						stringBuilder2.Append(Loc.T("UI.Traits.SetToFixedValue", new object[] { attributeString, statModifier.strValue }));
						break;
					case StatModSetOperation.IncreaseToValue:
						stringBuilder2.Append(Loc.T("UI.Traits.IncreaseToValue", new object[] { attributeString, statModifier.strValue }));
						break;
					case StatModSetOperation.DecreaseToValue:
						stringBuilder2.Append(Loc.T("UI.Traits.DecreaseToValue", new object[] { attributeString, statModifier.strValue }));
						break;
					case StatModSetOperation.Additive:
						if (statModifier.modifierValue >= 0)
						{
							stringBuilder2.Append(Loc.T("UI.Traits.AdditiveStatBonusPlus", new object[] { statModifier.strValue, attributeString }));
						}
						else
						{
							stringBuilder2.Append(Loc.T("UI.Traits.AdditiveStatBonusMinus", new object[] { statModifier.strValue, attributeString }));
						}
						break;
					case StatModSetOperation.AdditivePer:
						stringBuilder2.Append(Loc.T("UI.Traits.AdditivePer", new object[]
						{
							attributeString,
							this.GetPerValueString(this.GetStatModVariable(statModifier))
						}));
						break;
					case StatModSetOperation.SubtractivePer:
						stringBuilder2.Append(Loc.T("UI.Traits.SubtractivePer", new object[]
						{
							attributeString,
							this.GetPerValueString(this.GetStatModVariable(statModifier))
						}));
						break;
					case StatModSetOperation.Multiplicative:
						stringBuilder2.Append(Loc.T("UI.Traits.Multiplicative", new object[]
						{
							attributeString,
							statModifier.modifierValue.ToPercent("P0")
						}));
						break;
					case StatModSetOperation.SetToAnotherAttribute:
						stringBuilder2.Append(Loc.T("UI.Traits.SetToAnotherAttribute", new object[]
						{
							attributeString,
							TIUtilities.GetAttributeString(statModifier.strValue.ToEnum(CouncilorAttribute.None))
						}));
						break;
					}
					if (statModifier.conditionalModifier)
					{
						stringBuilder2.Append(statModifier.condition.GetDescription());
					}
					stringBuilder.AppendLine(stringBuilder2.ToString());
				}
			}
			foreach (TechBonus techBonus in this.techBonuses)
			{
				if (techBonus.bonus > 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.Traits.TechBonus", new object[]
					{
						techBonus.bonus.ToPercent("P0"),
						TIGenericTechTemplate.GetTechCategoryString(techBonus.category)
					}));
				}
				else if (techBonus.bonus < 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.Traits.TechMalus", new object[]
					{
						techBonus.bonus.ToPercent("P0"),
						TIGenericTechTemplate.GetTechCategoryString(techBonus.category)
					}));
				}
			}
			foreach (PriorityBonus priorityBonus in this.priorityBonuses)
			{
				if (priorityBonus.bonus > 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.Traits.PriorityBonus", new object[]
					{
						priorityBonus.bonus.ToPercent("P0"),
						TIUtilities.GetPriorityString(priorityBonus.priority, true)
					}));
				}
				else if (priorityBonus.bonus < 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.Traits.PriorityMalus", new object[]
					{
						priorityBonus.bonus.ToPercent("P0"),
						TIUtilities.GetPriorityString(priorityBonus.priority, true)
					}));
				}
			}
			if (this.XPModifier > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Traits.XPPenalty", new object[] { this.XPModifier.ToPercent("P0") }));
			}
			else if (this.XPModifier < 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Traits.XPBonus", new object[] { this.XPModifier.ToPercent("P0") }));
			}
			List<TIMissionTemplate> missionsGranted = this.MissionsGranted;
			if (missionsGranted.Count > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Traits.MissionsGranted"));
				foreach (TIMissionTemplate timissionTemplate in missionsGranted)
				{
					stringBuilder.AppendLine(timissionTemplate.displayName);
				}
			}
			List<TIMissionTemplate> restrictedMissions = this.RestrictedMissions;
			if (restrictedMissions.Count > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Traits.MissionsProhibited"));
				foreach (TIMissionTemplate timissionTemplate2 in restrictedMissions)
				{
					stringBuilder.AppendLine(timissionTemplate2.displayName);
				}
			}
			if (this.restrictedLocations != RestrictedLocations.None)
			{
				stringBuilder.AppendLine(TITraitTemplate.RestrictedLocationString(this));
			}
			return stringBuilder.ToString();
		}
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0002B86C File Offset: 0x00029A6C
	public static string RestrictedLocationString(TITraitTemplate trait)
	{
		RestrictedLocations restrictedLocations = trait.restrictedLocations;
		if (restrictedLocations == RestrictedLocations.None)
		{
			return string.Empty;
		}
		if (restrictedLocations != RestrictedLocations.HighUnrestNations)
		{
			return Loc.T(new StringBuilder("UI.Traits." + trait.restrictedLocations.ToString()).ToString());
		}
		return Loc.T(new StringBuilder("UI.Traits." + trait.restrictedLocations.ToString()).ToString(), new object[]
		{
			TemplateManager.global.HighUnrestDefinition.ToString("N1"),
			TemplateManager.global.unrestInlineSpritePath
		});
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0002B910 File Offset: 0x00029B10
	public static void ProcessLoyaltyChangeFromTraits(TIFactionState faction, SpecialTraitRule rule, int multiplier = 1)
	{
		foreach (TICouncilorState ticouncilorState in faction.councilors)
		{
			TITraitTemplate.ProcessLoyaltyChangeFromTraits(ticouncilorState, rule, multiplier);
		}
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0002B964 File Offset: 0x00029B64
	public static void ProcessPropagandaFromTraits(TIFactionState faction, SpecialTraitRule rule, float value)
	{
		if (rule == SpecialTraitRule.GlobalPropagandaIfKilled)
		{
			TINationState.GlobalPropaganda(faction.ideology, value);
		}
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0002B978 File Offset: 0x00029B78
	public static void ProcessLoyaltyChangeFromTraits(TICouncilorState councilor, SpecialTraitRule rule, int multiplier = 1)
	{
		TITraitTemplate traitWithSpecialTraitRule = councilor.GetTraitWithSpecialTraitRule(rule);
		if (traitWithSpecialTraitRule != null)
		{
			councilor.ModifyAttribute(CouncilorAttribute.Loyalty, (int)traitWithSpecialTraitRule.specialTraitRuleValue * multiplier);
			councilor.ModifyAttribute(CouncilorAttribute.ApparentLoyalty, (int)traitWithSpecialTraitRule.specialTraitRuleValue * multiplier);
		}
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x0002B9B4 File Offset: 0x00029BB4
	private StatModVariable GetStatModVariable(StatModifier statModifier)
	{
		string text = statModifier.strValue.ToLowerInvariant();
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2184636054U)
			{
				if (num <= 1342290998U)
				{
					if (num <= 1200442904U)
					{
						if (num != 131291080U)
						{
							if (num == 1200442904U)
							{
								if (text == "homenationarmies")
								{
									return StatModVariable.HomeNationArmies;
								}
							}
						}
						else if (text == "myfactionatrocities")
						{
							return StatModVariable.MyFactionAtrocities;
						}
					}
					else if (num != 1285318787U)
					{
						if (num == 1342290998U)
						{
							if (text == "myfactioncouncilors")
							{
								return StatModVariable.MyFactionCouncilors;
							}
						}
					}
					else if (text == "myfactionmaxprojects")
					{
						return StatModVariable.MyFactionMaxProjects;
					}
				}
				else if (num <= 1964499971U)
				{
					if (num != 1364683584U)
					{
						if (num == 1964499971U)
						{
							if (text == "myfactionaliensremoved")
							{
								return StatModVariable.MyFactionAliensRemoved;
							}
						}
					}
					else if (text == "myfactionturnedcouncilors")
					{
						return StatModVariable.MyFactionTurnedCouncilors;
					}
				}
				else if (num != 2001299409U)
				{
					if (num == 2184636054U)
					{
						if (text == "homenationdemocracy")
						{
							return StatModVariable.HomeNationDemocracy;
						}
					}
				}
				else if (text == "homenationmiltech")
				{
					return StatModVariable.HomeNationMiltech;
				}
			}
			else if (num <= 3700752394U)
			{
				if (num <= 3255149469U)
				{
					if (num != 3101693376U)
					{
						if (num == 3255149469U)
						{
							if (text == "globaltemperatureanomaly")
							{
								return StatModVariable.GlobalTemperatureAnomaly;
							}
						}
					}
					else if (text == "myfactionarmies")
					{
						return StatModVariable.MyFactionArmies;
					}
				}
				else if (num != 3535564509U)
				{
					if (num == 3700752394U)
					{
						if (text == "homenationwars")
						{
							return StatModVariable.HomeNationWars;
						}
					}
				}
				else if (text == "homenationeducation")
				{
					return StatModVariable.HomeNationEducation;
				}
			}
			else if (num <= 4083736278U)
			{
				if (num != 3790840016U)
				{
					if (num == 4083736278U)
					{
						if (text == "myfactionarmieslost")
						{
							return StatModVariable.MyFactionArmiesLost;
						}
					}
				}
				else if (text == "homenationunrest")
				{
					return StatModVariable.HomeNationUnrest;
				}
			}
			else if (num != 4139179537U)
			{
				if (num != 4192374462U)
				{
					if (num == 4231009087U)
					{
						if (text == "homenationfederationmembers")
						{
							return StatModVariable.HomeNationFederationMembers;
						}
					}
				}
				else if (text == "globalmaxmiltech")
				{
					return StatModVariable.GlobalMaxMiltech;
				}
			}
			else if (text == "loyalty")
			{
				return StatModVariable.Loyalty;
			}
		}
		return StatModVariable.none;
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x0002BC60 File Offset: 0x00029E60
	public int ApplyTraitStatValue(CouncilorAttribute attribute, TICouncilorState councilorWithTrait, TIFactionState viewingFaction, WhichStatModifier whichStatModifier, bool missionTargeting, TIGameState missionTarget = null)
	{
		int num = 0;
		if (attribute != CouncilorAttribute.None)
		{
			List<StatModifier> list = (from x in this.statMods
				where x.stat == attribute
				orderby (int)x.operation
				select x).ToList<StatModifier>();
			if (list.Count > 0)
			{
				TIFactionState tifactionState = ((missionTarget != null) ? missionTarget.ref_faction : null) ?? null;
				TINationState tinationState = councilorWithTrait.homeNation ?? null;
				int attribute2 = councilorWithTrait.GetAttribute(attribute, false, false, true, false, false, false);
				foreach (StatModifier statModifier in list)
				{
					bool flag = false;
					bool conditionalModifier = statModifier.conditionalModifier;
					if (whichStatModifier != WhichStatModifier.UnconditionalOnly && conditionalModifier)
					{
						flag = TITraitTemplate.<ApplyTraitStatValue>g__PassesTraitCondition|62_2(statModifier, viewingFaction, councilorWithTrait, missionTargeting, missionTarget);
					}
					else if (whichStatModifier != WhichStatModifier.ConditionalOnly && !conditionalModifier)
					{
						flag = true;
					}
					if (flag)
					{
						switch (statModifier.operation)
						{
						case StatModSetOperation.SetToFixedValue:
							num = statModifier.modifierValue - attribute2;
							break;
						case StatModSetOperation.Additive:
							num += statModifier.modifierValue;
							break;
						case StatModSetOperation.AdditivePer:
							switch (this.GetStatModVariable(statModifier))
							{
							case StatModVariable.MyFactionAtrocities:
								num += ((tifactionState != null) ? Math.Min(tifactionState.atrocities, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.HomeRegionNuked:
							{
								int num2 = num;
								TIRegionState homeRegion = councilorWithTrait.homeRegion;
								num = num2 + ((homeRegion != null) ? homeRegion.nuclearDetonations : 0);
								break;
							}
							case StatModVariable.MyFactionCouncilors:
								num += ((tifactionState != null) ? Math.Min(tifactionState.numActiveCouncilors, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.MyFactionTurnedCouncilors:
								num += ((tifactionState != null) ? Math.Min(tifactionState.turnedCouncilors.Count, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.MyFactionArmies:
								num += ((tifactionState != null) ? Math.Min(tifactionState.armies.Count, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.MyFactionArmiesLost:
							{
								int num3 = num;
								int num4;
								if (!(tifactionState != null))
								{
									num4 = 0;
								}
								else
								{
									num4 = Math.Min(tifactionState.armiesLost.Sum<KeyValuePair<ArmyType, int>>((KeyValuePair<ArmyType, int> x) => x.Value), TemplateManager.global.additivePerModifierCap);
								}
								num = num3 + num4;
								break;
							}
							case StatModVariable.MyFactionAliensRemoved:
								num += ((tifactionState != null) ? Math.Min(tifactionState.aliensRemoved, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.MyFactionMaxProjects:
								num += ((tifactionState != null) ? tifactionState.GetMaxSimultaneousProjects() : 1);
								break;
							case StatModVariable.HomeNationWars:
								num += ((tinationState != null) ? Math.Min(tinationState.wars.Count, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.HomeNationFederationMembers:
								num += ((tinationState != null && tinationState.inFederation) ? Math.Min(tinationState.federation.members.Count, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.HomeNationUnrest:
								num += ((tinationState != null) ? Math.Min((int)tinationState.unrest, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.HomeNationArmies:
								num += ((tinationState != null) ? Math.Min(tinationState.armies.Count, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.HomeNationDemocracy:
								num += ((tinationState != null) ? Math.Min((int)tinationState.democracy, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.HomeNationEducation:
								num += ((tinationState != null) ? Math.Min((int)tinationState.education, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.HomeNationMiltech:
								num += ((tinationState != null) ? Math.Min((int)tinationState.militaryTechLevel, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.GlobalMaxMiltech:
								num += ((tinationState != null) ? Math.Min((int)tinationState.maxMilitaryTechLevel, TemplateManager.global.additivePerModifierCap) : 0);
								break;
							case StatModVariable.GlobalTemperatureAnomaly:
								num += (int)TIGlobalValuesState.GlobalValues.temperatureAnomaly_C;
								break;
							}
							break;
						case StatModSetOperation.SubtractivePer:
							switch (this.GetStatModVariable(statModifier))
							{
							case StatModVariable.MyFactionAtrocities:
								num -= ((tifactionState != null) ? tifactionState.atrocities : 0);
								break;
							case StatModVariable.HomeRegionNuked:
							{
								int num5 = num;
								TIRegionState homeRegion2 = councilorWithTrait.homeRegion;
								num = num5 - ((homeRegion2 != null) ? homeRegion2.nuclearDetonations : 0);
								break;
							}
							case StatModVariable.MyFactionCouncilors:
								num -= ((tifactionState != null) ? tifactionState.numActiveCouncilors : 0);
								break;
							case StatModVariable.MyFactionTurnedCouncilors:
								num -= ((tifactionState != null) ? tifactionState.turnedCouncilors.Count : 0);
								break;
							case StatModVariable.MyFactionArmies:
								num -= ((tifactionState != null) ? tifactionState.armies.Count : 0);
								break;
							case StatModVariable.MyFactionArmiesLost:
							{
								int num6 = num;
								int num7;
								if (!(tifactionState != null))
								{
									num7 = 0;
								}
								else
								{
									num7 = tifactionState.armiesLost.Sum<KeyValuePair<ArmyType, int>>((KeyValuePair<ArmyType, int> x) => x.Value);
								}
								num = num6 - num7;
								break;
							}
							case StatModVariable.MyFactionAliensRemoved:
								num -= ((tifactionState != null) ? tifactionState.aliensRemoved : 0);
								break;
							case StatModVariable.MyFactionMaxProjects:
								num -= ((tifactionState != null) ? tifactionState.GetMaxSimultaneousProjects() : 1);
								break;
							case StatModVariable.HomeNationWars:
								num -= ((tinationState != null) ? tinationState.wars.Count : 0);
								break;
							case StatModVariable.HomeNationFederationMembers:
								num -= ((tinationState != null && tinationState.inFederation) ? tinationState.federation.members.Count : 0);
								break;
							case StatModVariable.HomeNationUnrest:
								num -= ((tinationState != null) ? ((int)tinationState.unrest) : 0);
								break;
							case StatModVariable.HomeNationArmies:
								num -= ((tinationState != null) ? tinationState.armies.Count : 0);
								break;
							case StatModVariable.HomeNationDemocracy:
								num -= ((tinationState != null) ? ((int)tinationState.democracy) : 0);
								break;
							case StatModVariable.HomeNationEducation:
								num -= ((tinationState != null) ? ((int)tinationState.education) : 0);
								break;
							case StatModVariable.HomeNationMiltech:
								num -= ((tinationState != null) ? ((int)tinationState.militaryTechLevel) : 0);
								break;
							case StatModVariable.GlobalMaxMiltech:
								num -= ((tinationState != null) ? ((int)tinationState.maxMilitaryTechLevel) : 0);
								break;
							case StatModVariable.GlobalTemperatureAnomaly:
								num -= (int)TIGlobalValuesState.GlobalValues.temperatureAnomaly_C;
								break;
							}
							break;
						case StatModSetOperation.Multiplicative:
							num = attribute2 * statModifier.modifierValue - attribute2;
							break;
						case StatModSetOperation.SetToAnotherAttribute:
							if (this.GetStatModVariable(statModifier) == StatModVariable.Loyalty)
							{
								num = councilorWithTrait.GetAttribute(CouncilorAttribute.Loyalty, false, false, true, false, false, false) - attribute2;
							}
							break;
						}
					}
				}
			}
		}
		return num;
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0002C468 File Offset: 0x0002A668
	[CompilerGenerated]
	internal static bool <ApplyTraitStatValue>g__PassesTraitCondition|62_2(StatModifier statModifier, TIFactionState viewingFaction, TICouncilorState councilorWithTrait, bool missionTargeting, TIGameState missionTarget)
	{
		TICondition condition = statModifier.condition;
		if (condition == null)
		{
			return true;
		}
		if (!missionTargeting)
		{
			return condition.PassesCondition(councilorWithTrait);
		}
		if (viewingFaction != councilorWithTrait.faction && (condition.ConditionTarget() == ConditionTargetType.nation || condition.ConditionTarget() == ConditionTargetType.region))
		{
			return condition.TargetPassesCondition(councilorWithTrait, TIMissionPhaseState.CouncilorLastKnownLocation(viewingFaction, councilorWithTrait));
		}
		return condition.TargetPassesCondition(councilorWithTrait, missionTarget);
	}

	// Token: 0x040006D7 RID: 1751
	public int? grouping;

	// Token: 0x040006D8 RID: 1752
	public int XPCost;

	// Token: 0x040006D9 RID: 1753
	public int moneyCost;

	// Token: 0x040006DA RID: 1754
	public int influenceCost;

	// Token: 0x040006DB RID: 1755
	public int opsCost;

	// Token: 0x040006DC RID: 1756
	public int boostCost;

	// Token: 0x040006DD RID: 1757
	public string projectDataName;

	// Token: 0x040006DE RID: 1758
	public string upgradesFrom;

	// Token: 0x040006DF RID: 1759
	public float incomeMoney;

	// Token: 0x040006E0 RID: 1760
	public float incomeInfluence;

	// Token: 0x040006E1 RID: 1761
	public float incomeOps;

	// Token: 0x040006E2 RID: 1762
	public float incomeBoost;

	// Token: 0x040006E3 RID: 1763
	public float incomeResearch;

	// Token: 0x040006E4 RID: 1764
	public int incomeProjects;

	// Token: 0x040006E5 RID: 1765
	public int detectionInvBonus;

	// Token: 0x040006E6 RID: 1766
	public int detectionEspBonus;

	// Token: 0x040006E7 RID: 1767
	public float XPModifier;

	// Token: 0x040006E8 RID: 1768
	public string rerollTrait;

	// Token: 0x040006E9 RID: 1769
	public float rerollTraitBonus;

	// Token: 0x040006EA RID: 1770
	public bool randomCouncilorsOnly;

	// Token: 0x040006EB RID: 1771
	public StatModifier[] statMods;

	// Token: 0x040006EC RID: 1772
	public List<string> missionsGrantedNames = new List<string>();

	// Token: 0x040006ED RID: 1773
	public List<string> restrictedMissionNames = new List<string>();

	// Token: 0x040006EE RID: 1774
	public float? baseChance = new float?(0f);

	// Token: 0x040006EF RID: 1775
	public RestrictedLocations restrictedLocations;

	// Token: 0x040006F0 RID: 1776
	public List<TechBonus> techBonuses = new List<TechBonus>();

	// Token: 0x040006F1 RID: 1777
	public List<PriorityBonus> priorityBonuses = new List<PriorityBonus>();

	// Token: 0x040006F2 RID: 1778
	public List<ClassChance> classChance = new List<ClassChance>();

	// Token: 0x040006F3 RID: 1779
	public bool easilyVisible;

	// Token: 0x040006F4 RID: 1780
	public SpecialTraitRule specialTraitRule;

	// Token: 0x040006F5 RID: 1781
	public float specialTraitRuleValue;

	// Token: 0x040006F6 RID: 1782
	public List<string> tags = new List<string>();

	// Token: 0x040006F7 RID: 1783
	private List<TIMissionTemplate> _restrictedMissions;

	// Token: 0x040006F8 RID: 1784
	private List<TIMissionTemplate> _missionsGranted;
}
