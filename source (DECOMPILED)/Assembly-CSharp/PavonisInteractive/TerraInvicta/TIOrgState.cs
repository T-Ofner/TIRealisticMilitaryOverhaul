using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using FullSerializer;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200075B RID: 1883
	public class TIOrgState : TIGameState
	{
		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060034DE RID: 13534 RVA: 0x0012E931 File Offset: 0x0012CB31
		// (set) Token: 0x060034DF RID: 13535 RVA: 0x0012E939 File Offset: 0x0012CB39
		[SerializeField]
		public string orgIconTemplateName { get; private set; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060034E0 RID: 13536 RVA: 0x0012E942 File Offset: 0x0012CB42
		// (set) Token: 0x060034E1 RID: 13537 RVA: 0x0012E94A File Offset: 0x0012CB4A
		[SerializeField]
		public string orgIconPath { get; private set; }

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060034E2 RID: 13538 RVA: 0x0012E953 File Offset: 0x0012CB53
		// (set) Token: 0x060034E3 RID: 13539 RVA: 0x0012E95B File Offset: 0x0012CB5B
		public string displayNameWithArticle { get; private set; }

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060034E4 RID: 13540 RVA: 0x0012E964 File Offset: 0x0012CB64
		public bool grantsMarked
		{
			get
			{
				return this.template.grantsMarked;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060034E5 RID: 13541 RVA: 0x0012E971 File Offset: 0x0012CB71
		// (set) Token: 0x060034E6 RID: 13542 RVA: 0x0012E979 File Offset: 0x0012CB79
		public bool applyingBonuses { get; private set; }

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060034E7 RID: 13543 RVA: 0x0012E982 File Offset: 0x0012CB82
		// (set) Token: 0x060034E8 RID: 13544 RVA: 0x0012E98A File Offset: 0x0012CB8A
		public TICouncilorState assignedCouncilor { get; private set; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060034E9 RID: 13545 RVA: 0x0012E993 File Offset: 0x0012CB93
		// (set) Token: 0x060034EA RID: 13546 RVA: 0x0012E99B File Offset: 0x0012CB9B
		public TIFactionState factionOrbit { get; private set; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060034EB RID: 13547 RVA: 0x0012E9A4 File Offset: 0x0012CBA4
		// (set) Token: 0x060034EC RID: 13548 RVA: 0x0012E9AC File Offset: 0x0012CBAC
		[fsIgnore]
		public TIOrgIconTemplate orgIconTemplate { get; private set; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060034ED RID: 13549 RVA: 0x0012E9B5 File Offset: 0x0012CBB5
		// (set) Token: 0x060034EE RID: 13550 RVA: 0x0012E9BD File Offset: 0x0012CBBD
		[fsIgnore]
		public List<TITraitTemplate> requiredOwnerTraits { get; private set; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060034EF RID: 13551 RVA: 0x0012E9C6 File Offset: 0x0012CBC6
		// (set) Token: 0x060034F0 RID: 13552 RVA: 0x0012E9CE File Offset: 0x0012CBCE
		[fsIgnore]
		public List<TITraitTemplate> prohibitedOwnerTraits { get; private set; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060034F1 RID: 13553 RVA: 0x0012E9D7 File Offset: 0x0012CBD7
		// (set) Token: 0x060034F2 RID: 13554 RVA: 0x0012E9DF File Offset: 0x0012CBDF
		public TIRegionState homeRegion { get; private set; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060034F3 RID: 13555 RVA: 0x0012E9E8 File Offset: 0x0012CBE8
		public override bool isOrgState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060034F4 RID: 13556 RVA: 0x0012E9EB File Offset: 0x0012CBEB
		public override Searchable searchable
		{
			get
			{
				return Searchable.withIntel;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x060034F5 RID: 13557 RVA: 0x0012E9EE File Offset: 0x0012CBEE
		public override TIFactionState ref_faction
		{
			get
			{
				return this.factionOrbit;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x060034F6 RID: 13558 RVA: 0x0012E9F6 File Offset: 0x0012CBF6
		public override TINationState ref_nation
		{
			get
			{
				return this.homeNation;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060034F7 RID: 13559 RVA: 0x0012E9FE File Offset: 0x0012CBFE
		public override TIRegionState ref_region
		{
			get
			{
				TIRegionState tiregionState;
				if ((tiregionState = this.homeRegion) == null)
				{
					TICouncilorState assignedCouncilor = this.assignedCouncilor;
					if (assignedCouncilor == null)
					{
						return null;
					}
					tiregionState = assignedCouncilor.ref_region;
				}
				return tiregionState;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060034F8 RID: 13560 RVA: 0x0012EA1B File Offset: 0x0012CC1B
		public override TISpaceBodyState ref_spaceBody
		{
			get
			{
				TIRegionState ref_region = this.ref_region;
				if (ref_region == null)
				{
					return null;
				}
				return ref_region.spaceBody;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x060034F9 RID: 13561 RVA: 0x0012EA2E File Offset: 0x0012CC2E
		public override TICouncilorState ref_councilor
		{
			get
			{
				return this.assignedCouncilor;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x060034FA RID: 13562 RVA: 0x0012EA36 File Offset: 0x0012CC36
		public override TIOrgState ref_org
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x060034FB RID: 13563 RVA: 0x0012EA39 File Offset: 0x0012CC39
		public override bool hasMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x060034FC RID: 13564 RVA: 0x0012EA3C File Offset: 0x0012CC3C
		public override bool hasEarthMapObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x060034FD RID: 13565 RVA: 0x0012EA3F File Offset: 0x0012CC3F
		public TIOrgTemplate template
		{
			get
			{
				return this.GetMyTemplate<TIOrgTemplate>();
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x060034FE RID: 13566 RVA: 0x0012EA47 File Offset: 0x0012CC47
		public TechBonus[] techBonuses
		{
			get
			{
				return this.template.techBonuses.Where<TechBonus>((TechBonus x) => x.bonus > 0f).ToArray<TechBonus>();
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x060034FF RID: 13567 RVA: 0x0012EA7D File Offset: 0x0012CC7D
		public bool hasCouncilor
		{
			get
			{
				return this.assignedCouncilor != null;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06003500 RID: 13568 RVA: 0x0012EA8B File Offset: 0x0012CC8B
		public bool hasFactionbutNoCouncilor
		{
			get
			{
				return this.unassignedCouncil != null;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06003501 RID: 13569 RVA: 0x0012EA99 File Offset: 0x0012CC99
		public TIProjectTemplate projectGranted
		{
			get
			{
				return this.template.projectGranted;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06003502 RID: 13570 RVA: 0x0012EAA6 File Offset: 0x0012CCA6
		public OrgType orgType
		{
			get
			{
				return this.template.orgType;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06003503 RID: 13571 RVA: 0x0012EAB3 File Offset: 0x0012CCB3
		public bool requiresNationInterest
		{
			get
			{
				return this.template.requiresNationality;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06003504 RID: 13572 RVA: 0x0012EAC0 File Offset: 0x0012CCC0
		public TIFactionState unassignedCouncil
		{
			get
			{
				if (!(this.factionOrbit != null) || !this.factionOrbit.unassignedOrgs.Contains(this))
				{
					return null;
				}
				return this.factionOrbit;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06003505 RID: 13573 RVA: 0x0012EAEB File Offset: 0x0012CCEB
		public TINationState homeNation
		{
			get
			{
				TIRegionState homeRegion = this.homeRegion;
				if (homeRegion == null)
				{
					return null;
				}
				return homeRegion.nation;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06003506 RID: 13574 RVA: 0x0012EAFE File Offset: 0x0012CCFE
		public string displayNameWithArticleCapitalized
		{
			get
			{
				return Utilities.Capitalize(this.displayNameWithArticle);
			}
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x0012EB0C File Offset: 0x0012CD0C
		public override void InitWithTemplate(TIDataTemplate rawTemplate)
		{
			if (!this.gameStateSubjectCreated)
			{
				TIOrgState.<>c__DisplayClass124_0 CS$<>8__locals1 = new TIOrgState.<>c__DisplayClass124_0();
				CS$<>8__locals1.<>4__this = this;
				base.InitWithTemplate(rawTemplate);
				this.templateName = rawTemplate.dataName;
				TIOrgState.<>c__DisplayClass124_0 CS$<>8__locals2 = CS$<>8__locals1;
				TIOrgTemplate tiorgTemplate = rawTemplate as TIOrgTemplate;
				if (tiorgTemplate == null)
				{
					throw new Exception("Invalid template type: " + rawTemplate.GetType().Name);
				}
				CS$<>8__locals2.template = tiorgTemplate;
				if (CS$<>8__locals1.template.randomized)
				{
					int i = 0;
					while (i <= 10)
					{
						bool flag = true;
						i++;
						OrgName orgName = new OrgName(CS$<>8__locals1.template.orgType, "first");
						OrgName orgName2 = new OrgName(CS$<>8__locals1.template.orgType, "second");
						string text;
						if (!GameControl.namelists.TryGetName<OrgName>(orgName, out text))
						{
							Error.Log(string.Format("Error getting org first name for {0}", CS$<>8__locals1.template.orgType), Array.Empty<object>());
						}
						string text2;
						if (!GameControl.namelists.TryGetName<OrgName>(orgName2, out text2))
						{
							Error.Log(string.Format("Error getting org second name for {0}", CS$<>8__locals1.template.orgType), Array.Empty<object>());
						}
						using (IEnumerator<TIOrgState> enumerator = (from x in GameStateManager.IterateByClass<TIOrgState>(false)
							where x != this
							select x).GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								if (enumerator.Current.displayName.Contains(text))
								{
									flag = false;
									break;
								}
							}
						}
						if (flag || i >= 10)
						{
							if (!text2.Contains("/"))
							{
								this.displayName = Loc.T("TIOrgTemplate.displayName.generic", new object[] { text, text2 });
								this.displayNameWithArticle = this.displayName;
								break;
							}
							string[] array = text2.Split(new char[] { '/' });
							if (char.IsUpper(array[0][0]))
							{
								this.displayName = Loc.T("TIOrgTemplate.displayName.genericWithArticle", new object[]
								{
									array[0],
									text,
									array[1]
								});
								this.displayNameWithArticle = this.displayName;
								break;
							}
							this.displayName = Loc.T("TIOrgTemplate.displayName.generic", new object[]
							{
								text,
								array[1]
							});
							this.displayNameWithArticle = Loc.T("TIOrgTemplate.displayName.genericWithArticle", new object[]
							{
								array[0],
								text,
								array[1]
							});
							break;
						}
					}
				}
				else
				{
					this.displayName = CS$<>8__locals1.template.displayName;
					this.displayNameWithArticle = CS$<>8__locals1.template.displayNameWithArticle;
				}
				this.tier = CS$<>8__locals1.template.tier;
				if (string.IsNullOrEmpty(CS$<>8__locals1.template.iconResource))
				{
					this.orgIconPath = "placeholders/icon_WIP";
					List<TIOrgIconTemplate> list = TemplateManager.IterateByClass<TIOrgIconTemplate>(true).ToList<TIOrgIconTemplate>();
					List<TIOrgIconTemplate> list2 = list.Where<TIOrgIconTemplate>((TIOrgIconTemplate x) => x.primaryOrgType == CS$<>8__locals1.template.orgType).ToList<TIOrgIconTemplate>();
					IEnumerable<string> usedIconTemplates = from x in GameStateManager.IterateByClass<TIOrgState>(false)
						select x.orgIconTemplateName;
					list2.RemoveAll((TIOrgIconTemplate x) => usedIconTemplates.Contains(x.dataName));
					if (list2.Count > 0)
					{
						this.orgIconTemplate = list2.SelectRandomItem<TIOrgIconTemplate>();
					}
					else
					{
						this.orgIconTemplate = list.FirstOrDefault<TIOrgIconTemplate>((TIOrgIconTemplate x) => x.ValidIconForOrg(CS$<>8__locals1.<>4__this.displayName, CS$<>8__locals1.template.orgType, CS$<>8__locals1.<>4__this.tier) && !usedIconTemplates.Contains(x.dataName));
						if (this.orgIconTemplate == null)
						{
							Log.Warn("Could not find unique icon for " + CS$<>8__locals1.template.orgType.ToString() + " T" + this.tier.ToString(), Array.Empty<object>());
							this.orgIconTemplate = list.Where<TIOrgIconTemplate>((TIOrgIconTemplate x) => x.ValidIconForOrg(CS$<>8__locals1.<>4__this.displayName, CS$<>8__locals1.template.orgType, CS$<>8__locals1.<>4__this.tier)).SelectRandomItem<TIOrgIconTemplate>();
							if (this.orgIconTemplate == null)
							{
								this.orgIconTemplate = list.SelectRandomItem<TIOrgIconTemplate>();
							}
						}
					}
					if (this.orgIconTemplate != null)
					{
						this.orgIconPath = this.orgIconTemplate.path;
					}
				}
				else
				{
					this.orgIconPath = CS$<>8__locals1.template.iconResource;
				}
				this.costMoney = CS$<>8__locals1.template.costMoney + (float)((CS$<>8__locals1.template.randCostMoney > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randCostMoney + 1) : 0);
				this.costInfluence = CS$<>8__locals1.template.costInfluence + (float)((CS$<>8__locals1.template.randCostInfluence > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randCostInfluence + 1) : 0);
				this.costOps = CS$<>8__locals1.template.costOps + (float)((CS$<>8__locals1.template.randCostOps > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randCostOps + 1) : 0);
				this.costBoost = CS$<>8__locals1.template.costBoost + (float)((CS$<>8__locals1.template.randCostBoost > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randCostBoost + 1) : 0);
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceIncomeMoney)
				{
					this.incomeMoney_month = CS$<>8__locals1.template.incomeMoney + (float)((CS$<>8__locals1.template.randIncomeMoney > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randIncomeMoney + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceIncomeInfluence)
				{
					this.incomeInfluence_month = CS$<>8__locals1.template.incomeInfluence + (float)((CS$<>8__locals1.template.randIncomeInfluence > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randIncomeInfluence + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceIncomeOps)
				{
					this.incomeOps_month = CS$<>8__locals1.template.incomeOps + (float)((CS$<>8__locals1.template.randIncomeOps > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randIncomeOps + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceIncomeResearch)
				{
					this.incomeResearch_month = CS$<>8__locals1.template.incomeResearch + (float)((CS$<>8__locals1.template.randIncomeResearch > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randIncomeResearch + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceIncomeBoost)
				{
					this.incomeBoost_month = CS$<>8__locals1.template.incomeBoost + (float)((CS$<>8__locals1.template.randIncomeBoost > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randIncomeBoost + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceIncomeMissionControl)
				{
					this.incomeMissionControl = CS$<>8__locals1.template.incomeMissionControl + (float)((CS$<>8__locals1.template.randIncomeMissionControl > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randIncomeMissionControl + 1) : 0);
				}
				this.projectCapacityGranted = CS$<>8__locals1.template.projectsGranted;
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chancePersuasion)
				{
					this.persuasion = CS$<>8__locals1.template.persuasion + ((CS$<>8__locals1.template.randPersuasion > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randPersuasion + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceCommand)
				{
					this.command = CS$<>8__locals1.template.command + ((CS$<>8__locals1.template.randCommand > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randCommand + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceInvestigation)
				{
					this.investigation = CS$<>8__locals1.template.investigation + ((CS$<>8__locals1.template.randInvestigation > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randInvestigation + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceEspionage)
				{
					this.espionage = CS$<>8__locals1.template.espionage + ((CS$<>8__locals1.template.randEspionage > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randEspionage + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceAdministration)
				{
					this.administration = CS$<>8__locals1.template.administration + ((CS$<>8__locals1.template.randAdministration > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randAdministration + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceSecurity)
				{
					this.security = CS$<>8__locals1.template.security + ((CS$<>8__locals1.template.randSecurity > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randSecurity + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceScience)
				{
					this.science = CS$<>8__locals1.template.science + ((CS$<>8__locals1.template.randScience > 0) ? TIUtilities.RandomRange(0, CS$<>8__locals1.template.randScience + 1) : 0);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceEconomyBonus)
				{
					this.economyBonus = (float)Math.Round((double)(CS$<>8__locals1.template.economyBonus + ((CS$<>8__locals1.template.randEconomyBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randEconomyBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceWelfareBonus)
				{
					this.welfareBonus = (float)Math.Round((double)(CS$<>8__locals1.template.welfareBonus + ((CS$<>8__locals1.template.randWelfareBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randWelfareBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceEnvironmentBonus)
				{
					this.environmentBonus = (float)Math.Round((double)(CS$<>8__locals1.template.environmentBonus + ((CS$<>8__locals1.template.randEnvironmentBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randEnvironmentBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceKnowledgeBonus)
				{
					this.knowledgeBonus = (float)Math.Round((double)(CS$<>8__locals1.template.knowledgeBonus + ((CS$<>8__locals1.template.randKnowledgeBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randKnowledgeBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceGovernmentBonus)
				{
					this.governmentBonus = (float)Math.Round((double)(CS$<>8__locals1.template.governmentBonus + ((CS$<>8__locals1.template.randGovernmentBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randGovernmentBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceUnityBonus)
				{
					this.unityBonus = (float)Math.Round((double)(CS$<>8__locals1.template.unityBonus + ((CS$<>8__locals1.template.randUnityBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randUnityBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceMilitaryBonus)
				{
					this.militaryBonus = (float)Math.Round((double)(CS$<>8__locals1.template.militaryBonus + ((CS$<>8__locals1.template.randMilitaryBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randMilitaryBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceSpoilsBonus)
				{
					this.spoilsBonus = (float)Math.Round((double)(CS$<>8__locals1.template.spoilsBonus + ((CS$<>8__locals1.template.randSpoilsBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randSpoilsBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceOppressionBonus)
				{
					this.oppressionBonus = (float)Math.Round((double)(CS$<>8__locals1.template.oppressionBonus + ((CS$<>8__locals1.template.randOppressionBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randOppressionBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceSpaceDevBonus)
				{
					this.spaceDevBonus = (float)Math.Round((double)(CS$<>8__locals1.template.spaceDevBonus + ((CS$<>8__locals1.template.randSpaceDevBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randSpaceDevBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceSpaceflightBonus)
				{
					this.spaceflightBonus = (float)Math.Round((double)(CS$<>8__locals1.template.spaceflightBonus + ((CS$<>8__locals1.template.randSpaceflightBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randSpaceflightBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceMCBonus)
				{
					this.MCBonus = (float)Math.Round((double)(CS$<>8__locals1.template.MCBonus + ((CS$<>8__locals1.template.randMCBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randMCBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				if ((float)Mathd.d100() <= CS$<>8__locals1.template.chanceMiningBonus)
				{
					this.miningBonus = (float)Math.Round((double)(CS$<>8__locals1.template.miningBonus + ((CS$<>8__locals1.template.randMiningBonus > 0f) ? TIUtilities.RandomRange(0f, CS$<>8__locals1.template.randMiningBonus) : 0f)), 2, MidpointRounding.ToEven);
				}
				this.XPModifier = CS$<>8__locals1.template.XPModifier;
				this.SetHomeRegion(null);
				this.takeoverDefense = CS$<>8__locals1.template.takeoverDefense;
			}
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x0012F8B8 File Offset: 0x0012DAB8
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			this.gameStateSubjectCreated = true;
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x0012F8C4 File Offset: 0x0012DAC4
		public void SetHomeRegion(TIRegionState overrideRegion = null)
		{
			if (overrideRegion != null)
			{
				this.homeRegion = overrideRegion;
			}
			else
			{
				this.homeRegion = this.SelectHomeRegion();
			}
			if (!this.template.randomized && this.template.requiresNationality && this.homeRegion == null)
			{
				TICouncilorState assignedCouncilor = this.assignedCouncilor;
				if (assignedCouncilor != null)
				{
					assignedCouncilor.orgs.Remove(this);
				}
				this.assignedCouncilor = null;
				base.ArchiveState(true);
				GameStateManager.RemoveGameState<TIOrgState>(base.ID, false);
			}
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x0012F94C File Offset: 0x0012DB4C
		public TIRegionState SelectHomeRegion()
		{
			if (!string.IsNullOrEmpty(this.template.homeRegionMapTemplateName))
			{
				if (TemplateManager.Find<TIMapRegionTemplate>(this.template.homeRegionMapTemplateName, false) == null)
				{
					return null;
				}
				TIRegionState tiregionState = GameStateManager.MapRegionLookup(this.template.homeRegionMapTemplateName);
				if (tiregionState != null)
				{
					return tiregionState;
				}
			}
			if (this.requiredNationInterest != null)
			{
				if (this.requiredNationInterest.extant)
				{
					return this.requiredNationInterest.capital;
				}
				return this.requiredNationInterest.originalCapital;
			}
			else
			{
				if (this.template.orgType == OrgType.Faction)
				{
					return null;
				}
				Dictionary<TIRegionState, float> dictionary = TIRegionState.GlobalGDPProportions();
				foreach (TIRegionState tiregionState2 in dictionary.Keys.ToList<TIRegionState>())
				{
					if (tiregionState2.nation.alienNation)
					{
						Dictionary<TIRegionState, float> dictionary2 = dictionary;
						TIRegionState tiregionState3 = tiregionState2;
						dictionary2[tiregionState3] /= 1E+12f;
					}
					else
					{
						if (this.tier >= 2 && tiregionState2.colonyRegion)
						{
							List<TITraitTemplate> requiredOwnerTraits = this.requiredOwnerTraits;
							bool flag;
							if (requiredOwnerTraits == null)
							{
								flag = true;
							}
							else
							{
								flag = requiredOwnerTraits.None<TITraitTemplate>((TITraitTemplate x) => x.isCriminalTrait);
							}
							if (flag)
							{
								Dictionary<TIRegionState, float> dictionary2 = dictionary;
								TIRegionState tiregionState3 = tiregionState2;
								dictionary2[tiregionState3] /= 1E+12f;
								continue;
							}
						}
						if (this.orgType == OrgType.Resource && !tiregionState2.coreResourceRegion)
						{
							Dictionary<TIRegionState, float> dictionary2 = dictionary;
							TIRegionState tiregionState3 = tiregionState2;
							dictionary2[tiregionState3] /= 1E+12f;
						}
						else if (this.tier >= 3 && !tiregionState2.coreEconomicRegion)
						{
							if (this.requiredOwnerTraits != null)
							{
								if (!this.requiredOwnerTraits.None<TITraitTemplate>((TITraitTemplate x) => x.isCriminalTrait && x.isGovernmentTrait))
								{
									continue;
								}
							}
							Dictionary<TIRegionState, float> dictionary2 = dictionary;
							TIRegionState tiregionState3 = tiregionState2;
							dictionary2[tiregionState3] /= 1E+12f;
						}
					}
				}
				return dictionary.SelectRandomWeightedItem<KeyValuePair<TIRegionState, float>>((KeyValuePair<TIRegionState, float> k) => k.Value, -1f, 1E-37f).Key;
			}
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x0012FBA0 File Offset: 0x0012DDA0
		public void InitRunTimeValues()
		{
			this.missionsGranted = this.template.missionsGranted.ToList<TIMissionTemplate>();
			this.requiredOwnerTraits = new List<TITraitTemplate>(this.template.requiredTraitTemplates);
			this.affinities = new List<FactionIdeology>();
			this.restrictedIdeologies = new List<FactionIdeology>();
			this.orgIconTemplate = (string.IsNullOrEmpty(this.orgIconTemplateName) ? null : TemplateManager.Find<TIOrgIconTemplate>(this.orgIconTemplateName, false));
			this.prohibitedOwnerTraits = new List<TITraitTemplate>(this.template.prohibitedTraitTemplates);
			foreach (FactionIdeology factionIdeology in this.template.affinities)
			{
				if (factionIdeology != FactionIdeology.None)
				{
					this.affinities.Add(factionIdeology);
				}
			}
			foreach (FactionIdeology factionIdeology2 in this.template.restricted)
			{
				if (factionIdeology2 != FactionIdeology.None)
				{
					this.restrictedIdeologies.Add(factionIdeology2);
				}
			}
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x0012FCCC File Offset: 0x0012DECC
		public override void PostGlobalGameStateCreateInit_2()
		{
			if (this.template == null)
			{
				Log.Error(this.templateName + " orgTemplate is not config. This may be due to mods. Removing.", Array.Empty<object>());
				if (this.assignedCouncilor != null)
				{
					this.ref_councilor.RemoveOrg(this);
				}
				else if (this.factionOrbit != null)
				{
					this.factionOrbit.RemoveOrgFromUnassignedPool(this);
					this.factionOrbit.availableOrgs.Remove(this);
				}
				this.killMe = true;
				return;
			}
			if (!string.IsNullOrEmpty(this.template.iconResource))
			{
				this.orgIconPath = this.template.iconResource;
			}
			if (this.takeoverDefense == 0f && this.template.takeoverDefense != 0f)
			{
				this.takeoverDefense = this.template.takeoverDefense;
			}
			this.InitRunTimeValues();
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x0012FDA4 File Offset: 0x0012DFA4
		public override void PostCanvasManagerCreateInit_3()
		{
			if (this.homeRegion == null && (!this.gameStateSubjectCreated || this.template.orgType != OrgType.Faction))
			{
				this.SetHomeRegion(null);
			}
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x0012FDD4 File Offset: 0x0012DFD4
		public override void PostVisualizerCreationInit_7()
		{
			if (this.assignedCouncilor != null && (!TIGameState.Valid(this.assignedCouncilor) || !this.assignedCouncilor.orgs.Contains(this)))
			{
				Log.Error(this.displayName + " was assigned to councilor ID " + this.assignedCouncilor.ID.ToString() + "but councilor was invalid or did not record this. This is an error.", Array.Empty<object>());
				this.UnassignCouncilor(this.assignedCouncilor);
			}
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x0012FE53 File Offset: 0x0012E053
		public override void PostEverythingSaveRepair_8()
		{
			if (this.killMe)
			{
				GameStateManager.RemoveGameState<TIOrgState>(base.ID, false);
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06003510 RID: 13584 RVA: 0x0012FE6A File Offset: 0x0012E06A
		public Sprite icon
		{
			get
			{
				if (this._icon == null)
				{
					this._icon = GameControl.assetLoader.LoadAsset<Sprite>(this.orgIconPath);
				}
				return this._icon;
			}
		}

		// Token: 0x06003511 RID: 13585 RVA: 0x0012FE98 File Offset: 0x0012E098
		public int GetStatBonus(CouncilorAttribute stat)
		{
			switch (stat)
			{
			case CouncilorAttribute.Persuasion:
				return this.persuasion;
			case CouncilorAttribute.Investigation:
				return this.investigation;
			case CouncilorAttribute.Espionage:
				return this.espionage;
			case CouncilorAttribute.Command:
				return this.command;
			case CouncilorAttribute.Administration:
				return this.administration;
			case CouncilorAttribute.Science:
				return this.science;
			case CouncilorAttribute.Security:
				return this.security;
			default:
				return 0;
			}
		}

		// Token: 0x06003512 RID: 13586 RVA: 0x0012FF00 File Offset: 0x0012E100
		public TIResourcesCost GetPurchaseCost(TIFactionState faction)
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			float num = this.costMoney;
			TIRegionState homeRegion = this.homeRegion;
			TIGameState tigameState;
			if (homeRegion == null)
			{
				tigameState = null;
			}
			else
			{
				TINationState nation = homeRegion.nation;
				tigameState = ((nation != null) ? nation.GetControlPointTypeOwner(ControlPointType.Corporations) : null);
			}
			if (tigameState == faction)
			{
				num *= TemplateManager.global.corporationsOrgMoneyDiscount;
			}
			tiresourcesCost.AddCost(FactionResource.Money, (float)((int)(num + TIEffectsState.SumEffectsModifiers(Context.OrgPurchaseCost, faction, num, FactionResource.Money.ToString()))), true);
			float num2 = this.costInfluence;
			TIRegionState homeRegion2 = this.homeRegion;
			TIGameState tigameState2;
			if (homeRegion2 == null)
			{
				tigameState2 = null;
			}
			else
			{
				TINationState nation2 = homeRegion2.nation;
				tigameState2 = ((nation2 != null) ? nation2.GetControlPointTypeOwner(ControlPointType.TradeUnions) : null);
			}
			if (tigameState2 == faction)
			{
				num2 *= TemplateManager.global.tradeUnionsOrgInfluenceDiscount;
			}
			tiresourcesCost.AddCost(FactionResource.Influence, (float)((int)(num2 + TIEffectsState.SumEffectsModifiers(Context.OrgPurchaseCost, faction, num2, FactionResource.Influence.ToString()))), true);
			tiresourcesCost.AddCost(FactionResource.Operations, (float)((int)(this.costOps + TIEffectsState.SumEffectsModifiers(Context.OrgPurchaseCost, faction, this.costOps, FactionResource.Operations.ToString()))), true);
			tiresourcesCost.AddCost(FactionResource.Boost, (float)((int)(this.costBoost + TIEffectsState.SumEffectsModifiers(Context.OrgPurchaseCost, faction, this.costBoost, FactionResource.Boost.ToString()))), true);
			return tiresourcesCost;
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x00130030 File Offset: 0x0012E230
		public TIResourcesCost GetSalePrice(bool negative = false)
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			float num = this.costMoney * TemplateManager.global.sellOrgDiscount;
			if (negative)
			{
				num *= -1f;
			}
			tiresourcesCost.AddCost(FactionResource.Money, num, true);
			return tiresourcesCost;
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x00130068 File Offset: 0x0012E268
		public TIResourcesCost GetTransferCost()
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			if (this.costMoney > 0f || this.costInfluence > 0f)
			{
				tiresourcesCost.AddCost(FactionResource.Money, this.costMoney * TemplateManager.global.transferOrgCostMultiplier, true);
				tiresourcesCost.AddCost(FactionResource.Influence, this.costInfluence * TemplateManager.global.transferOrgCostMultiplier, true);
			}
			else
			{
				tiresourcesCost.AddCost(FactionResource.Money, 1f, true);
			}
			return tiresourcesCost;
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x001300D7 File Offset: 0x0012E2D7
		public TIResourcesCost GetPurchaseOrTransferCost(TIFactionState faction)
		{
			if (this.hasCouncilor || faction.unassignedOrgs.Contains(this))
			{
				return this.GetTransferCost();
			}
			return this.GetPurchaseCost(faction);
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x001300FD File Offset: 0x0012E2FD
		public void SetFactionOrbit(TIFactionState faction)
		{
			this.factionOrbit = faction;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x00130106 File Offset: 0x0012E306
		public void ClearFactionOrbit()
		{
			this.factionOrbit = null;
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x0013010F File Offset: 0x0012E30F
		public void AssignCouncilor(TICouncilorState councilor)
		{
			this.assignedCouncilor = councilor;
			if (councilor != null && councilor.faction != null)
			{
				this.SetFactionOrbit(councilor.faction);
			}
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x0013013B File Offset: 0x0012E33B
		public void UnassignCouncilor(TICouncilorState councilor)
		{
			if (this.assignedCouncilor == councilor)
			{
				this.assignedCouncilor = null;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x0600351A RID: 13594 RVA: 0x00130152 File Offset: 0x0012E352
		public TINationState requiredNationInterest
		{
			get
			{
				if (!this.requiresNationInterest)
				{
					return null;
				}
				return this.homeRegion.nation;
			}
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x00130169 File Offset: 0x0012E369
		public float AvailabilityModifier(TIFactionState faction)
		{
			return (float)(this.affinities.Contains(faction.ideology.ideology) ? 2 : 1);
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x00130188 File Offset: 0x0012E388
		public bool AllowedOnFactionMarket(TIFactionState faction)
		{
			return this.template.allowedOnMarket && this.HasRequiredTech() && this.MeetsIdeologyRequirement(faction) && this.orgType != OrgType.Faction;
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x001301B6 File Offset: 0x0012E3B6
		public bool HasRequiredTech()
		{
			return this.template.requiredTechTemplate == null || (this.template.requiredTechTemplate != null && TIGlobalResearchState.TechFinished(this.template.requiredTechTemplate));
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x0600351E RID: 13598 RVA: 0x001301E6 File Offset: 0x0012E3E6
		public bool restrictiveOwnership
		{
			get
			{
				return this.requiresNationInterest || this.requiredOwnerTraits.Count > 0;
			}
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x00130200 File Offset: 0x0012E400
		public bool IsEligibleForFaction(TIFactionState faction)
		{
			return (this.AllowedOnFactionMarket(faction) || (this.orgType == OrgType.Faction && this.affinities.Contains(faction.ideology.ideology)) || (!this.template.allowedOnMarket && this.factionOrbit == faction && this.HasRequiredTech() && this.MeetsIdeologyRequirement(faction))) && this.MeetsNationInterestRequirement(faction);
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x0013026C File Offset: 0x0012E46C
		private bool MeetsIdeologyRequirement(TIFactionState faction)
		{
			return !this.restrictedIdeologies.Contains(faction.ideology.ideology);
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x00130288 File Offset: 0x0012E488
		private bool MeetsNationInterestRequirement(TIFactionState faction)
		{
			if (!this.requiresNationInterest)
			{
				return true;
			}
			IEnumerable<TINationState> enumerable = faction.controlPoints.Select<TIControlPoint, TINationState>((TIControlPoint x) => x.nation);
			List<TIRegionState> list;
			if (enumerable == null)
			{
				list = null;
			}
			else
			{
				list = enumerable.SelectMany<TINationState, TIRegionState>((TINationState y) => y.regions).ToList<TIRegionState>();
			}
			List<TIRegionState> list2 = list;
			if (faction.IsAlienProxy)
			{
				list2.AddRange(GameStateManager.AlienNation().regions);
			}
			if (list2.Contains(this.homeRegion))
			{
				return true;
			}
			return faction.councilors.Select<TICouncilorState, TINationState>((TICouncilorState x) => x.homeNation).SelectMany<TINationState, TIRegionState>((TINationState y) => y.regions).ToList<TIRegionState>()
				.Contains(this.homeRegion);
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x00130383 File Offset: 0x0012E583
		private bool HasAllRequiredTraits(TICouncilorState councilor)
		{
			return !this.requiredOwnerTraits.Except<TITraitTemplate>(councilor.traits).Any<TITraitTemplate>();
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x0013039E File Offset: 0x0012E59E
		private bool HasNoProhibitedTraits(TICouncilorState councilor)
		{
			return !councilor.traits.Any<TITraitTemplate>((TITraitTemplate x) => this.prohibitedOwnerTraits.Contains(x));
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x001303BA File Offset: 0x0012E5BA
		public bool IsEligibleForCouncilor(TICouncilorState councilor)
		{
			return this.IsEligibleForFaction(councilor.faction) && this.HasNoProhibitedTraits(councilor) && (this.requiredOwnerTraits == null || this.HasAllRequiredTraits(councilor));
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x001303E8 File Offset: 0x0012E5E8
		public string IneligibleReasonString(TICouncilorState councilor)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.IsEligibleForFaction(councilor.faction))
			{
				if (this.templateName == TIGlobalConfig.globalConfig.alienShockTroopOrgDataName)
				{
					stringBuilder.AppendLine().Append(Loc.T("UI.Orgs.Salamanders", new object[] { councilor.displayName }));
				}
				else if (!this.MeetsIdeologyRequirement(councilor.faction))
				{
					stringBuilder.AppendLine().Append(Loc.T("UI.Orgs.Ideology", new object[] { councilor.faction.displayNameCapitalized }));
				}
				else if (!this.template.allowedOnMarket || this.orgType == OrgType.Faction)
				{
					stringBuilder.AppendLine().Append(Loc.T("UI.Orgs.CantTransfer"));
				}
				else if (this.requiresNationInterest && this.homeRegion != null && !this.MeetsNationInterestRequirement(councilor.faction))
				{
					stringBuilder.AppendLine().Append(Loc.T("UI.Orgs.RequiresNation", new object[] { this.homeNation.displayNameWithArticle }));
				}
				else
				{
					stringBuilder.AppendLine().Append(Loc.T("UI.Orgs.IneligibleFaction", new object[] { councilor.faction.displayNameCapitalized }));
				}
			}
			if (!this.HasNoProhibitedTraits(councilor))
			{
				StringBuilder stringBuilder2 = stringBuilder.AppendLine();
				string text = "UI.Orgs.ProhibitedTraits";
				object[] array = new object[1];
				array[0] = TIUtilities.ConstructTextList(this.prohibitedOwnerTraits.ConvertAll<TIDataTemplate>((TITraitTemplate x) => x), false, false);
				stringBuilder2.Append(Loc.T(text, array));
			}
			if (this.requiredOwnerTraits != null && !this.HasAllRequiredTraits(councilor))
			{
				StringBuilder stringBuilder3 = stringBuilder.AppendLine();
				string text2 = "UI.Orgs.RequiresTraits";
				object[] array2 = new object[1];
				array2[0] = TIUtilities.ConstructTextList(this.requiredOwnerTraits.ConvertAll<TIDataTemplate>((TITraitTemplate x) => x), false, false);
				stringBuilder3.Append(Loc.T(text2, array2));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x001305F2 File Offset: 0x0012E7F2
		public bool CouncilorCanAcquire(TICouncilorState councilor)
		{
			if (this.IsEligibleForCouncilor(councilor) && !councilor.detained)
			{
				TISpaceObjectState ref_spaceObject = councilor.ref_spaceObject;
				return ref_spaceObject != null && ref_spaceObject.inEarthSystem;
			}
			return false;
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06003527 RID: 13607 RVA: 0x00130618 File Offset: 0x0012E818
		public TIFactionState miningFaction
		{
			get
			{
				if (!this.assignedCouncilor.isAlien)
				{
					return this.assignedCouncilor.faction;
				}
				return GameStateManager.AlienProxy();
			}
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x00130638 File Offset: 0x0012E838
		public void SetOrgActivationStatus(bool activate)
		{
			if (this.applyingBonuses != activate && this.assignedCouncilor != null && this.assignedCouncilor.faction != null)
			{
				TIFactionState faction = this.assignedCouncilor.faction;
				this.applyingBonuses = activate;
				faction.SetResourceIncomeDataDirty();
				TIOrgTemplate template = this.template;
				if (template != null && template.projectsGranted > 0)
				{
					faction.CheckForOrgProjectStatusChange();
				}
				if (this.miningBonus > 0f)
				{
					this.miningFaction.habs.ForEach(delegate(TIHabState x)
					{
						x.UpdateCurrentAnnualNetResourceIncomes(false);
					});
				}
				this.assignedCouncilor.SetAttributesDirty();
				GameControl.eventManager.TriggerEvent(new CouncilorValuesChanged(this.assignedCouncilor), null, new object[] { this.assignedCouncilor, faction });
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06003529 RID: 13609 RVA: 0x0013071E File Offset: 0x0012E91E
		public string tierStars
		{
			get
			{
				return Loc.T(new StringBuilder("UI.Councilor.Orgs.Tier").Append(this.tier.ToString()).ToString());
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x0600352A RID: 13610 RVA: 0x00130744 File Offset: 0x0012E944
		public string tierStarsInline
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.tier; i++)
				{
					stringBuilder.Append(TemplateManager.global.starInlineSpritePath);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x0600352B RID: 13611 RVA: 0x00130780 File Offset: 0x0012E980
		public string smallTierStarsInline
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.tier; i++)
				{
					stringBuilder.Append(TemplateManager.global.starInlineSpritePath_sizeOverride60);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600352C RID: 13612 RVA: 0x001307BC File Offset: 0x0012E9BC
		public string QuickDescription(bool insertSpaces = false)
		{
			TIOrgState.<>c__DisplayClass169_0 CS$<>8__locals1;
			CS$<>8__locals1.insertSpaces = insertSpaces;
			CS$<>8__locals1.sb = new StringBuilder();
			CS$<>8__locals1.iconsAdded = 0;
			if (this.incomeMoney_month > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TemplateManager.global.moneyInlineSpritePath, ref CS$<>8__locals1);
			}
			if (this.incomeInfluence_month > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TemplateManager.global.influenceInlineSpritePath, ref CS$<>8__locals1);
			}
			if (this.incomeOps_month > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TemplateManager.global.opsInlineSpritePath, ref CS$<>8__locals1);
			}
			if (this.incomeBoost_month > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TemplateManager.global.boostInlineSpritePath, ref CS$<>8__locals1);
			}
			if (this.incomeMissionControl > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TemplateManager.global.missionControlInlineSpritePath, ref CS$<>8__locals1);
			}
			if (this.incomeResearch_month > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TemplateManager.global.researchInlineSpritePath, ref CS$<>8__locals1);
			}
			if (this.projectCapacityGranted > 0)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TemplateManager.global.projectsInlineSpritePath, ref CS$<>8__locals1);
			}
			if (this.persuasion > 0)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TIUtilities.InlineAttributeStr(CouncilorAttribute.Persuasion), ref CS$<>8__locals1);
			}
			if (this.investigation > 0)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TIUtilities.InlineAttributeStr(CouncilorAttribute.Investigation), ref CS$<>8__locals1);
			}
			if (this.espionage > 0)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TIUtilities.InlineAttributeStr(CouncilorAttribute.Espionage), ref CS$<>8__locals1);
			}
			if (this.command > 0)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TIUtilities.InlineAttributeStr(CouncilorAttribute.Command), ref CS$<>8__locals1);
			}
			if (this.administration > 0)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TIUtilities.InlineAttributeStr(CouncilorAttribute.Administration), ref CS$<>8__locals1);
			}
			if (this.science > 0)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TIUtilities.InlineAttributeStr(CouncilorAttribute.Science), ref CS$<>8__locals1);
			}
			if (this.security > 0)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TIUtilities.InlineAttributeStr(CouncilorAttribute.Security), ref CS$<>8__locals1);
			}
			for (int i = 0; i < this.techBonuses.Length; i++)
			{
				if (this.techBonuses[i].bonus > 0f)
				{
					TIOrgState.<QuickDescription>g__AddIcon|169_0(TIGenericTechTemplate.categoryInlineSprite(this.techBonuses[i].category), ref CS$<>8__locals1);
				}
			}
			if (this.economyBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Economy), ref CS$<>8__locals1);
			}
			if (this.welfareBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Welfare), ref CS$<>8__locals1);
			}
			if (this.environmentBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Environment), ref CS$<>8__locals1);
			}
			if (this.knowledgeBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Knowledge), ref CS$<>8__locals1);
			}
			if (this.governmentBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Government), ref CS$<>8__locals1);
			}
			if (this.unityBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Unity), ref CS$<>8__locals1);
			}
			if (this.oppressionBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Oppression), ref CS$<>8__locals1);
			}
			if (this.spoilsBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Spoils), ref CS$<>8__locals1);
			}
			if (this.militaryBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Military), ref CS$<>8__locals1);
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Military_FoundMilitary), ref CS$<>8__locals1);
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Military_BuildArmy), ref CS$<>8__locals1);
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Military_BuildNavy), ref CS$<>8__locals1);
				if (TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSpaceDefenses))
				{
					TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Military_BuildSpaceDefenses), ref CS$<>8__locals1);
				}
			}
			if (this.spaceDevBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Funding), ref CS$<>8__locals1);
			}
			if (this.spaceflightBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Civilian_InitiateSpaceflightProgram), ref CS$<>8__locals1);
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.LaunchFacilities), ref CS$<>8__locals1);
				if (TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSTOSquadron))
				{
					TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.Military_BuildSTOSquadron), ref CS$<>8__locals1);
				}
			}
			if (this.MCBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TINationState.GetInlinePriorityIcon(PriorityType.MissionControl), ref CS$<>8__locals1);
			}
			if (this.miningBonus > 0f)
			{
				TIOrgState.<QuickDescription>g__AddIcon|169_0(TemplateManager.global.pathInlineSpaceMiningIcon, ref CS$<>8__locals1);
			}
			return CS$<>8__locals1.sb.ToString();
		}

		// Token: 0x0600352D RID: 13613 RVA: 0x00130B60 File Offset: 0x0012ED60
		public string description(bool includeDisplayName, TIFactionState viewingFaction, bool includeOwnership = false, bool includeCost = false)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (includeDisplayName)
			{
				stringBuilder = stringBuilder.Append(this.displayName).AppendLine();
				stringBuilder.AppendLine(this.tierStarsInline);
			}
			if (includeOwnership)
			{
				if (viewingFaction.GetViewofCouncilor(this.assignedCouncilor).orgs.Contains(this))
				{
					stringBuilder.AppendLine(Loc.T("UI.Orgs.Ownership", new object[]
					{
						this.assignedCouncilor.displayName,
						this.assignedCouncilor.faction.displayNameWithColor
					}));
				}
				else if (viewingFaction.GetViewofFaction(this.factionOrbit).knownUnassignedOrgsPool.Contains(this))
				{
					stringBuilder.AppendLine(Loc.T("UI.Orgs.PoolOrg", new object[] { this.factionOrbit.adjectiveWithColor }));
				}
			}
			if (this.assignedCouncilor != null && this.assignedCouncilor.faction != null && !this.applyingBonuses)
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.NotApplyingBonuses"));
			}
			if (this.homeRegion != null)
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.HomeRegion", new object[] { this.homeRegion.displayName })).AppendLine();
			}
			if (this.requiredOwnerTraits.Count > 0)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				string text = "UI.Orgs.RequiresTraits";
				object[] array = new object[1];
				array[0] = TIUtilities.ConstructTextList(this.requiredOwnerTraits.ConvertAll<TIDataTemplate>((TITraitTemplate x) => x), false, false);
				stringBuilder2.AppendLine(Loc.T(text, array));
			}
			if (this.prohibitedOwnerTraits.Count > 0)
			{
				StringBuilder stringBuilder3 = stringBuilder;
				string text2 = "UI.Orgs.ProhibitedTraits";
				object[] array2 = new object[1];
				array2[0] = TIUtilities.ConstructTextList(this.prohibitedOwnerTraits.ConvertAll<TIDataTemplate>((TITraitTemplate x) => x), false, false);
				stringBuilder3.AppendLine(Loc.T(text2, array2));
			}
			if (this.requiresNationInterest && this.homeRegion != null)
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.RequiresNation", new object[] { this.homeNation.displayNameWithArticle }));
			}
			bool flag = false;
			TICouncilorState assignedCouncilor = this.assignedCouncilor;
			if (((assignedCouncilor != null) ? assignedCouncilor.faction : null) != viewingFaction && !this.IsEligibleForFaction(viewingFaction))
			{
				if (this.templateName == TIGlobalConfig.globalConfig.alienShockTroopOrgDataName)
				{
					stringBuilder.AppendLine().AppendLine(TIUtilities.RedLine(Loc.T("UI.Orgs.Salamanders", new object[] { viewingFaction.displayNameCapitalized })));
				}
				else if (!this.MeetsIdeologyRequirement(viewingFaction))
				{
					stringBuilder.AppendLine().AppendLine(TIUtilities.RedLine(Loc.T("UI.Orgs.Ideology", new object[] { viewingFaction.displayNameCapitalized })));
				}
				else if (!this.template.allowedOnMarket || this.orgType == OrgType.Faction)
				{
					stringBuilder.AppendLine().AppendLine(TIUtilities.RedLine(Loc.T("UI.Orgs.CantTransfer")));
					flag = true;
				}
				else
				{
					stringBuilder.AppendLine().AppendLine(TIUtilities.RedLine(Loc.T("UI.Orgs.IneligibleFaction", new object[] { viewingFaction.displayNameCapitalized })));
				}
			}
			StringBuilder stringBuilder4 = new StringBuilder(256);
			if (this.missionsGranted.Count > 0)
			{
				stringBuilder4.AppendLine(Loc.T("UI.Orgs.MissionsGranted"));
				foreach (TIMissionTemplate timissionTemplate in this.missionsGranted)
				{
					stringBuilder4.Append("  ").AppendLine(timissionTemplate.displayName);
				}
				stringBuilder.Append(stringBuilder4.ToString());
			}
			if (this.projectGranted != null)
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.ProjectGranted", new object[] { this.projectGranted.displayName }));
			}
			StringBuilder stringBuilder5 = new StringBuilder(256);
			bool flag2 = false;
			if (this.incomeMoney_month != 0f)
			{
				stringBuilder5.Append((this.incomeMoney_month > 0f) ? "+" : "-").Append(TemplateManager.global.moneyInlineSpritePath).Append(Mathf.Abs(this.incomeMoney_month).ToString())
					.Append("  ");
				flag2 = true;
			}
			if (this.incomeInfluence_month != 0f)
			{
				stringBuilder5.Append((this.incomeInfluence_month > 0f) ? "+" : "-").Append(TemplateManager.global.influenceInlineSpritePath).Append(Mathf.Abs(this.incomeInfluence_month).ToString())
					.Append("  ");
				flag2 = true;
			}
			if (this.incomeOps_month != 0f)
			{
				stringBuilder5.Append((this.incomeOps_month > 0f) ? "+" : "-").Append(TemplateManager.global.opsInlineSpritePath).Append(Mathf.Abs(this.incomeOps_month))
					.Append("  ");
				flag2 = true;
			}
			if (this.incomeBoost_month != 0f)
			{
				stringBuilder5.Append((this.incomeBoost_month > 0f) ? "+" : "-").Append(TemplateManager.global.boostInlineSpritePath).Append(Mathf.Abs(this.incomeBoost_month))
					.Append("  ");
				flag2 = true;
			}
			if (this.incomeMissionControl != 0f)
			{
				stringBuilder5.Append((this.incomeMissionControl > 0f) ? "+" : "-").Append(TemplateManager.global.missionControlInlineSpritePath).Append(Mathf.Abs(this.incomeMissionControl))
					.Append("  ");
				flag2 = true;
			}
			if (this.incomeResearch_month != 0f)
			{
				stringBuilder5.Append((this.incomeResearch_month > 0f) ? "+" : "-").Append(TemplateManager.global.researchInlineSpritePath).Append(Mathf.Abs(this.incomeResearch_month))
					.Append("  ");
				flag2 = true;
			}
			if (this.projectCapacityGranted > 0)
			{
				stringBuilder5.Append("+").Append(TemplateManager.global.projectsInlineSpritePath + this.projectCapacityGranted.ToString());
				flag2 = true;
			}
			if (flag2)
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.Income", new object[] { stringBuilder5.ToString() }));
			}
			StringBuilder stringBuilder6 = new StringBuilder();
			bool flag3 = false;
			if (this.persuasion != 0)
			{
				stringBuilder6.Append(this.persuasion.ToString("+0;-#") + " " + TIUtilities.InlineAttributeStr(CouncilorAttribute.Persuasion)).Append("  ");
				flag3 = true;
			}
			if (this.investigation != 0)
			{
				stringBuilder6.Append(this.investigation.ToString("+0;-#") + " " + TIUtilities.InlineAttributeStr(CouncilorAttribute.Investigation)).Append("  ");
				flag3 = true;
			}
			if (this.espionage != 0)
			{
				stringBuilder6.Append(this.espionage.ToString("+0;-#") + " " + TIUtilities.InlineAttributeStr(CouncilorAttribute.Espionage)).Append("  ");
				flag3 = true;
			}
			if (this.command != 0)
			{
				stringBuilder6.Append(this.command.ToString("+0;-#") + " " + TIUtilities.InlineAttributeStr(CouncilorAttribute.Command)).Append("  ");
				flag3 = true;
			}
			if (this.administration != 0)
			{
				stringBuilder6.Append(this.administration.ToString("+0;-#") + " " + TIUtilities.InlineAttributeStr(CouncilorAttribute.Administration)).Append("  ");
				flag3 = true;
			}
			if (this.science != 0)
			{
				stringBuilder6.Append(this.science.ToString("+0;-#") + " " + TIUtilities.InlineAttributeStr(CouncilorAttribute.Science)).Append("  ");
				flag3 = true;
			}
			if (this.security != 0)
			{
				stringBuilder6.Append(this.security.ToString("+0;-#") + " " + TIUtilities.InlineAttributeStr(CouncilorAttribute.Security)).Append("  ");
				flag3 = true;
			}
			if (flag3)
			{
				stringBuilder.Append(stringBuilder6.ToString()).AppendLine();
			}
			StringBuilder stringBuilder7 = new StringBuilder();
			bool flag4 = false;
			if (this.economyBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.economyBonus > 0f) ? "+" : "-").Append(this.economyBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Economy, true));
				flag4 = true;
			}
			if (this.welfareBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.welfareBonus > 0f) ? "+" : "-").Append(this.welfareBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Welfare, true));
				flag4 = true;
			}
			if (this.environmentBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.environmentBonus > 0f) ? "+" : "-").Append(this.environmentBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Environment, true));
				flag4 = true;
			}
			if (this.knowledgeBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.knowledgeBonus > 0f) ? "+" : "-").Append(this.knowledgeBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Knowledge, true));
				flag4 = true;
			}
			if (this.governmentBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.governmentBonus > 0f) ? "+" : "-").Append(this.governmentBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Government, true));
				flag4 = true;
			}
			if (this.oppressionBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.oppressionBonus > 0f) ? "+" : "-").Append(this.oppressionBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Oppression, true));
				flag4 = true;
			}
			if (this.unityBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.unityBonus > 0f) ? "+" : "-").Append(this.unityBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Unity, true));
				flag4 = true;
			}
			if (this.militaryBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.militaryBonus > 0f) ? "+" : "-").Append(this.militaryBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Military, true))
					.AppendLine()
					.Append((this.militaryBonus > 0f) ? "+" : "-")
					.Append(this.militaryBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Military_FoundMilitary, true))
					.AppendLine()
					.Append((this.militaryBonus > 0f) ? "+" : "-")
					.Append(this.militaryBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Military_BuildArmy, true))
					.AppendLine()
					.Append((this.militaryBonus > 0f) ? "+" : "-")
					.Append(this.militaryBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Military_BuildNavy, true));
				if (TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSpaceDefenses))
				{
					stringBuilder7.AppendLine().Append((this.militaryBonus > 0f) ? "+" : "-").Append(this.militaryBonus.ToPercent("P0"))
						.Append(" ")
						.Append(TIUtilities.GetPriorityString(PriorityType.Military_BuildSpaceDefenses, true));
				}
				flag4 = true;
			}
			if (this.spoilsBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.spoilsBonus > 0f) ? "+" : "-").Append(this.spoilsBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Spoils, true));
				flag4 = true;
			}
			if (this.spaceDevBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.spaceDevBonus > 0f) ? "+" : "-").Append(this.spaceDevBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Funding, true));
				flag4 = true;
			}
			if (this.spaceflightBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.spaceflightBonus > 0f) ? "+" : "-").Append(this.spaceflightBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.Civilian_InitiateSpaceflightProgram, true))
					.AppendLine()
					.Append((this.spaceflightBonus > 0f) ? "+" : "-")
					.Append(this.spaceflightBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.LaunchFacilities, true));
				if (TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSTOSquadron))
				{
					stringBuilder7.AppendLine().Append((this.spaceflightBonus > 0f) ? "+" : "-").Append(this.spaceflightBonus.ToPercent("P0"))
						.Append(" ")
						.Append(TIUtilities.GetPriorityString(PriorityType.Military_BuildSTOSquadron, true));
				}
				flag4 = true;
			}
			if (this.MCBonus != 0f)
			{
				stringBuilder7.AppendLine().Append((this.MCBonus > 0f) ? "+" : "-").Append(this.MCBonus.ToPercent("P0"))
					.Append(" ")
					.Append(TIUtilities.GetPriorityString(PriorityType.MissionControl, true));
				flag4 = true;
			}
			if (flag4)
			{
				stringBuilder.AppendLine(stringBuilder7.ToString());
			}
			for (int i = 0; i < this.techBonuses.Length; i++)
			{
				if (this.techBonuses[i].bonus > 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.Orgs.TechBonus", new object[]
					{
						this.techBonuses[i].bonus.ToPercent("P0"),
						TIGenericTechTemplate.GetTechCategoryString(this.techBonuses[i].category)
					}));
				}
			}
			if (this.miningBonus != 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.SpaceMiningBonus", new object[]
				{
					this.miningBonus.ToPercent("P0"),
					TemplateManager.global.pathInlineSpaceMiningIcon
				}));
			}
			if (this.grantsMarked)
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.GrantsMarked", new object[] { TemplateManager.Find<TITraitTemplate>("Marked", false).displayName }));
			}
			if (this.template.allowedOnMarket)
			{
				if (this.innateDefenses != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.Councilor.Orgs.InnateDefenses", new object[] { this.innateDefenses.ToString() }));
				}
			}
			else if (!flag)
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.CantTransfer"));
			}
			if (this.hasCouncilor && this.AllowedOnFactionMarket(this.factionOrbit))
			{
				stringBuilder.AppendLine(Loc.T("UI.Orgs.SalePrice", new object[] { this.GetSalePrice(false).ToString("N0", false, false, null, false, FactionResource.Money) }));
			}
			else if (includeCost && viewingFaction != null)
			{
				if (this.factionOrbit != null && this.factionOrbit.unassignedOrgs.Contains(this))
				{
					stringBuilder.AppendLine(Loc.T("UI.Orgs.EquipCost", new object[] { this.GetTransferCost().ToString("N0", false, false, null, false, FactionResource.Money) }));
					stringBuilder.AppendLine(Loc.T("UI.Orgs.SalePrice", new object[] { this.GetSalePrice(false).ToString("N0", false, false, null, false, FactionResource.Money) }));
				}
				else
				{
					stringBuilder.AppendLine(this.GetPurchaseCost(viewingFaction).GetString("Relevant", true, false, false, 2, false, false, null, false, FactionResource.None));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600352E RID: 13614 RVA: 0x00131CB0 File Offset: 0x0012FEB0
		public string descriptionTruncated()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.incomeMoney_month != 0f)
			{
				stringBuilder.Append((this.incomeMoney_month > 0f) ? "+" : "-").Append(TemplateManager.global.moneyInlineSpritePath).Append(Mathf.Abs(this.incomeMoney_month).ToString())
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.incomeInfluence_month != 0f)
			{
				stringBuilder.Append((this.incomeInfluence_month > 0f) ? "+" : "-").Append(TemplateManager.global.influenceInlineSpritePath).Append(Mathf.Abs(this.incomeInfluence_month).ToString())
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.incomeOps_month != 0f)
			{
				stringBuilder.Append((this.incomeOps_month > 0f) ? "+" : "-").Append(TemplateManager.global.opsInlineSpritePath).Append(Mathf.Abs(this.incomeOps_month).ToString())
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.incomeBoost_month != 0f)
			{
				stringBuilder.Append((this.incomeBoost_month > 0f) ? "+" : "-").Append(TemplateManager.global.boostInlineSpritePath).Append(Mathf.Abs(this.incomeBoost_month).ToString())
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.incomeMissionControl != 0f)
			{
				stringBuilder.Append((this.incomeMissionControl > 0f) ? "+" : "-").Append(TemplateManager.global.missionControlInlineSpritePath).Append(Mathf.Abs(this.incomeMissionControl).ToString())
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.incomeResearch_month > 0f)
			{
				stringBuilder.Append((this.incomeResearch_month > 0f) ? "+" : "-").Append(TemplateManager.global.researchInlineSpritePath).Append(Mathf.Abs(this.incomeResearch_month).ToString())
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.projectCapacityGranted > 0)
			{
				stringBuilder.Append("+").Append(TemplateManager.global.projectsInlineSpritePath + this.projectCapacityGranted.ToString()).Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.persuasion > 0)
			{
				stringBuilder.Append("<nobr>").Append(this.persuasion.ToString("+0;-#")).Append(" ")
					.Append(TIUtilities.InlineAttributeStr(CouncilorAttribute.Persuasion))
					.Append("</nobr>")
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.investigation > 0)
			{
				stringBuilder.Append("<nobr>").Append(this.investigation.ToString("+0;-#")).Append(" ")
					.Append(TIUtilities.InlineAttributeStr(CouncilorAttribute.Investigation))
					.Append("</nobr>")
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.espionage > 0)
			{
				stringBuilder.Append("<nobr>").Append(this.espionage.ToString("+0;-#")).Append(" ")
					.Append(TIUtilities.InlineAttributeStr(CouncilorAttribute.Espionage))
					.Append("</nobr>")
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.command > 0)
			{
				stringBuilder.Append("<nobr>").Append(this.command.ToString("+0;-#")).Append(" ")
					.Append(TIUtilities.InlineAttributeStr(CouncilorAttribute.Command))
					.Append("</nobr>")
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.administration > 0)
			{
				stringBuilder.Append("<nobr>").Append(this.administration.ToString("+0;-#")).Append(" ")
					.Append(TIUtilities.InlineAttributeStr(CouncilorAttribute.Administration))
					.Append("</nobr>")
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.science > 0)
			{
				stringBuilder.Append("<nobr>").Append(this.science.ToString("+0;-#")).Append(" ")
					.Append(TIUtilities.InlineAttributeStr(CouncilorAttribute.Science))
					.Append("</nobr>")
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.security > 0)
			{
				stringBuilder.Append("<nobr>").Append(this.security.ToString("+0;-#")).Append(" ")
					.Append(TIUtilities.InlineAttributeStr(CouncilorAttribute.Security))
					.Append("</nobr>")
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			for (int i = 0; i < this.techBonuses.Length; i++)
			{
				if (this.techBonuses[i].bonus != 0f)
				{
					stringBuilder.Append((this.techBonuses[i].bonus > 0f) ? "+" : "-").Append(this.techBonuses[i].bonus.ToPercent("P0") + TIGenericTechTemplate.categoryInlineSprite(this.techBonuses[i].category)).Append(Loc.T("UI.Global.SerialDividerWithSpace"));
				}
			}
			if (this.economyBonus != 0f)
			{
				stringBuilder.Append((this.economyBonus > 0f) ? "+" : "-").Append(this.economyBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Economy))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.welfareBonus != 0f)
			{
				stringBuilder.Append((this.welfareBonus > 0f) ? "+" : "-").Append(this.welfareBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Welfare))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.environmentBonus != 0f)
			{
				stringBuilder.Append((this.environmentBonus > 0f) ? "+" : "-").Append(this.environmentBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Environment))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.knowledgeBonus != 0f)
			{
				stringBuilder.Append((this.knowledgeBonus > 0f) ? "+" : "-").Append(this.knowledgeBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Knowledge))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.governmentBonus != 0f)
			{
				stringBuilder.Append((this.governmentBonus > 0f) ? "+" : "-").Append(this.governmentBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Government))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.unityBonus != 0f)
			{
				stringBuilder.Append((this.unityBonus > 0f) ? "+" : "-").Append(this.unityBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Unity))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.oppressionBonus != 0f)
			{
				stringBuilder.Append((this.oppressionBonus > 0f) ? "+" : "-").Append(this.oppressionBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Oppression))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.spoilsBonus != 0f)
			{
				stringBuilder.Append((this.spoilsBonus > 0f) ? "+" : "-").Append(this.spoilsBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Spoils))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.militaryBonus > 0f)
			{
				stringBuilder.Append((this.militaryBonus > 0f) ? "+" : "-").Append(this.militaryBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Military));
			}
			if (this.spaceDevBonus > 0f)
			{
				stringBuilder.Append((this.spaceDevBonus > 0f) ? "+" : "-").Append(this.spaceDevBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.Funding));
			}
			if (this.spaceflightBonus > 0f)
			{
				stringBuilder.Append((this.spaceflightBonus > 0f) ? "+" : "-").Append(this.spaceflightBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.LaunchFacilities));
			}
			if (this.MCBonus > 0f)
			{
				stringBuilder.Append((this.MCBonus > 0f) ? "+" : "-").Append(this.MCBonus.ToPercent("P0")).Append(TINationState.GetInlinePriorityIcon(PriorityType.MissionControl))
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.miningBonus > 0f)
			{
				stringBuilder.Append((this.miningBonus > 0f) ? "+" : "-").Append(this.miningBonus.ToPercent("P0")).Append(TemplateManager.global.pathInlineSpaceMiningIcon)
					.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
			if (this.grantsMarked)
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.warningInlineSpritePath);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x0600352F RID: 13615 RVA: 0x0013270B File Offset: 0x0013090B
		private float innateDefenses
		{
			get
			{
				return (float)this.tier * TemplateManager.global.TIMissionModifier_OrgDefenses + (float)this.administration + this.takeoverDefense;
			}
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x00132730 File Offset: 0x00130930
		public float GetMonthlyIncome(FactionResource resource)
		{
			switch (resource)
			{
			case FactionResource.Money:
				return this.incomeMoney_month;
			case FactionResource.Influence:
				return this.incomeInfluence_month;
			case FactionResource.Operations:
				return this.incomeOps_month;
			case FactionResource.Research:
				return this.incomeResearch_month;
			case FactionResource.Projects:
				return (float)this.projectCapacityGranted;
			case FactionResource.Boost:
				return this.incomeBoost_month;
			case FactionResource.MissionControl:
				return this.incomeMissionControl;
			default:
				return 0f;
			}
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x0013279A File Offset: 0x0013099A
		public float GetDailyIncome(FactionResource resource)
		{
			return this.GetMonthlyIncome(resource) / 30.436874f;
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x001327E0 File Offset: 0x001309E0
		[CompilerGenerated]
		internal static void <QuickDescription>g__AddIcon|169_0(string path, ref TIOrgState.<>c__DisplayClass169_0 A_1)
		{
			A_1.sb.Append(path);
			A_1.iconsAdded++;
			if (A_1.insertSpaces && A_1.iconsAdded % 7 == 0)
			{
				A_1.sb.Append(" ");
			}
		}

		// Token: 0x0400235D RID: 9053
		public const int minTier = 1;

		// Token: 0x0400235E RID: 9054
		public const int maxTier = 3;

		// Token: 0x0400235F RID: 9055
		public int tier;

		// Token: 0x04002360 RID: 9056
		public float takeoverDefense;

		// Token: 0x04002364 RID: 9060
		public float costMoney;

		// Token: 0x04002365 RID: 9061
		public float costInfluence;

		// Token: 0x04002366 RID: 9062
		public float costOps;

		// Token: 0x04002367 RID: 9063
		public float costBoost;

		// Token: 0x04002368 RID: 9064
		public float incomeMoney_month;

		// Token: 0x04002369 RID: 9065
		public float incomeInfluence_month;

		// Token: 0x0400236A RID: 9066
		public float incomeOps_month;

		// Token: 0x0400236B RID: 9067
		public float incomeBoost_month;

		// Token: 0x0400236C RID: 9068
		public float incomeMissionControl;

		// Token: 0x0400236D RID: 9069
		public float incomeResearch_month;

		// Token: 0x0400236E RID: 9070
		public int projectCapacityGranted;

		// Token: 0x0400236F RID: 9071
		public int persuasion;

		// Token: 0x04002370 RID: 9072
		public int command;

		// Token: 0x04002371 RID: 9073
		public int investigation;

		// Token: 0x04002372 RID: 9074
		public int espionage;

		// Token: 0x04002373 RID: 9075
		public int administration;

		// Token: 0x04002374 RID: 9076
		public int science;

		// Token: 0x04002375 RID: 9077
		public int security;

		// Token: 0x04002376 RID: 9078
		public float economyBonus;

		// Token: 0x04002377 RID: 9079
		public float welfareBonus;

		// Token: 0x04002378 RID: 9080
		public float environmentBonus;

		// Token: 0x04002379 RID: 9081
		public float knowledgeBonus;

		// Token: 0x0400237A RID: 9082
		public float governmentBonus;

		// Token: 0x0400237B RID: 9083
		public float unityBonus;

		// Token: 0x0400237C RID: 9084
		public float militaryBonus;

		// Token: 0x0400237D RID: 9085
		public float oppressionBonus;

		// Token: 0x0400237E RID: 9086
		public float spoilsBonus;

		// Token: 0x0400237F RID: 9087
		public float spaceDevBonus;

		// Token: 0x04002380 RID: 9088
		public float spaceflightBonus;

		// Token: 0x04002381 RID: 9089
		public float MCBonus;

		// Token: 0x04002382 RID: 9090
		public float miningBonus;

		// Token: 0x04002383 RID: 9091
		public float XPModifier;

		// Token: 0x04002387 RID: 9095
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x04002388 RID: 9096
		[fsIgnore]
		public List<TIMissionTemplate> missionsGranted;

		// Token: 0x0400238A RID: 9098
		private List<FactionIdeology> affinities;

		// Token: 0x0400238B RID: 9099
		private List<FactionIdeology> restrictedIdeologies;

		// Token: 0x0400238F RID: 9103
		private Sprite _icon;

		// Token: 0x04002390 RID: 9104
		public static readonly FactionResource[] orgNegativeResources = new FactionResource[]
		{
			FactionResource.Money,
			FactionResource.Influence,
			FactionResource.Operations,
			FactionResource.Boost,
			FactionResource.MissionControl
		};

		// Token: 0x04002391 RID: 9105
		private bool killMe;
	}
}
