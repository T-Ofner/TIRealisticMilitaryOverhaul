using System;
using System.Collections.Generic;
using System.Linq;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000777 RID: 1911
	public class TIGlobalValuesState : TIGameState
	{
		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06003B70 RID: 15216 RVA: 0x00165CE6 File Offset: 0x00163EE6
		// (set) Token: 0x06003B71 RID: 15217 RVA: 0x00165CEE File Offset: 0x00163EEE
		public float earthAtmosphericCO2_ppm { get; private set; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06003B72 RID: 15218 RVA: 0x00165CF7 File Offset: 0x00163EF7
		// (set) Token: 0x06003B73 RID: 15219 RVA: 0x00165CFF File Offset: 0x00163EFF
		public float earthAtmosphericCH4_ppm { get; private set; }

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06003B74 RID: 15220 RVA: 0x00165D08 File Offset: 0x00163F08
		// (set) Token: 0x06003B75 RID: 15221 RVA: 0x00165D10 File Offset: 0x00163F10
		public float earthAtmosphericN2O_ppm { get; private set; }

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06003B76 RID: 15222 RVA: 0x00165D19 File Offset: 0x00163F19
		// (set) Token: 0x06003B77 RID: 15223 RVA: 0x00165D21 File Offset: 0x00163F21
		public float stratosphericAerosols_ppm { get; private set; }

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06003B78 RID: 15224 RVA: 0x00165D2A File Offset: 0x00163F2A
		// (set) Token: 0x06003B79 RID: 15225 RVA: 0x00165D32 File Offset: 0x00163F32
		public float globalSeaLevelAnomaly_cm { get; private set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06003B7A RID: 15226 RVA: 0x00165D3B File Offset: 0x00163F3B
		// (set) Token: 0x06003B7B RID: 15227 RVA: 0x00165D43 File Offset: 0x00163F43
		public float initialSustainabilityMin { get; private set; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06003B7C RID: 15228 RVA: 0x00165D4C File Offset: 0x00163F4C
		// (set) Token: 0x06003B7D RID: 15229 RVA: 0x00165D54 File Offset: 0x00163F54
		[fsIgnore]
		public float sustainabilityHelperModifier { get; private set; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06003B7E RID: 15230 RVA: 0x00165D5D File Offset: 0x00163F5D
		// (set) Token: 0x06003B7F RID: 15231 RVA: 0x00165D65 File Offset: 0x00163F65
		public int nuclearStrikes { get; private set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06003B80 RID: 15232 RVA: 0x00165D6E File Offset: 0x00163F6E
		// (set) Token: 0x06003B81 RID: 15233 RVA: 0x00165D76 File Offset: 0x00163F76
		public int looseNukes { get; private set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06003B82 RID: 15234 RVA: 0x00165D7F File Offset: 0x00163F7F
		// (set) Token: 0x06003B83 RID: 15235 RVA: 0x00165D87 File Offset: 0x00163F87
		public int difficulty { get; private set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06003B84 RID: 15236 RVA: 0x00165D90 File Offset: 0x00163F90
		// (set) Token: 0x06003B85 RID: 15237 RVA: 0x00165D98 File Offset: 0x00163F98
		public float bestGlobalHumanMiltech { get; private set; }

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06003B86 RID: 15238 RVA: 0x00165DA1 File Offset: 0x00163FA1
		// (set) Token: 0x06003B87 RID: 15239 RVA: 0x00165DA9 File Offset: 0x00163FA9
		public int controlPointMaintenanceFreebies { get; private set; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06003B88 RID: 15240 RVA: 0x00165DB2 File Offset: 0x00163FB2
		public static bool usingCustomizations
		{
			get
			{
				return TIGlobalValuesState.GlobalValues.scenarioCustomizations.usingCustomizations;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06003B89 RID: 15241 RVA: 0x00165DC3 File Offset: 0x00163FC3
		public static ScenarioCustomizations Customizations
		{
			get
			{
				TIGlobalValuesState globalValues = TIGlobalValuesState.GlobalValues;
				return ((globalValues != null) ? globalValues.scenarioCustomizations : null) ?? GameControl.control.scenarioCustomizationsStartup;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x00165DE4 File Offset: 0x00163FE4
		// (set) Token: 0x06003B8B RID: 15243 RVA: 0x00165DEC File Offset: 0x00163FEC
		public string campaignStartVersion { get; private set; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06003B8C RID: 15244 RVA: 0x00165DF5 File Offset: 0x00163FF5
		// (set) Token: 0x06003B8D RID: 15245 RVA: 0x00165DFD File Offset: 0x00163FFD
		public string latestSaveVersion { get; private set; }

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06003B8E RID: 15246 RVA: 0x00165E06 File Offset: 0x00164006
		// (set) Token: 0x06003B8F RID: 15247 RVA: 0x00165E0E File Offset: 0x0016400E
		public TIDateTime realWorldCampaignStart { get; private set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06003B90 RID: 15248 RVA: 0x00165E17 File Offset: 0x00164017
		// (set) Token: 0x06003B91 RID: 15249 RVA: 0x00165E36 File Offset: 0x00164036
		public static float BaselineUnnormalizedSpaceCombatValue
		{
			get
			{
				if (TIGlobalValuesState.GlobalValues != null)
				{
					return TIGlobalValuesState.GlobalValues.baselineUnnormalizedSpaceCombatValue;
				}
				return TIGlobalValuesState.baselineUnnormalizedSpaceCombatValue_Static;
			}
			set
			{
				if (TIGlobalValuesState.GlobalValues != null)
				{
					TIGlobalValuesState.GlobalValues.baselineUnnormalizedSpaceCombatValue = value;
					return;
				}
				TIGlobalValuesState.baselineUnnormalizedSpaceCombatValue_Static = value;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06003B92 RID: 15250 RVA: 0x00165E57 File Offset: 0x00164057
		// (set) Token: 0x06003B93 RID: 15251 RVA: 0x00165E5F File Offset: 0x0016405F
		[fsIgnore]
		public float averageRegionPopulation { get; private set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06003B94 RID: 15252 RVA: 0x00165E68 File Offset: 0x00164068
		// (set) Token: 0x06003B95 RID: 15253 RVA: 0x00165E70 File Offset: 0x00164070
		[fsIgnore]
		public float medianRegionArea_km2 { get; private set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06003B96 RID: 15254 RVA: 0x00165E79 File Offset: 0x00164079
		// (set) Token: 0x06003B97 RID: 15255 RVA: 0x00165E81 File Offset: 0x00164081
		public Dictionary<FactionResource, float> maxGlobalExpectedHabSiteProduction_day { get; private set; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06003B98 RID: 15256 RVA: 0x00165E8A File Offset: 0x0016408A
		// (set) Token: 0x06003B99 RID: 15257 RVA: 0x00165E92 File Offset: 0x00164092
		[fsIgnore]
		public float maxSolar { get; private set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06003B9A RID: 15258 RVA: 0x00165E9B File Offset: 0x0016409B
		public static double globalGDP
		{
			get
			{
				return GameStateManager.AllExtantNations().Sum<TINationState>((TINationState nationState) => nationState.GDP);
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06003B9B RID: 15259 RVA: 0x00165EC6 File Offset: 0x001640C6
		public static TIGlobalValuesState GlobalValues
		{
			get
			{
				return GameStateManager.GlobalValues();
			}
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x00165ECD File Offset: 0x001640CD
		public override bool Initialize()
		{
			if (this.interstateWars == null)
			{
				this.interstateWars = new List<TIWarState>();
			}
			if (this.scenarioCustomizations == null)
			{
				this.scenarioCustomizations = GameControl.control.scenarioCustomizationsStartup.Clone();
			}
			return base.Initialize();
		}

		// Token: 0x06003B9D RID: 15261 RVA: 0x00165F05 File Offset: 0x00164105
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			this.SaveStartSettings();
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x00165F10 File Offset: 0x00164110
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.timeState = GameStateManager.Time();
			if (this.scenarioCustomizations == null)
			{
				this.scenarioCustomizations = new ScenarioCustomizations
				{
					usingCustomizations = false
				};
			}
			if (this.removedNarrativeEvents == null)
			{
				this.removedNarrativeEvents = new List<string>();
			}
			if (!this.gameStateSubjectCreated)
			{
				this.campaignStartVersion = Application.version;
				this.realWorldCampaignStart = new TIDateTime(DateTime.Now);
				this.moddingActive = TIPlayerProfileManager.useMods;
				this.moddingUsedAnytime = TIPlayerProfileManager.useMods;
				this.resourceMarketValues = new Dictionary<FactionResource, float>
				{
					{
						FactionResource.Water,
						TemplateManager.global.initialWaterValue
					},
					{
						FactionResource.Volatiles,
						TemplateManager.global.initialVolatilesValue
					},
					{
						FactionResource.Metals,
						TemplateManager.global.initialMetalsValue
					},
					{
						FactionResource.NobleMetals,
						TemplateManager.global.initialNobleMetalsValue
					},
					{
						FactionResource.Fissiles,
						TemplateManager.global.initialFissilesValue
					},
					{
						FactionResource.Antimatter,
						TemplateManager.global.initialAntimatterValue
					},
					{
						FactionResource.Exotics,
						TemplateManager.global.initialExoticsValue
					}
				};
				this.inactiveNarrativeEvents = new List<string>();
				this.narrativeEvents = new Dictionary<string, float>();
				this.narrativeEventsOnCooldown_months = new Dictionary<string, float>();
				this.triggeredOncePerTargetEvents = new Dictionary<string, List<TIFactionState>>();
				this.priorNarrativeEventData = new Dictionary<string, List<PriorNarrativeEventData>>();
				foreach (TINarrativeEventTemplate tinarrativeEventTemplate in TemplateManager.IterateByClass<TINarrativeEventTemplate>(true))
				{
					if (!tinarrativeEventTemplate.reqEventUnlock)
					{
						this.inactiveNarrativeEvents.Add(tinarrativeEventTemplate.dataName);
					}
					if (tinarrativeEventTemplate.repeatable == RepeatableStatus.OncePerFaction)
					{
						this.triggeredOncePerTargetEvents.Add(tinarrativeEventTemplate.dataName, new List<TIFactionState>());
					}
				}
				TIStartTimeTemplate tistartTimeTemplate = this.timeState.GetMyTemplate() as TIStartTimeTemplate;
				this.earthAtmosphericCO2_ppm = tistartTimeTemplate.initialAtmosphericCO2_ppm;
				this.earthAtmosphericCH4_ppm = tistartTimeTemplate.initialAtmosphericCH4_ppm;
				this.earthAtmosphericN2O_ppm = tistartTimeTemplate.initialAtmosphericN2O_ppm;
				this.stratosphericAerosols_ppm = tistartTimeTemplate.initialStratosphericAerosols_ppm;
				this.globalSeaLevelAnomaly_cm = tistartTimeTemplate.initialGlobalSeaLevelAnomaly_cm;
				float num = GameStateManager.AllHumanNations().Min<TINationState>((TINationState x) => x.template.greenEconomy);
				this.initialSustainabilityMin = Mathf.Max(num * 0.95f, 1f / (1f / num + 0.05f));
				if (this.globalSeaLevelAnomaly_cm >= 61f)
				{
					this.globalSeaLevelRise1Triggered = true;
					if (this.globalSeaLevelAnomaly_cm >= 305f)
					{
						this.globalSeaLevelRise2Triggered = true;
					}
				}
				this.looseNukes = tistartTimeTemplate.initialLooseNukes.GetValueOrDefault();
				if (this.scenarioCustomizations.usingCustomizations)
				{
					this.controlPointMaintenanceFreebies = this.scenarioCustomizations.controlPointMaintenanceFreebieBonus;
					if (this.scenarioCustomizations.customFactionStartingNationGroup.Count > 0)
					{
						IEnumerable<TINationTemplate> enumerable = from x in GameStateManager.AllNations()
							select x.template;
						int num2 = 0;
						int i = 1;
						for (;;)
						{
							if (i >= enumerable.Max<TINationTemplate>((TINationTemplate x) => x.group) + 1)
							{
								break;
							}
							int num3 = (int)(from o in GameStateManager.AllExtantNations()
								where o.template.@group == i
								select o).Sum<TINationState>((TINationState o) => o.ControlPointMaintenanceCost * (float)o.numControlPoints);
							if (num3 > num2)
							{
								num2 = num3;
							}
							int j = i;
							i = j + 1;
						}
						this.controlPointMaintenanceFreebies += num2;
					}
				}
				else
				{
					this.controlPointMaintenanceFreebies = TemplateManager.global.controlPointMaintenanceFreebies;
					if (GameStateManager.AllHumanFactions().Length < 7)
					{
						this.controlPointMaintenanceFreebies += (7 - GameStateManager.AllHumanFactions().Length) * TemplateManager.global.controlPointBonusMaintenanceFreebiesPerRemovedFaction;
					}
				}
				this.bestGlobalHumanMiltech = GameStateManager.AllHumanNations().Max<TINationState>((TINationState x) => x.militaryTechLevel);
			}
			else
			{
				base.DeArchiveState();
				this.moddingActive = TIPlayerProfileManager.useMods;
				foreach (TINarrativeEventTemplate tinarrativeEventTemplate2 in TemplateManager.IterateByClass<TINarrativeEventTemplate>(true))
				{
					if (tinarrativeEventTemplate2.repeatable == RepeatableStatus.OncePerFaction && !this.triggeredOncePerTargetEvents.ContainsKey(tinarrativeEventTemplate2.dataName))
					{
						this.triggeredOncePerTargetEvents.Add(tinarrativeEventTemplate2.dataName, new List<TIFactionState>());
					}
				}
				foreach (string text in this.narrativeEvents.Keys.ToList<string>())
				{
					if (this.NarrativeEventTemplate(text) == null)
					{
						this.narrativeEvents.Remove(text);
					}
				}
				foreach (string text2 in this.narrativeEventsOnCooldown_months.Keys.ToList<string>())
				{
					if (this.NarrativeEventTemplate(text2) == null)
					{
						this.narrativeEventsOnCooldown_months.Remove(text2);
					}
				}
				foreach (string text3 in this.narrativeEventsTargetSpecificCooldowns.Keys.ToList<string>())
				{
					if (this.NarrativeEventTemplate(text3) == null)
					{
						this.narrativeEventsTargetSpecificCooldowns.Remove(text3);
					}
				}
				foreach (string text4 in this.triggeredOncePerTargetEvents.Keys.ToList<string>())
				{
					if (this.NarrativeEventTemplate(text4) == null)
					{
						this.triggeredOncePerTargetEvents.Remove(text4);
					}
				}
				foreach (string text5 in this.priorNarrativeEventData.Keys.ToList<string>())
				{
					if (this.NarrativeEventTemplate(text5) == null)
					{
						this.priorNarrativeEventData.Remove(text5);
					}
				}
				if (this.latestSaveVersion == "0.4.1" || this.latestSaveVersion == "0.4.2" || this.latestSaveVersion == "0.4.3" || this.latestSaveVersion == "0.4.4")
				{
					foreach (string text6 in GameStateManager.GlobalResearch().FinishedTechDataNames)
					{
						foreach (TIEffectTemplate tieffectTemplate in TemplateManager.Find<TITechTemplate>(text6, false).Effects)
						{
							if (tieffectTemplate.contexts.Contains(Context.MCFreeSpaceMineNetwork))
							{
								TIEffectsState.AddEffect(tieffectTemplate, GameControl.control.activePlayer, null, null, "");
								break;
							}
						}
					}
				}
				foreach (TIProjectTemplate tiprojectTemplate in TemplateManager.IterateByClass<TIProjectTemplate>(true))
				{
					List<TIBilateralTemplate> associatedBilaterals = tiprojectTemplate.associatedBilaterals;
					List<TIBilateralTemplate> associatedClaims = tiprojectTemplate.associatedClaims;
				}
				if (this.latestSaveVersion == "0.4.90a")
				{
					TIGlobalValuesState.Customizations.cinematicCombatRealismDV = true;
					TIGlobalValuesState.Customizations.cinematicCombatRealismScale = true;
				}
			}
			if (this.altWeightConditionTriggered == null)
			{
				this.altWeightConditionTriggered = new List<string>();
			}
			if (this.pendingNarrativeEvents == null)
			{
				this.pendingNarrativeEvents = new List<PendingNarrativeEvent>();
			}
			if (this.triggeredOncePerCampaignEvents == null)
			{
				this.triggeredOncePerCampaignEvents = new List<string>();
			}
			if (this.currentNuclearExchanges == null)
			{
				this.currentNuclearExchanges = new List<NuclearExchange>();
			}
			if (this.narrativeEventsTargetSpecificCooldowns == null)
			{
				this.narrativeEventsTargetSpecificCooldowns = new Dictionary<string, List<EventStateCooldownData>>();
			}
			if (this.globalMilestones == null)
			{
				this.globalMilestones = new Dictionary<GlobalMilestone, TIFactionState>();
			}
			float num4 = -1f * TemplateManager.IterateByClass<TITechTemplate>(false).SelectMany<TITechTemplate, TIEffectTemplate>((TITechTemplate x) => x.Effects.Where<TIEffectTemplate>((TIEffectTemplate x) => x.contexts.Contains(Context.Environment_BestSustainabilityValue))).Sum<TIEffectTemplate>((TIEffectTemplate x) => x.value);
			float num5 = GameStateManager.AllHumanNations().Min<TINationState>((TINationState x) => x.template.greenEconomy);
			if (num4 > num5)
			{
				this.sustainabilityHelperModifier = num5 / num4;
			}
			else
			{
				this.sustainabilityHelperModifier = 1f;
			}
			if (this.CO2SourcesRecord_ppm == null)
			{
				GHGSources[] array = (GHGSources[])Enum.GetValues(typeof(GHGSources));
				this.CO2SourcesRecord_ppm = array.ToDictionary<GHGSources, GHGSources, double>((GHGSources x) => x, (GHGSources x) => 0.0);
				this.CH4SourcesRecord_ppm = array.ToDictionary<GHGSources, GHGSources, double>((GHGSources x) => x, (GHGSources x) => 0.0);
				this.N2OSourcesRecord_ppm = array.ToDictionary<GHGSources, GHGSources, double>((GHGSources x) => x, (GHGSources x) => 0.0);
			}
			this.ideologyTemplateLookup = GameStateManager.ActiveIdeologies().ToDictionary<TIFactionIdeologyTemplate, FactionIdeology, TIFactionIdeologyTemplate>((TIFactionIdeologyTemplate x) => x.ideology, (TIFactionIdeologyTemplate x) => x);
			this.latestSaveVersion = Application.version;
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.promptQueue = GameStateManager.FindGameState<TIPromptQueueState>();
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.TriggerNarrativeEvent), "NarrativeEvent", null, true, false);
			this.SetIdeologyDistanceGrid();
			this.medianRegionArea_km2 = Utilities.Median(from x in GameStateManager.AllRegions()
				select x.area_km2, false);
			this.averageRegionPopulation = GameStateManager.AllRegions().Average<TIRegionState>((TIRegionState x) => x.template.population_Millions);
			if (this.maxGlobalExpectedHabSiteProduction_day == null)
			{
				this.maxGlobalExpectedHabSiteProduction_day = new Dictionary<FactionResource, float>();
				using (HashSet<FactionResource>.Enumerator enumerator5 = TIResourcesCost.basicSpaceResources.GetEnumerator())
				{
					while (enumerator5.MoveNext())
					{
						FactionResource resource = enumerator5.Current;
						this.maxGlobalExpectedHabSiteProduction_day.Add(resource, GameStateManager.IterateByClass<TIHabSiteState>(false).Max<TIHabSiteState>((TIHabSiteState x) => x.GetHabSiteExpectedProductivity_day(resource)));
					}
				}
			}
			this.councilorAppearanceTemplatesInUse = (from x in GameStateManager.IterateByClass<TICouncilorState>(false)
				where !x.archived && x.appearanceTemplate != null
				select x.appearanceTemplateName).ToList<string>();
			this.SuezRegion = GameStateManager.AllRegions().FirstOrDefault<TIRegionState>((TIRegionState x) => x.mapRegionTemplateName == TemplateManager.global.SuezCanalRegion);
			this.PanamaRegion = GameStateManager.AllRegions().FirstOrDefault<TIRegionState>((TIRegionState x) => x.mapRegionTemplateName == TemplateManager.global.PanamaCanalRegion);
			this.TurkishStraitRegion = GameStateManager.AllRegions().FirstOrDefault<TIRegionState>((TIRegionState x) => x.mapRegionTemplateName == TemplateManager.global.TurkishStraitsRegion);
			Log.Info("Campaign Start Version: " + this.campaignStartVersion + " Current Version: " + Application.version, Array.Empty<object>());
		}

		// Token: 0x06003B9F RID: 15263 RVA: 0x00166B80 File Offset: 0x00164D80
		public override void PostCanvasManagerCreateInit_3()
		{
			float num = GameStateManager.IterateByClass<TIOrbitState>(false).ToList<TIOrbitState>().Max<TIOrbitState>((TIOrbitState x) => x.solarMultiplier);
			float num2 = GameStateManager.IterateByClass<TISpaceBodyState>(false).ToList<TISpaceBodyState>().Max<TISpaceBodyState>((TISpaceBodyState x) => x.solarMultiplier);
			float num3 = GameStateManager.IterateByClass<TIHabSiteState>(false).ToList<TIHabSiteState>().Max<TIHabSiteState>((TIHabSiteState x) => x.solarMultiplier);
			this.maxSolar = Mathf.Max(new float[] { num, num2, num3 });
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x00166C3A File Offset: 0x00164E3A
		public override void PostVisualizerCreationInit_7()
		{
			this.gameStateSubjectCreated = true;
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x00166C44 File Offset: 0x00164E44
		public void SetIdeologyDistanceGrid()
		{
			foreach (FactionIdeology factionIdeology in (from x in GameStateManager.ActiveIdeologies()
				select x.ideology).ToList<FactionIdeology>())
			{
				this.ideologyDistanceGrid.Add(factionIdeology, new Dictionary<FactionIdeology, float>());
				foreach (FactionIdeology factionIdeology2 in (from x in GameStateManager.ActiveIdeologies()
					select x.ideology).ToList<FactionIdeology>())
				{
					this.ideologyDistanceGrid[factionIdeology].Add(factionIdeology2, TINationState.GetIdeologicalDistance(TIFactionIdeologyTemplate.GetIdeologyTemplate(factionIdeology).ideologyCoordinates, TIFactionIdeologyTemplate.GetIdeologyTemplate(factionIdeology2).ideologyCoordinates));
				}
			}
			float num = -1f;
			TIFactionIdeologyTemplate tifactionIdeologyTemplate = GameStateManager.AllHumanFactions().MinBy<TIFactionState, float>((TIFactionState x) => x.ideology.ideologyCoordinates.x).ideology;
			TIFactionIdeologyTemplate tifactionIdeologyTemplate2 = GameStateManager.AllHumanFactions().MaxBy<TIFactionState, float>((TIFactionState x) => x.ideology.ideologyCoordinates.x).ideology;
			foreach (TIFactionIdeologyTemplate tifactionIdeologyTemplate3 in GameStateManager.ActiveHumanIdeologies())
			{
				foreach (TIFactionIdeologyTemplate tifactionIdeologyTemplate4 in GameStateManager.ActiveHumanIdeologies())
				{
					float num2 = this.ideologyDistanceGrid[tifactionIdeologyTemplate3.ideology][tifactionIdeologyTemplate4.ideology];
					if (num2 > num)
					{
						tifactionIdeologyTemplate = tifactionIdeologyTemplate3;
						tifactionIdeologyTemplate2 = tifactionIdeologyTemplate4;
						num = num2;
					}
				}
			}
			Vector3 vector = new Vector3
			{
				x = (tifactionIdeologyTemplate.ideologyCoordinates.x + tifactionIdeologyTemplate2.ideologyCoordinates.x) / 2f,
				y = (tifactionIdeologyTemplate.ideologyCoordinates.y + tifactionIdeologyTemplate2.ideologyCoordinates.y) / 2f,
				z = (tifactionIdeologyTemplate.ideologyCoordinates.z + tifactionIdeologyTemplate2.ideologyCoordinates.z) / 2f
			};
			float num3 = 0f;
			num3 += (tifactionIdeologyTemplate.ideologyCoordinates - vector).sqrMagnitude * 0.5f;
			num3 += (tifactionIdeologyTemplate2.ideologyCoordinates - vector).sqrMagnitude * 0.5f;
			this.worstCasePublicOpinionDispersal = Mathf.Sqrt(num3);
		}

		// Token: 0x06003BA2 RID: 15266 RVA: 0x00166F40 File Offset: 0x00165140
		public void ModifyMarketValuesForResourceSale(Dictionary<FactionResource, int> resourcesSold)
		{
			foreach (FactionResource factionResource in resourcesSold.Keys)
			{
				this.resourceMarketValues[factionResource] = Mathf.Max(0.001f, this.resourceMarketValues[factionResource] * (1f - TIUtilities.RandomRange(1E-06f, 2E-06f) * (float)resourcesSold[factionResource]));
			}
		}

		// Token: 0x06003BA3 RID: 15267 RVA: 0x00166FD0 File Offset: 0x001651D0
		public void ModifyMarketValuesForEconomyPriority()
		{
			Dictionary<FactionResource, float> dictionary = this.resourceMarketValues;
			dictionary[FactionResource.Metals] = dictionary[FactionResource.Metals] * (1f + TIUtilities.RandomRange(1E-05f, 2E-05f));
			dictionary = this.resourceMarketValues;
			dictionary[FactionResource.NobleMetals] = dictionary[FactionResource.NobleMetals] * (1f + TIUtilities.RandomRange(5E-06f, 1E-05f));
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x00167038 File Offset: 0x00165238
		public void ModifyMarketValuesForArmyPriority()
		{
			Dictionary<FactionResource, float> dictionary = this.resourceMarketValues;
			dictionary[FactionResource.Metals] = dictionary[FactionResource.Metals] * (1f + TIUtilities.RandomRange(0.0001f, 0.0002f));
			dictionary = this.resourceMarketValues;
			dictionary[FactionResource.NobleMetals] = dictionary[FactionResource.NobleMetals] * (1f + TIUtilities.RandomRange(5E-05f, 0.0001f));
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x001670A0 File Offset: 0x001652A0
		public void ModifyMarketValuesForMilitaryPriority()
		{
			Dictionary<FactionResource, float> dictionary = this.resourceMarketValues;
			dictionary[FactionResource.Metals] = dictionary[FactionResource.Metals] * (1f + TIUtilities.RandomRange(1E-05f, 2E-05f));
			dictionary = this.resourceMarketValues;
			dictionary[FactionResource.NobleMetals] = dictionary[FactionResource.NobleMetals] * (1f + TIUtilities.RandomRange(5E-06f, 1E-05f));
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x00167108 File Offset: 0x00165308
		public void ModifyMarketValuesForNuclearWeaponsPriority()
		{
			Dictionary<FactionResource, float> dictionary = this.resourceMarketValues;
			dictionary[FactionResource.Fissiles] = dictionary[FactionResource.Fissiles] * (1f + TIUtilities.RandomRange(1E-05f, 6E-05f));
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x00167144 File Offset: 0x00165344
		public void ModifyMarketValuesForRecession(int power)
		{
			Dictionary<FactionResource, float> dictionary = this.resourceMarketValues;
			dictionary[FactionResource.Metals] = dictionary[FactionResource.Metals] * (1f - TIUtilities.RandomRange(0.0001f, 0.0002f) * (float)power * (float)power);
			dictionary = this.resourceMarketValues;
			dictionary[FactionResource.NobleMetals] = dictionary[FactionResource.NobleMetals] * (1f - TIUtilities.RandomRange(5E-05f, 0.0001f) * (float)power * (float)power);
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x001671B7 File Offset: 0x001653B7
		public float GetPurchaseResourceMarketValue(FactionResource resource)
		{
			if (this.resourceMarketValues.ContainsKey(resource))
			{
				return this.resourceMarketValues[resource];
			}
			return 0f;
		}

		// Token: 0x06003BA9 RID: 15273 RVA: 0x001671DC File Offset: 0x001653DC
		public float GetModifiedResourceMarketValueForSelling(TIFactionState faction, FactionResource resource)
		{
			if (this.resourceMarketValues.ContainsKey(resource))
			{
				return this.resourceMarketValues[resource] * Mathf.Min(0.6666667f, TemplateManager.global.baseEarthSaleInefficiency * (1f + TIEffectsState.SumEffectsModifiers(Context.ResourceMarketSales, faction, 0f, null)));
			}
			return 0f;
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x00167236 File Offset: 0x00165436
		public float temperatureAnomalyCO2_C
		{
			get
			{
				return Mathf.Max(0f, (this.earthAtmosphericCO2_ppm - 325.68f) / 94.5f);
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06003BAB RID: 15275 RVA: 0x00167254 File Offset: 0x00165454
		public float temperatureAnomalyCH4_C
		{
			get
			{
				return Mathf.Max(0f, (this.earthAtmosphericCH4_ppm - 1.3f) * 21f / 94.5f);
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06003BAC RID: 15276 RVA: 0x00167278 File Offset: 0x00165478
		public float temperatureAnomalyN2O_C
		{
			get
			{
				return Mathf.Max(0f, (this.earthAtmosphericN2O_ppm - 0.29f) * 289f / 94.5f);
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x0016729C File Offset: 0x0016549C
		public float temperatureAnomalyStratosphericAerosols_C
		{
			get
			{
				return Mathf.Max(-40f, -1f * (this.stratosphericAerosols_ppm / 0.03885f));
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06003BAE RID: 15278 RVA: 0x001672BA File Offset: 0x001654BA
		public float temperatureAnomaly_C
		{
			get
			{
				return this.temperatureAnomalyCO2_C + this.temperatureAnomalyCH4_C + this.temperatureAnomalyN2O_C + this.temperatureAnomalyStratosphericAerosols_C;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x001672D7 File Offset: 0x001654D7
		public float temperatureAnomaly_F
		{
			get
			{
				return this.temperatureAnomaly_C * 1.8f;
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06003BB0 RID: 15280 RVA: 0x001672E8 File Offset: 0x001654E8
		public float temperatureAnomaly_C_startTime
		{
			get
			{
				TIStartTimeTemplate template = GameStateManager.Time().template;
				float num = Mathf.Max(0f, (template.initialAtmosphericCO2_ppm - 325.68f) / 94.5f);
				float num2 = Mathf.Max(0f, (template.initialAtmosphericCH4_ppm - 1.3f) * 21f / 94.5f);
				float num3 = Mathf.Max(0f, (template.initialAtmosphericN2O_ppm - 0.29f) * 289f / 94.5f);
				float num4 = Mathf.Max(-40f, -1f * (template.initialStratosphericAerosols_ppm / 0.03885f));
				return num + num2 + num3 + num4;
			}
		}

		// Token: 0x06003BB1 RID: 15281 RVA: 0x00167388 File Offset: 0x00165588
		public void AddCO2_ppm(float amount, GHGSources source)
		{
			this.earthAtmosphericCO2_ppm += amount;
			this.earthAtmosphericCO2_ppm = Mathf.Max(this.earthAtmosphericCO2_ppm, 280f);
			Dictionary<GHGSources, double> co2SourcesRecord_ppm = this.CO2SourcesRecord_ppm;
			co2SourcesRecord_ppm[source] += (double)amount;
		}

		// Token: 0x06003BB2 RID: 15282 RVA: 0x001673D4 File Offset: 0x001655D4
		public void AddCH4_ppm(float amount, GHGSources source)
		{
			this.earthAtmosphericCH4_ppm += amount;
			this.earthAtmosphericCH4_ppm = Mathf.Max(this.earthAtmosphericCH4_ppm, 0.7f);
			Dictionary<GHGSources, double> ch4SourcesRecord_ppm = this.CH4SourcesRecord_ppm;
			ch4SourcesRecord_ppm[source] += (double)amount;
		}

		// Token: 0x06003BB3 RID: 15283 RVA: 0x00167420 File Offset: 0x00165620
		public void AddN2O_ppm(float amount, GHGSources source)
		{
			this.earthAtmosphericN2O_ppm += amount;
			this.earthAtmosphericN2O_ppm = Mathf.Max(this.earthAtmosphericN2O_ppm, 0.27f);
			Dictionary<GHGSources, double> n2OSourcesRecord_ppm = this.N2OSourcesRecord_ppm;
			n2OSourcesRecord_ppm[source] += (double)amount;
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x0016746C File Offset: 0x0016566C
		public void AddStratosphericAerosols_ppm(float amount, bool causedByNuke)
		{
			float stratosphericAerosols_ppm = this.stratosphericAerosols_ppm;
			this.stratosphericAerosols_ppm += amount;
			this.stratosphericAerosols_ppm = Mathf.Max(this.stratosphericAerosols_ppm, 0f);
			if (stratosphericAerosols_ppm < 0.01f && this.stratosphericAerosols_ppm >= 0.01f)
			{
				GameControl.eventManager.TriggerEvent(new EarthParticulateThresholdChanges(1), null, Array.Empty<object>());
				if (causedByNuke)
				{
					TIFactionState activePlayer = GameControl.control.activePlayer;
					if (activePlayer == null)
					{
						return;
					}
					activePlayer.UnlockAchievement("nuclearWinter");
					return;
				}
			}
			else if (stratosphericAerosols_ppm >= 0.01f && this.stratosphericAerosols_ppm < 0.01f)
			{
				GameControl.eventManager.TriggerEvent(new EarthParticulateThresholdChanges(0), null, Array.Empty<object>());
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x00167517 File Offset: 0x00165717
		public float globalSeaLevelAnomaly_m
		{
			get
			{
				return this.globalSeaLevelAnomaly_cm / 1000f;
			}
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x00167528 File Offset: 0x00165728
		public void AddToSeaLevel_cm(float amount)
		{
			this.globalSeaLevelAnomaly_cm += amount;
			if (this.globalSeaLevelAnomaly_cm >= 61f && !this.globalSeaLevelRise1Triggered)
			{
				this.globalSeaLevelRise1Triggered = true;
				GameStateManager.Earth().SetModelResource();
			}
			if (this.globalSeaLevelAnomaly_cm >= 305f && !this.globalSeaLevelRise2Triggered)
			{
				this.globalSeaLevelRise2Triggered = true;
				GameStateManager.Earth().SetModelResource();
				TIFactionState activePlayer = GameControl.control.activePlayer;
				if (activePlayer == null)
				{
					return;
				}
				activePlayer.UnlockAchievement("seaLevelRise");
			}
		}

		// Token: 0x06003BB7 RID: 15287 RVA: 0x001675A8 File Offset: 0x001657A8
		public void AddSpoilsPriorityEnvEffect(TINationState nation, float scaling)
		{
			float num = nation.economyScore / 100f;
			this.AddCO2_ppm(scaling * num * (TemplateManager.global.SpoCO2_ppm + TemplateManager.global.SpoResCO2_ppm * (float)nation.resourceRegions), GHGSources.SpoilsPriority);
			this.AddCH4_ppm(scaling * num * (TemplateManager.global.SpoCH4_ppm + TemplateManager.global.SpoResCH4_ppm * (float)nation.resourceRegions), GHGSources.SpoilsPriority);
			this.AddN2O_ppm(scaling * num * (TemplateManager.global.SpoN2O_ppm + TemplateManager.global.SpoResN2O_ppm * (float)nation.resourceRegions), GHGSources.SpoilsPriority);
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x0016763A File Offset: 0x0016583A
		public void AddEnvironmentPriorityEnvEffect(TINationState nation)
		{
			this.AddCO2_ppm(nation.EnvPriorityCO2Removed(), GHGSources.EnvironmentPriority);
			this.AddCH4_ppm(nation.EnvPriorityCH4Removed(), GHGSources.EnvironmentPriority);
			this.AddN2O_ppm(nation.EnvPriorityN2ORemoved(), GHGSources.EnvironmentPriority);
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x00167663 File Offset: 0x00165863
		public void NuclearBarrageLaunched(TINationState attacker, TIRegionState target, TINationState enemy)
		{
			this.currentNuclearExchanges.Add(new NuclearExchange(attacker, target, enemy));
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x00167678 File Offset: 0x00165878
		public void TriggerNuclearDetonationEffect(bool barrage, TINationState attacker, TIRegionState region, TINationState enemy)
		{
			if (barrage)
			{
				this.nuclearStrikes++;
				foreach (NuclearExchange nuclearExchange in this.currentNuclearExchanges)
				{
					if (nuclearExchange.attacker == attacker && nuclearExchange.enemyTargeted == enemy && nuclearExchange.target == region)
					{
						this.currentNuclearExchanges.Remove(nuclearExchange);
						break;
					}
				}
				this.AddStratosphericAerosols_ppm(0.00777f * ((region.mapRegionTemplate.island && region.area_km2 < 10000f) ? (region.area_km2 / 10000f) : 1f), true);
				return;
			}
			this.AddStratosphericAerosols_ppm(7.77E-05f, true);
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x0016775C File Offset: 0x0016595C
		public void MonthlyGlobalEnvironmentalChanges()
		{
			float num = this.earthAtmosphericCO2_ppm * 1f / 90000f;
			this.AddCO2_ppm(-num, GHGSources.NaturalRemoval);
			float num2 = this.earthAtmosphericCH4_ppm * 1f / 144f;
			this.AddCH4_ppm(-num2, GHGSources.NaturalRemoval);
			float num3 = this.earthAtmosphericN2O_ppm * 1f / 14641f;
			this.AddN2O_ppm(-num3, GHGSources.NaturalRemoval);
			float num4 = GameStateManager.AllRegions().Average<TIRegionState>((TIRegionState x) => x.xenoforming.xenoformingLevel) / 100f;
			this.AddCO2_ppm(-num4 * 3.45f / 12f, GHGSources.Xenoforming);
			this.stratosphericAerosols_ppm = Mathf.Max(this.stratosphericAerosols_ppm * 0.935f - 0.001f, 0f);
			this.pastEarthAtmosphericCO2_ppm[this.gameTime.currentTime.month - 1] = this.earthAtmosphericCO2_ppm;
			this.pastEarthAtmosphericCH4_ppm[this.gameTime.currentTime.month - 1] = this.earthAtmosphericCH4_ppm;
			this.pastEarthAtmosphericN2O_ppm[this.gameTime.currentTime.month - 1] = this.earthAtmosphericN2O_ppm;
			float anomaly_C = this.temperatureAnomaly_C;
			if (anomaly_C > 0f)
			{
				this.AddToSeaLevel_cm(0.017f * anomaly_C);
			}
			else if (this.stratosphericAerosols_ppm == 0f)
			{
				GameControl.control.activePlayer.UnlockAchievement("temperatureAnomaly");
			}
			GameStateManager.AllExtantNations().ToList<TINationState>().ForEach(delegate(TINationState x)
			{
				x.ProcessMonthlyGHGsFromEconomy();
			});
			GameStateManager.AllExtantNations().ToList<TINationState>().ForEach(delegate(TINationState x)
			{
				x.MonthlyTemperatureEconomicImpact(anomaly_C, this.earthAtmosphericCO2_ppm);
			});
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x00167927 File Offset: 0x00165B27
		public void ChangeLooseNukesValue(int delta)
		{
			this.looseNukes += delta;
			if (this.looseNukes < 0)
			{
				this.looseNukes = 0;
			}
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x00167947 File Offset: 0x00165B47
		public void TrySetMaximumMiltech(TINationState nation, float newValue)
		{
			if (!nation.alienNation && newValue > this.bestGlobalHumanMiltech)
			{
				this.bestGlobalHumanMiltech = newValue;
			}
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x00167964 File Offset: 0x00165B64
		public static bool CanAnyHumanNationUsePriority(PriorityType priority)
		{
			if (priority == PriorityType.Military_BuildSpaceDefenses)
			{
				return GameStateManager.AllHumanNations().Any<TINationState>((TINationState x) => x.canBuildSpaceDefenses);
			}
			if (priority == PriorityType.Military_BuildSTOSquadron)
			{
				return GameStateManager.AllHumanNations().Any<TINationState>((TINationState x) => x.canBuildSTOSquadrons);
			}
			return true;
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x001679D0 File Offset: 0x00165BD0
		public Dictionary<FactionIdeology, float> GetGlobalPublicOpinionProportions()
		{
			Dictionary<FactionIdeology, float> dictionary = new Dictionary<FactionIdeology, float>();
			float num = 0f;
			foreach (TINationState tinationState in GameStateManager.AllExtantNations())
			{
				num += tinationState.population_Millions;
				foreach (FactionIdeology factionIdeology in from x in GameStateManager.ActiveHumanIdeologies()
					select x.ideology)
				{
					if (!dictionary.ContainsKey(factionIdeology))
					{
						dictionary.Add(factionIdeology, 0f);
					}
					Dictionary<FactionIdeology, float> dictionary2 = dictionary;
					FactionIdeology factionIdeology2 = factionIdeology;
					dictionary2[factionIdeology2] += tinationState.population_Millions * tinationState.GetPublicOpinionProportion(factionIdeology);
				}
			}
			Dictionary<FactionIdeology, float> dictionary3 = new Dictionary<FactionIdeology, float>();
			foreach (FactionIdeology factionIdeology3 in from x in GameStateManager.ActiveHumanIdeologies()
				select x.ideology)
			{
				Dictionary<FactionIdeology, float> dictionary4 = dictionary3;
				FactionIdeology factionIdeology4 = factionIdeology3;
				Dictionary<FactionIdeology, float> dictionary2 = dictionary;
				FactionIdeology factionIdeology2 = factionIdeology3;
				dictionary4.Add(factionIdeology4, dictionary2[factionIdeology2] /= num);
			}
			return dictionary3;
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x00167B60 File Offset: 0x00165D60
		private TINarrativeEventTemplate NarrativeEventTemplate(string dataName)
		{
			return TemplateManager.Find<TINarrativeEventTemplate>(dataName, false);
		}

		// Token: 0x06003BC1 RID: 15297 RVA: 0x00167B6C File Offset: 0x00165D6C
		private bool EventConditionsMet(TINarrativeEventTemplate narrativeEvent)
		{
			if (narrativeEvent.year != null)
			{
				int year = this.gameTime.currentTime.year;
				int? num = narrativeEvent.year;
				if ((year < num.GetValueOrDefault()) & (num != null))
				{
					return false;
				}
			}
			if (narrativeEvent.endYear != null)
			{
				int year2 = this.gameTime.currentTime.year;
				int? num = narrativeEvent.endYear;
				if ((year2 > num.GetValueOrDefault()) & (num != null))
				{
					return false;
				}
			}
			if (narrativeEvent.earliestMonth != null && narrativeEvent.latestMonth != null)
			{
				int? num = narrativeEvent.earliestMonth;
				int? num2 = narrativeEvent.latestMonth;
				if ((num.GetValueOrDefault() > num2.GetValueOrDefault()) & ((num != null) & (num2 != null)))
				{
					int month = this.gameTime.currentTime.month;
					num2 = narrativeEvent.earliestMonth;
					if ((month < num2.GetValueOrDefault()) & (num2 != null))
					{
						int month2 = this.gameTime.currentTime.month;
						num2 = narrativeEvent.latestMonth;
						if ((month2 > num2.GetValueOrDefault()) & (num2 != null))
						{
							return false;
						}
					}
				}
				else
				{
					num2 = narrativeEvent.earliestMonth;
					num = narrativeEvent.latestMonth;
					if ((num2.GetValueOrDefault() < num.GetValueOrDefault()) & ((num2 != null) & (num != null)))
					{
						int month3 = this.gameTime.currentTime.month;
						num = narrativeEvent.earliestMonth;
						if (!((month3 < num.GetValueOrDefault()) & (num != null)))
						{
							int month4 = this.gameTime.currentTime.month;
							num = narrativeEvent.latestMonth;
							if (!((month4 > num.GetValueOrDefault()) & (num != null)))
							{
								goto IL_0219;
							}
						}
						return false;
					}
				}
			}
			else if (narrativeEvent.earliestMonth != null)
			{
				int month5 = this.gameTime.currentTime.month;
				int? num = narrativeEvent.earliestMonth;
				if ((month5 < num.GetValueOrDefault()) & (num != null))
				{
					return false;
				}
			}
			else if (narrativeEvent.latestMonth != null)
			{
				int month6 = this.gameTime.currentTime.month;
				int? num = narrativeEvent.latestMonth;
				if ((month6 > num.GetValueOrDefault()) & (num != null))
				{
					return false;
				}
			}
			IL_0219:
			if (!string.IsNullOrEmpty(narrativeEvent.reqTechDataName))
			{
				TITechTemplate titechTemplate = TemplateManager.Find<TITechTemplate>(narrativeEvent.reqTechDataName, false);
				if (!GameStateManager.GlobalResearch().IsTechFinished(titechTemplate))
				{
					return false;
				}
			}
			return (!narrativeEvent.requiresAliens || !(GameStateManager.AlienFaction() == null)) && (narrativeEvent.repeatable != RepeatableStatus.OncePerCampaign || !this.triggeredOncePerCampaignEvents.Contains(narrativeEvent.dataName));
		}

		// Token: 0x06003BC2 RID: 15298 RVA: 0x00167DF4 File Offset: 0x00165FF4
		private bool ValidateSingleTarget(TINarrativeEventTemplate narrativeEvent, TIGameState possibleTarget)
		{
			if (narrativeEvent.repeatable == RepeatableStatus.OncePerFaction)
			{
				List<TIFactionState> list = this.triggeredOncePerTargetEvents[narrativeEvent.dataName];
				TIGameState possibleTarget2 = possibleTarget;
				if (list.Contains((possibleTarget2 != null) ? possibleTarget2.ref_faction : null))
				{
					return false;
				}
			}
			if (narrativeEvent.target_cooldown_months > 0 && this.narrativeEventsTargetSpecificCooldowns.ContainsKey(narrativeEvent.dataName) && this.narrativeEventsTargetSpecificCooldowns[narrativeEvent.dataName].Any<EventStateCooldownData>((EventStateCooldownData x) => x.coolingState == possibleTarget))
			{
				return false;
			}
			List<TICondition> targetConditions = narrativeEvent.targetConditions;
			return targetConditions == null || targetConditions.All<TICondition>((TICondition condition) => condition.PassesCondition(possibleTarget));
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x00167EA8 File Offset: 0x001660A8
		private Dictionary<TIGameState, float> GetTargets(TINarrativeEventTemplate narrativeEvent, bool ignoreConditions = false)
		{
			Dictionary<TIGameState, float> dictionary = new Dictionary<TIGameState, float>();
			List<TIGameState> list = new List<TIGameState>();
			bool flag = false;
			foreach (string text in narrativeEvent.possibleTargetDataNames)
			{
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				flag = true;
				switch (narrativeEvent.targetType)
				{
				case NarrativeEventTargetType.faction:
				{
					TIFactionState tifactionState = GameStateManager.FindByTemplate<TIFactionState>(text, false);
					if (tifactionState != null)
					{
						list.Add(tifactionState);
					}
					break;
				}
				case NarrativeEventTargetType.nation:
				{
					TINationState tinationState = GameStateManager.FindByTemplate<TINationState>(text, false);
					if (tinationState != null)
					{
						list.Add(tinationState);
					}
					break;
				}
				case NarrativeEventTargetType.region:
				{
					TIRegionState tiregionState = GameStateManager.FindByTemplate<TIRegionState>(text, false);
					if (tiregionState != null)
					{
						list.Add(tiregionState);
					}
					break;
				}
				case NarrativeEventTargetType.mapRegion:
				{
					TIRegionState tiregionState2 = GameStateManager.MapRegionLookup(text);
					if (tiregionState2 != null)
					{
						list.Add(tiregionState2);
					}
					break;
				}
				case NarrativeEventTargetType.spaceBody:
				{
					TISpaceBodyState tispaceBodyState = GameStateManager.FindByTemplate<TISpaceBodyState>(text, false);
					if (tispaceBodyState != null)
					{
						list.Add(tispaceBodyState);
					}
					break;
				}
				case NarrativeEventTargetType.habSite:
				{
					TIHabSiteState tihabSiteState = GameStateManager.FindByTemplate<TIHabSiteState>(text, false);
					if (tihabSiteState != null)
					{
						list.Add(tihabSiteState);
					}
					else
					{
						TISpaceBodyState tispaceBodyState2 = GameStateManager.FindByTemplate<TISpaceBodyState>(text, false);
						if (tispaceBodyState2 != null)
						{
							list.AddRange(tispaceBodyState2.habSites);
						}
					}
					break;
				}
				case NarrativeEventTargetType.hab:
				{
					TIHabState tihabState = GameStateManager.FindByTemplate<TIHabState>(text, false);
					if (tihabState != null)
					{
						list.Add(tihabState);
					}
					else
					{
						TIHabSiteState tihabSiteState2 = GameStateManager.FindByTemplate<TIHabSiteState>(text, false);
						if (tihabSiteState2 != null && tihabSiteState2.hab != null)
						{
							list.Add(tihabSiteState2.hab);
						}
						else
						{
							TINaturalSpaceObjectState tinaturalSpaceObjectState = GameStateManager.FindByTemplate<TINaturalSpaceObjectState>(text, false);
							if (tinaturalSpaceObjectState != null)
							{
								list.AddRange(tinaturalSpaceObjectState.habs);
							}
						}
					}
					break;
				}
				}
			}
			if (!flag)
			{
				switch (narrativeEvent.targetType)
				{
				case NarrativeEventTargetType.none:
					goto IL_05E4;
				case NarrativeEventTargetType.global:
					list.Add(GameControl.control.activePlayer);
					goto IL_0603;
				case NarrativeEventTargetType.faction:
					list.AddRange(GameStateManager.AllHumanFactions());
					goto IL_0603;
				case NarrativeEventTargetType.nation:
					list.AddRange(GameStateManager.AllExtantNations());
					goto IL_0603;
				case NarrativeEventTargetType.region:
				case NarrativeEventTargetType.mapRegion:
					list.AddRange(GameStateManager.AllRegions());
					goto IL_0603;
				case NarrativeEventTargetType.councilor:
					list.AddRange(GameStateManager.AllHumanFactions().SelectMany<TIFactionState, TICouncilorState>((TIFactionState x) => x.councilors));
					goto IL_0603;
				case NarrativeEventTargetType.spaceBody:
					list.AddRange(GameStateManager.AllSpaceBodies());
					goto IL_0603;
				case NarrativeEventTargetType.habSite:
					list.AddRange(GameStateManager.IterateByClass<TIHabSiteState>(false));
					goto IL_0603;
				case NarrativeEventTargetType.hab:
					list.AddRange(GameStateManager.AllHumanFactions().SelectMany<TIFactionState, TIHabState>((TIFactionState x) => x.habs));
					goto IL_0603;
				case NarrativeEventTargetType.fleet:
					list.AddRange(GameStateManager.AllHumanFactions().SelectMany<TIFactionState, TISpaceFleetState>((TIFactionState x) => x.fleets));
					goto IL_0603;
				case NarrativeEventTargetType.ship:
					list.AddRange(GameStateManager.AllHumanFactions().SelectMany<TIFactionState, TISpaceShipState>((TIFactionState x) => x.ships));
					goto IL_0603;
				case NarrativeEventTargetType.officer:
					list.AddRange(GameStateManager.AllHumanFactions().SelectMany<TIFactionState, TISpaceShipState>((TIFactionState x) => x.ships).SelectMany<TISpaceShipState, TIOfficerState>((TISpaceShipState y) => y.officers));
					list.AddRange(GameStateManager.AllHumanFactions().SelectMany<TIFactionState, TIHabState>((TIFactionState x) => x.habs).SelectMany<TIHabState, TIOfficerState>((TIHabState y) => y.officersOnBoard));
					goto IL_0603;
				case NarrativeEventTargetType.army:
					list.AddRange(from x in GameStateManager.IterateByClass<TIArmyState>(false)
						where x.armyType == ArmyType.Human
						select x);
					goto IL_0603;
				case NarrativeEventTargetType.war:
					goto IL_0603;
				case NarrativeEventTargetType.priorActor:
				{
					if (!this.priorNarrativeEventData.ContainsKey(narrativeEvent.dataName))
					{
						goto IL_0603;
					}
					using (List<PriorNarrativeEventData>.Enumerator enumerator2 = this.priorNarrativeEventData[narrativeEvent.dataName].GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							PriorNarrativeEventData priorNarrativeEventData = enumerator2.Current;
							if (priorNarrativeEventData.actorState != null && priorNarrativeEventData.actorState.exists)
							{
								list.Add(priorNarrativeEventData.actorState);
							}
						}
						goto IL_0603;
					}
					break;
				}
				case NarrativeEventTargetType.priorTarget:
					break;
				case NarrativeEventTargetType.priorSecondary:
					goto IL_0568;
				default:
					goto IL_0603;
				}
				if (!this.priorNarrativeEventData.ContainsKey(narrativeEvent.dataName))
				{
					goto IL_0603;
				}
				using (List<PriorNarrativeEventData>.Enumerator enumerator2 = this.priorNarrativeEventData[narrativeEvent.dataName].GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						PriorNarrativeEventData priorNarrativeEventData2 = enumerator2.Current;
						if (priorNarrativeEventData2.selectedTarget != null && priorNarrativeEventData2.selectedTarget.exists)
						{
							list.Add(priorNarrativeEventData2.selectedTarget);
						}
					}
					goto IL_0603;
				}
				IL_0568:
				if (!this.priorNarrativeEventData.ContainsKey(narrativeEvent.dataName))
				{
					goto IL_0603;
				}
				using (List<PriorNarrativeEventData>.Enumerator enumerator2 = this.priorNarrativeEventData[narrativeEvent.dataName].GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						PriorNarrativeEventData priorNarrativeEventData3 = enumerator2.Current;
						if (priorNarrativeEventData3.secondaryTarget != null && priorNarrativeEventData3.secondaryTarget.exists)
						{
							list.Add(priorNarrativeEventData3.secondaryTarget);
						}
					}
					goto IL_0603;
				}
				IL_05E4:
				Log.Warn("narrativeEvent " + narrativeEvent.dataName + " has no targetType", Array.Empty<object>());
			}
			IL_0603:
			foreach (TIGameState tigameState in list)
			{
				if (!dictionary.ContainsKey(tigameState) && this.ValidateSingleTarget(narrativeEvent, tigameState))
				{
					float num = 1f;
					foreach (NarrativeEventWeightModifier narrativeEventWeightModifier in narrativeEvent.targetWeightModifiers)
					{
						TICondition condition = narrativeEventWeightModifier.condition;
						if (condition != null && condition.PassesCondition(tigameState))
						{
							num *= narrativeEventWeightModifier.value;
						}
					}
					dictionary.Add(tigameState, num);
				}
			}
			if (ignoreConditions && dictionary.Count == 0 && list.Count > 0)
			{
				dictionary.Add(list.SelectRandomItem<TIGameState>(), 1f);
				Log.Info("DEBUG: Triggering Narrative Event " + narrativeEvent.dataName + " with no validated targets, picking random core target", Array.Empty<object>());
			}
			return dictionary;
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x00168640 File Offset: 0x00166840
		public TIGameState GetSecondaryTarget(TINarrativeEventTemplate narrativeEvent, TIGameState primaryState, bool ignoreConditions = false)
		{
			List<TIGameState> list = new List<TIGameState>();
			if (narrativeEvent.secondaryStateType == EffectSecondaryStateType.InputState)
			{
				using (List<string>.Enumerator enumerator = narrativeEvent.possibleSecondaryStateDataNames.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						if (string.IsNullOrEmpty(text))
						{
							break;
						}
						TIGameState tigameState = GameStateManager.FindByTemplate<TIGameState>(text, true);
						if (tigameState != null)
						{
							list.Add(tigameState);
						}
					}
					goto IL_0072;
				}
			}
			list = TIEffectsState.GetEffectSecondaryStateCandidates(primaryState, narrativeEvent.secondaryStateType, null, narrativeEvent);
			IL_0072:
			Dictionary<TIGameState, float> dictionary = new Dictionary<TIGameState, float>();
			using (List<TIGameState>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					TIGameState candidate = enumerator2.Current;
					if (!dictionary.ContainsKey(candidate))
					{
						List<TICondition> secondaryStateConditions = narrativeEvent.secondaryStateConditions;
						if (secondaryStateConditions == null || secondaryStateConditions.All<TICondition>((TICondition condition) => condition.PassesCondition(candidate)))
						{
							float num = 1f;
							if (narrativeEvent.secondaryWeightModifiers != null)
							{
								foreach (NarrativeEventWeightModifier narrativeEventWeightModifier in narrativeEvent.secondaryWeightModifiers)
								{
									TICondition condition2 = narrativeEventWeightModifier.condition;
									if (condition2 != null && condition2.PassesCondition(candidate))
									{
										num *= narrativeEventWeightModifier.value;
									}
								}
							}
							if (num > 0f)
							{
								dictionary.Add(candidate, num);
							}
						}
					}
				}
			}
			if (ignoreConditions && dictionary.Count == 0)
			{
				dictionary = list.ToDictionary<TIGameState, TIGameState, float>((TIGameState x) => x, (TIGameState x) => 1f);
			}
			if (dictionary.Count > 0)
			{
				return dictionary.SelectRandomWeightedItem<KeyValuePair<TIGameState, float>>((KeyValuePair<TIGameState, float> x) => x.Value, -1f, 1E-37f).Key;
			}
			return null;
		}

		// Token: 0x06003BC5 RID: 15301 RVA: 0x00168874 File Offset: 0x00166A74
		public void NarrativeEventsMonthlyUpdate()
		{
			new List<string>();
			foreach (string text in this.narrativeEvents.Keys.ToList<string>())
			{
				TINarrativeEventTemplate tinarrativeEventTemplate = this.NarrativeEventTemplate(text);
				if (!this.altWeightConditionTriggered.Contains(text))
				{
					Dictionary<string, float> dictionary = this.narrativeEvents;
					string text2 = text;
					dictionary[text2] += tinarrativeEventTemplate.monthlyWeightDelta;
					TIGlobalCondition tiglobalCondition = tinarrativeEventTemplate.altBaseWeight.condition as TIGlobalCondition;
					if (tiglobalCondition != null)
					{
						if (tiglobalCondition.PassesCondition(null))
						{
							this.altWeightConditionTriggered.Add(tinarrativeEventTemplate.dataName);
							float num = this.narrativeEvents[text] - tinarrativeEventTemplate.baseWeight;
							this.narrativeEvents[text] = tinarrativeEventTemplate.altBaseWeight.value + num;
						}
					}
					else if (!tinarrativeEventTemplate.forceEvent && this.narrativeEvents[text] <= 0f && tinarrativeEventTemplate.monthlyWeightDelta <= 0f)
					{
						this.narrativeEvents.Remove(text);
						this.inactiveNarrativeEvents.Add(text);
					}
				}
				else
				{
					Dictionary<string, float> dictionary = this.narrativeEvents;
					string text2 = text;
					dictionary[text2] += tinarrativeEventTemplate.altMonthlyWeightDelta;
					TIGlobalCondition tiglobalCondition2 = tinarrativeEventTemplate.altBaseWeight.condition as TIGlobalCondition;
					if (tiglobalCondition2 != null && !tiglobalCondition2.PassesCondition(null))
					{
						this.altWeightConditionTriggered.Remove(text);
						float num2 = this.narrativeEvents[text] - tinarrativeEventTemplate.altBaseWeight.value;
						this.narrativeEvents[text] = tinarrativeEventTemplate.baseWeight + num2;
					}
					if (!tinarrativeEventTemplate.forceEvent && this.narrativeEvents[text] <= 0f && tinarrativeEventTemplate.altMonthlyWeightDelta <= 0f)
					{
						this.narrativeEvents.Remove(text);
						this.inactiveNarrativeEvents.Add(text);
					}
				}
			}
			List<string> list = new List<string>();
			foreach (string text3 in this.narrativeEventsOnCooldown_months.Keys.ToList<string>())
			{
				Dictionary<string, float> dictionary = this.narrativeEventsOnCooldown_months;
				string text2 = text3;
				dictionary[text2] -= 1f;
				if (this.narrativeEventsOnCooldown_months[text3] <= 0f)
				{
					list.Add(text3);
				}
			}
			foreach (string text4 in this.narrativeEventsTargetSpecificCooldowns.Keys.ToList<string>())
			{
				List<EventStateCooldownData> list2 = new List<EventStateCooldownData>(this.narrativeEventsTargetSpecificCooldowns[text4]);
				List<int> list3 = new List<int>();
				for (int i = 0; i < list2.Count; i++)
				{
					this.narrativeEventsTargetSpecificCooldowns[text4][i] = new EventStateCooldownData(list2[i].coolingState, list2[i].cooldown_months - 1f);
					if (this.narrativeEventsTargetSpecificCooldowns[text4][i].cooldown_months == 0f)
					{
						list3.Add(i);
					}
				}
				for (int j = list2.Count - 1; j >= 0; j--)
				{
					if (list3.Contains(j))
					{
						this.narrativeEventsTargetSpecificCooldowns[text4].RemoveAt(j);
					}
				}
			}
			foreach (string text5 in list)
			{
				TINarrativeEventTemplate tinarrativeEventTemplate2 = this.NarrativeEventTemplate(text5);
				if (!this.narrativeEvents.ContainsKey(text5))
				{
					this.narrativeEventsOnCooldown_months.Remove(text5);
					float num3 = tinarrativeEventTemplate2.baseWeight + tinarrativeEventTemplate2.weightDeltaWhenTriggered;
					if (!this.altWeightConditionTriggered.Contains(text5))
					{
						TIGlobalCondition tiglobalCondition3 = tinarrativeEventTemplate2.altBaseWeight.condition as TIGlobalCondition;
						if (tiglobalCondition3 != null)
						{
							if (tiglobalCondition3.PassesCondition(null))
							{
								this.altWeightConditionTriggered.Add(tinarrativeEventTemplate2.dataName);
								num3 = tinarrativeEventTemplate2.altBaseWeight.value + tinarrativeEventTemplate2.altMonthlyWeightDelta;
							}
							else
							{
								this.altWeightConditionTriggered.Remove(text5);
							}
						}
					}
					else
					{
						num3 = tinarrativeEventTemplate2.altBaseWeight.value + tinarrativeEventTemplate2.altMonthlyWeightDelta;
					}
					this.narrativeEvents.Add(text5, num3);
				}
				else
				{
					Log.Warn("System tried to reactivate duplicate " + text5, Array.Empty<object>());
				}
			}
			List<string> list4 = new List<string>();
			foreach (string text6 in this.inactiveNarrativeEvents.ToList<string>())
			{
				TINarrativeEventTemplate tinarrativeEventTemplate3 = this.NarrativeEventTemplate(text6);
				if (tinarrativeEventTemplate3 == null)
				{
					Log.Error("Narrative event " + text6 + " not found while trying to check event's conditions", Array.Empty<object>());
				}
				else if (this.EventConditionsMet(tinarrativeEventTemplate3))
				{
					if (!this.narrativeEvents.ContainsKey(text6))
					{
						if (!this.altWeightConditionTriggered.Contains(text6))
						{
							this.narrativeEvents.Add(tinarrativeEventTemplate3.dataName, tinarrativeEventTemplate3.baseWeight);
						}
						else
						{
							this.narrativeEvents.Add(tinarrativeEventTemplate3.dataName, tinarrativeEventTemplate3.altBaseWeight.value);
						}
						list4.Add(tinarrativeEventTemplate3.dataName);
						this.inactiveNarrativeEvents.Remove(text6);
					}
					else
					{
						Log.Warn("System tried to add duplicate " + text6, Array.Empty<object>());
					}
				}
			}
			foreach (KeyValuePair<string, float> keyValuePair in this.narrativeEvents.ToDictionary<KeyValuePair<string, float>, string, float>((KeyValuePair<string, float> x) => x.Key, (KeyValuePair<string, float> x) => x.Value))
			{
				if (!list4.Contains(keyValuePair.Key))
				{
					TINarrativeEventTemplate tinarrativeEventTemplate4 = this.NarrativeEventTemplate(keyValuePair.Key);
					if (!this.EventConditionsMet(tinarrativeEventTemplate4))
					{
						this.inactiveNarrativeEvents.Add(tinarrativeEventTemplate4.dataName);
						this.narrativeEvents.Remove(keyValuePair.Key);
					}
				}
			}
			List<string> list5 = new List<string>();
			foreach (string text7 in this.narrativeEvents.Keys)
			{
				TINarrativeEventTemplate tinarrativeEventTemplate5 = this.NarrativeEventTemplate(text7);
				if (tinarrativeEventTemplate5.forceEvent && this.GetTargets(tinarrativeEventTemplate5, false).Any<KeyValuePair<TIGameState, float>>())
				{
					list5.Add(tinarrativeEventTemplate5.dataName);
				}
			}
			int num4;
			if (TIGlobalValuesState.Customizations.usingCustomizations && TIGlobalValuesState.Customizations.averageMonthlyEvents <= 0)
			{
				num4 = 0;
			}
			else
			{
				num4 = (int)Mathf.Clamp((float)TIUtilities.RandomRange(this.minEventsPerMonth, this.maxEventsPerMonth) * ((float)GameStateManager.AllHumanFactions().Length / 7f), (float)this.minEventsPerMonth, (float)this.maxEventsPerMonth);
				float num5 = 0f;
				foreach (string text8 in this.narrativeEvents.Keys.ToList<string>())
				{
					TINarrativeEventTemplate tinarrativeEventTemplate6 = this.NarrativeEventTemplate(text8);
					if (this.GetTargets(tinarrativeEventTemplate6, false).Count == 0)
					{
						this.narrativeEvents.Remove(text8);
						this.inactiveNarrativeEvents.Add(text8);
					}
					else
					{
						num5 += this.narrativeEvents[text8];
					}
				}
				num4 = Mathf.Clamp(num4, 1, (int)(num5 / 30f));
			}
			int num6 = list5.Count;
			if (num4 + num6 > this.minEventsPerMonth + this.maxEventsPerMonth)
			{
				num4 = this.maxEventsPerMonth - num6;
			}
			int num7 = 0;
			int num8 = 0;
			while (num8 < num4 && num7 < 200)
			{
				string key = this.narrativeEvents.SelectRandomWeightedItem<KeyValuePair<string, float>>((KeyValuePair<string, float> o) => o.Value, -1f, 1E-37f).Key;
				TINarrativeEventTemplate tinarrativeEventTemplate7 = this.NarrativeEventTemplate(key);
				if (!list5.Contains(key))
				{
					list5.Add(key);
					num8++;
					if (tinarrativeEventTemplate7.forceEvent)
					{
						num6++;
					}
				}
				num7++;
			}
			List<int> list6 = new List<int>(Enumerable.Range(2, DateTime.DaysInMonth(this.gameTime.Now.Year, this.gameTime.Now.Month) - 2));
			foreach (string text9 in list5)
			{
				TINarrativeEventTemplate tinarrativeEventTemplate8 = this.NarrativeEventTemplate(text9);
				int num9 = list6.SelectRandomItem<int>();
				if (tinarrativeEventTemplate8.forceEvent)
				{
					int num10 = 0;
					while (num9 > 8 + ((num6 >= 6) ? num6 : 0) && num10 < 1000)
					{
						num9 = list6.SelectRandomItem<int>();
						num10++;
					}
				}
				list6.Remove(num9);
				int num11 = TIUtilities.RandomRange(0, 23);
				if (num11 <= 11)
				{
					list6.Remove(num9 - 1);
				}
				else
				{
					list6.Remove(num9 + 1);
				}
				TIDateTime tidateTime = TITimeState.Now();
				float num12 = (float)(24 * (num9 - 1) + num11);
				tidateTime.AddHours((double)num12);
				TITimeEvent.CreateNewTimeEvent(tidateTime, this, null, tinarrativeEventTemplate8, "NarrativeEvent", true, false, TITimeQueueRepeatType.None, 1, true, false);
				if (list6.Count == 0)
				{
					break;
				}
			}
		}

		// Token: 0x06003BC6 RID: 15302 RVA: 0x00169318 File Offset: 0x00167518
		private string FindNarrativeEvent(string eventDataName)
		{
			if (this.narrativeEvents.ContainsKey(eventDataName))
			{
				return "narrativeEvents";
			}
			if (this.inactiveNarrativeEvents.Contains(eventDataName))
			{
				return "inactiveNarrativeEvents";
			}
			if (this.removedNarrativeEvents.Contains(eventDataName))
			{
				return "removedNarrativeEvents";
			}
			if (this.narrativeEventsOnCooldown_months.ContainsKey(eventDataName))
			{
				return "narrativeEventsOnCooldown";
			}
			if (!(from x in TemplateManager.IterateByClass<TINarrativeEventTemplate>(true)
				select x.dataName).ToList<string>().Contains(eventDataName))
			{
				return "Can't Find DataName!";
			}
			return "Only found template.";
		}

		// Token: 0x06003BC7 RID: 15303 RVA: 0x001693B8 File Offset: 0x001675B8
		public static PendingNarrativeEvent GetCurrentNarrativeEvent(Prompt prompt)
		{
			return TIGlobalValuesState.GlobalValues.pendingNarrativeEvents.FirstOrDefault<PendingNarrativeEvent>((PendingNarrativeEvent x) => x.prompt == prompt);
		}

		// Token: 0x06003BC8 RID: 15304 RVA: 0x001693F0 File Offset: 0x001675F0
		public static void ClearNarrativeEvent(Prompt prompt)
		{
			if (TIGlobalValuesState.GlobalValues.pendingNarrativeEvents.RemoveAll((PendingNarrativeEvent x) => x.prompt == prompt) != 1)
			{
				Log.Error("Error in clearing narrative events", Array.Empty<object>());
			}
		}

		// Token: 0x06003BC9 RID: 15305 RVA: 0x00169438 File Offset: 0x00167638
		public static Prompt FindPromptForNarrativeEvent(TIGameState actor, TIGameState target, TIGameState secondaryTarget, string narrativeEventName)
		{
			Prompt prompt;
			if (actor.isFactionState)
			{
				prompt = new Prompt(actor.ref_faction, target, secondaryTarget, "PromptAddressNarrativeEvent", 0);
			}
			else
			{
				prompt = new Prompt(actor.ref_nation, target, secondaryTarget, "PromptAddressNarrativeEvent", 0);
			}
			return TIGlobalValuesState.GlobalValues.pendingNarrativeEvents.FirstOrDefault<PendingNarrativeEvent>((PendingNarrativeEvent x) => x.prompt == prompt && narrativeEventName == x.dataName).prompt;
		}

		// Token: 0x06003BCA RID: 15306 RVA: 0x001694AE File Offset: 0x001676AE
		public void TriggerNarrativeEvent(TimeEventStart e)
		{
			this.TriggerNarrativeEvent(e.eventDataTemplate as TINarrativeEventTemplate, null, false);
		}

		// Token: 0x06003BCB RID: 15307 RVA: 0x001694C4 File Offset: 0x001676C4
		public void TriggerNarrativeEvent(TINarrativeEventTemplate narrativeEvent, TIFactionState forceFaction = null, bool forceEvent = false)
		{
			if (this.promptQueue.HasAnyPromptofType("PromptAddressNarrativeEvent", false, false))
			{
				Log.Debug("NarrativeEvent fired when another pending", Array.Empty<object>());
			}
			Dictionary<TIGameState, float> targets = this.GetTargets(narrativeEvent, forceEvent);
			if (targets.Count > 0)
			{
				List<TIGameState> list = new List<TIGameState>();
				if (narrativeEvent.hitAllQualifyingTargets)
				{
					list.AddRange(targets.Keys);
				}
				else
				{
					if (forceFaction != null)
					{
						IEnumerable<TIGameState> enumerable = list.Where<TIGameState>((TIGameState x) => x.ref_faction == forceFaction);
						if (enumerable.Count<TIGameState>() > 0)
						{
							list = enumerable.ToList<TIGameState>();
						}
						else if (!forceEvent)
						{
							list = new List<TIGameState>();
						}
					}
					list.Add(targets.SelectRandomWeightedItem<KeyValuePair<TIGameState, float>>((KeyValuePair<TIGameState, float> o) => o.Value, -1f, 1E-37f).Key);
				}
				int count = list.Count;
				TIGameState tigameState = null;
				int num = 0;
				Dictionary<TIGameState, TIGameState> dictionary = new Dictionary<TIGameState, TIGameState>();
				foreach (TIGameState tigameState2 in list)
				{
					if (narrativeEvent.secondaryStateType != EffectSecondaryStateType.none)
					{
						if (count > 1 && narrativeEvent.sameSecondaryForAllTargets && tigameState != null)
						{
							if (!TIEffectsState.GetEffectSecondaryStateCandidates(tigameState2, narrativeEvent.secondaryStateType, null, narrativeEvent).Contains(tigameState))
							{
								continue;
							}
						}
						else
						{
							tigameState = this.GetSecondaryTarget(narrativeEvent, tigameState2, forceEvent);
							if (tigameState == null)
							{
								continue;
							}
						}
					}
					dictionary.Add(tigameState2, tigameState);
				}
				using (Dictionary<TIGameState, TIGameState>.KeyCollection.Enumerator enumerator2 = dictionary.Keys.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						TIGameState target = enumerator2.Current;
						TIFactionState tifactionState = ((forceEvent && forceFaction != null) ? forceFaction : target.ref_faction);
						num++;
						if (num <= 1 || !(tifactionState != null) || !this.triggeredOncePerTargetEvents.ContainsKey(narrativeEvent.dataName) || !this.triggeredOncePerTargetEvents[narrativeEvent.dataName].Contains(tifactionState))
						{
							if (num == 1 || !narrativeEvent.firstTargetNotificationOnly)
							{
								if (tifactionState != null)
								{
									TINotificationQueueState.AlertNarrativeEvent(tifactionState, narrativeEvent, target, tigameState, dictionary);
									Prompt prompt = new Prompt(tifactionState, target, tigameState, "PromptAddressNarrativeEvent", 0);
									this.promptQueue.AddPrompt(prompt);
									this.pendingNarrativeEvents.Add(new PendingNarrativeEvent
									{
										dataName = narrativeEvent.dataName,
										prompt = prompt,
										allTargetsandSeconds = dictionary
									});
								}
								else
								{
									TINationState ref_nation = target.ref_nation;
									if (!(ref_nation != null))
									{
										Log.Error("Narrative event " + narrativeEvent.dataName + " could not find faction or nation to target", Array.Empty<object>());
										return;
									}
									Prompt prompt2 = new Prompt(ref_nation, target, tigameState, "PromptAddressNarrativeEvent", 0);
									this.promptQueue.AddPrompt(prompt2);
									this.pendingNarrativeEvents.Add(new PendingNarrativeEvent
									{
										dataName = narrativeEvent.dataName,
										prompt = prompt2,
										allTargetsandSeconds = dictionary
									});
								}
							}
							if (narrativeEvent.repeatable == RepeatableStatus.OncePerFaction && tifactionState != null && !this.triggeredOncePerTargetEvents[narrativeEvent.dataName].Contains(tifactionState))
							{
								this.triggeredOncePerTargetEvents[narrativeEvent.dataName].Add(tifactionState);
								if (GameStateManager.AllHumanFactions().Length >= GameStateManager.AllHumanFactions().Intersect<TIFactionState>(this.triggeredOncePerTargetEvents[narrativeEvent.dataName]).Count<TIFactionState>())
								{
									this.removedNarrativeEvents.Add(narrativeEvent.dataName);
									this.inactiveNarrativeEvents.Remove(narrativeEvent.dataName);
									this.narrativeEvents.Remove(narrativeEvent.dataName);
									this.narrativeEventsOnCooldown_months.Remove(narrativeEvent.dataName);
									this.narrativeEventsTargetSpecificCooldowns.Remove(narrativeEvent.dataName);
								}
							}
							if (narrativeEvent.target_cooldown_months > 0)
							{
								if (!this.narrativeEventsTargetSpecificCooldowns.ContainsKey(narrativeEvent.dataName))
								{
									this.narrativeEventsTargetSpecificCooldowns.Add(narrativeEvent.dataName, new List<EventStateCooldownData>());
								}
								this.narrativeEventsTargetSpecificCooldowns[narrativeEvent.dataName].Add(new EventStateCooldownData(target, (float)narrativeEvent.target_cooldown_months));
							}
							if (narrativeEvent.reqEventUnlock)
							{
								List<PriorNarrativeEventData> list2 = new List<PriorNarrativeEventData>();
								switch (narrativeEvent.targetType)
								{
								case NarrativeEventTargetType.priorActor:
									list2 = this.priorNarrativeEventData[narrativeEvent.dataName].Where<PriorNarrativeEventData>((PriorNarrativeEventData x) => x.actorState == target && !x.actorState.deleted).ToList<PriorNarrativeEventData>();
									break;
								case NarrativeEventTargetType.priorTarget:
									list2 = this.priorNarrativeEventData[narrativeEvent.dataName].Where<PriorNarrativeEventData>((PriorNarrativeEventData x) => x.selectedTarget == target && !x.selectedTarget.deleted).ToList<PriorNarrativeEventData>();
									break;
								case NarrativeEventTargetType.priorSecondary:
									list2 = this.priorNarrativeEventData[narrativeEvent.dataName].Where<PriorNarrativeEventData>((PriorNarrativeEventData x) => x.secondaryTarget == target && !x.secondaryTarget.deleted).ToList<PriorNarrativeEventData>();
									break;
								}
								List<PriorNarrativeEventData> list3 = new List<PriorNarrativeEventData>();
								switch (narrativeEvent.secondaryStateType)
								{
								case EffectSecondaryStateType.PriorEvent_Actor:
									list3 = this.priorNarrativeEventData[narrativeEvent.dataName].Where<PriorNarrativeEventData>((PriorNarrativeEventData x) => x.actorState == target && !x.actorState.deleted).ToList<PriorNarrativeEventData>();
									break;
								case EffectSecondaryStateType.PriorEvent_Target:
									list3 = this.priorNarrativeEventData[narrativeEvent.dataName].Where<PriorNarrativeEventData>((PriorNarrativeEventData x) => x.selectedTarget == target && !x.selectedTarget.deleted).ToList<PriorNarrativeEventData>();
									break;
								case EffectSecondaryStateType.PriorEvent_SecondaryTarget:
									list3 = this.priorNarrativeEventData[narrativeEvent.dataName].Where<PriorNarrativeEventData>((PriorNarrativeEventData x) => x.secondaryTarget == target && !x.secondaryTarget.deleted).ToList<PriorNarrativeEventData>();
									break;
								}
								if (list2.Count > 0 && list3.Count > 0)
								{
									list2 = list2.Intersect<PriorNarrativeEventData>(list3).ToList<PriorNarrativeEventData>();
								}
								else if (list2.Count == 0 && list3.Count > 0)
								{
									list2 = list3;
								}
								if (list2.Count > 0)
								{
									this.priorNarrativeEventData[narrativeEvent.dataName].Remove(list2.First<PriorNarrativeEventData>());
								}
							}
						}
					}
				}
			}
			if (narrativeEvent.repeatable == RepeatableStatus.OncePerCampaign)
			{
				this.narrativeEvents.Remove(narrativeEvent.dataName);
				this.removedNarrativeEvents.Add(narrativeEvent.dataName);
				this.triggeredOncePerCampaignEvents.Add(narrativeEvent.dataName);
			}
			else if (narrativeEvent.global_cooldown_months > 0 && !forceEvent)
			{
				this.narrativeEvents.Remove(narrativeEvent.dataName);
				this.narrativeEventsOnCooldown_months[narrativeEvent.dataName] = (float)narrativeEvent.global_cooldown_months;
			}
			GameControl.eventManager.TriggerEvent(new TimeEventComplete(this, narrativeEvent), "NarrativeEvent", new object[] { this });
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x00169BD8 File Offset: 0x00167DD8
		public void ExecuteNarrativeEventOption(TINarrativeEventTemplate eventTemplate, TIFactionState faction, TIGameState targetGameState, TIGameState secondaryGameState, int optionSelectedValue, Dictionary<TIGameState, TIGameState> allTargetsandSeconds, Prompt prompt)
		{
			NarrativeEventOption narrativeEventOption = eventTemplate.eventOptions[optionSelectedValue];
			NarrativeEventOutcome narrativeEventOutcome = narrativeEventOption.outcomes.SelectRandomWeightedItem<NarrativeEventOutcome>((NarrativeEventOutcome x) => x.GetModifiedWeight(faction, targetGameState, secondaryGameState), -1f, 1E-37f);
			int num = narrativeEventOption.outcomes.IndexOf(narrativeEventOutcome);
			TIResourcesCost costs = narrativeEventOutcome.GetCosts(targetGameState);
			if (costs != null)
			{
				List<ResourceValue> resourceCosts = costs.resourceCosts;
				int? num2 = ((resourceCosts != null) ? new int?(resourceCosts.Count) : null);
				int num3 = 0;
				if ((num2.GetValueOrDefault() > num3) & (num2 != null))
				{
					costs.PayCost(faction, "Narrative Event");
				}
			}
			TIProjectTemplate projectGranted = narrativeEventOutcome.projectGranted;
			if (projectGranted != null)
			{
				faction.OnProjectComplete(projectGranted, -1, false, false);
			}
			TIOrgTemplate orgGranted = narrativeEventOutcome.orgGranted;
			if (orgGranted != null)
			{
				faction.CreateOrTransferOrgToFactionPool(orgGranted, true);
			}
			foreach (TINarrativeEventTemplate tinarrativeEventTemplate in narrativeEventOutcome.eventsToAdd)
			{
				if (this.EventConditionsMet(tinarrativeEventTemplate) && !this.narrativeEvents.ContainsKey(tinarrativeEventTemplate.dataName) && !this.inactiveNarrativeEvents.Contains(tinarrativeEventTemplate.dataName))
				{
					this.inactiveNarrativeEvents.Add(tinarrativeEventTemplate.dataName);
					if (tinarrativeEventTemplate.ShouldCacheEventData)
					{
						if (!this.priorNarrativeEventData.ContainsKey(tinarrativeEventTemplate.dataName))
						{
							this.priorNarrativeEventData.Add(tinarrativeEventTemplate.dataName, new List<PriorNarrativeEventData>());
						}
						this.priorNarrativeEventData[tinarrativeEventTemplate.dataName].Add(new PriorNarrativeEventData(eventTemplate, faction, targetGameState, secondaryGameState, allTargetsandSeconds));
					}
				}
			}
			foreach (TINarrativeEventTemplate tinarrativeEventTemplate2 in narrativeEventOutcome.eventsToRemove)
			{
				if (this.narrativeEvents.ContainsKey(tinarrativeEventTemplate2.dataName))
				{
					this.narrativeEvents.Remove(tinarrativeEventTemplate2.dataName);
					this.removedNarrativeEvents.Add(tinarrativeEventTemplate2.dataName);
				}
				this.inactiveNarrativeEvents.Remove(tinarrativeEventTemplate2.dataName);
				if (this.priorNarrativeEventData.ContainsKey(eventTemplate.dataName))
				{
					this.priorNarrativeEventData.Remove(eventTemplate.dataName);
				}
			}
			foreach (TIEffectTemplate tieffectTemplate in narrativeEventOutcome.effectTemplates)
			{
				if (eventTemplate.firstTargetNotificationOnly)
				{
					using (Dictionary<TIGameState, TIGameState>.KeyCollection.Enumerator enumerator3 = allTargetsandSeconds.Keys.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							TIGameState tigameState = enumerator3.Current;
							TIEffectsState.AddEffect(tieffectTemplate, faction, tigameState, allTargetsandSeconds[tigameState], "");
						}
						continue;
					}
				}
				TIEffectsState.AddEffect(tieffectTemplate, faction, targetGameState, secondaryGameState, "");
			}
			TINotificationQueueState.LogNarrativeEventResolution(faction, targetGameState, secondaryGameState, eventTemplate, optionSelectedValue, num, eventTemplate.ReportOutcome(narrativeEventOption, narrativeEventOutcome, faction, targetGameState, secondaryGameState));
			foreach (TIEffectTemplate tieffectTemplate2 in narrativeEventOutcome.delayedEffectTemplates)
			{
				if (eventTemplate.firstTargetNotificationOnly)
				{
					using (Dictionary<TIGameState, TIGameState>.KeyCollection.Enumerator enumerator3 = allTargetsandSeconds.Keys.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							TIGameState tigameState2 = enumerator3.Current;
							TIEffectsState.AddEffect(tieffectTemplate2, faction, tigameState2, allTargetsandSeconds[tigameState2], "");
						}
						continue;
					}
				}
				TIEffectsState.AddEffect(tieffectTemplate2, faction, targetGameState, secondaryGameState, "");
			}
			TIGlobalValuesState.ClearNarrativeEvent(prompt);
		}

		// Token: 0x06003BCD RID: 15309 RVA: 0x0016A040 File Offset: 0x00168240
		public void ExecuteNarrativeEventOption(TINarrativeEventTemplate eventTemplate, TINationState nation, TIGameState targetGameState, TIGameState secondaryGameState, int optionSelectedValue, Dictionary<TIGameState, TIGameState> allTargetsandSeconds, Prompt prompt)
		{
			NarrativeEventOption narrativeEventOption = eventTemplate.eventOptions[optionSelectedValue];
			NarrativeEventOutcome narrativeEventOutcome = narrativeEventOption.outcomes.SelectRandomWeightedItem<NarrativeEventOutcome>((NarrativeEventOutcome x) => x.GetModifiedWeight(null, targetGameState, secondaryGameState), -1f, 1E-37f);
			int num = narrativeEventOption.outcomes.IndexOf(narrativeEventOutcome);
			foreach (TINarrativeEventTemplate tinarrativeEventTemplate in narrativeEventOutcome.eventsToAdd)
			{
				if (this.EventConditionsMet(tinarrativeEventTemplate) && !this.narrativeEvents.ContainsKey(tinarrativeEventTemplate.dataName) && !this.inactiveNarrativeEvents.Contains(tinarrativeEventTemplate.dataName))
				{
					this.inactiveNarrativeEvents.Add(tinarrativeEventTemplate.dataName);
					if (tinarrativeEventTemplate.ShouldCacheEventData)
					{
						if (!this.priorNarrativeEventData.ContainsKey(tinarrativeEventTemplate.dataName))
						{
							this.priorNarrativeEventData.Add(tinarrativeEventTemplate.dataName, new List<PriorNarrativeEventData>());
						}
						this.priorNarrativeEventData[tinarrativeEventTemplate.dataName].Add(new PriorNarrativeEventData(eventTemplate, nation, targetGameState, secondaryGameState, allTargetsandSeconds));
					}
				}
			}
			foreach (TINarrativeEventTemplate tinarrativeEventTemplate2 in narrativeEventOutcome.eventsToRemove)
			{
				if (this.narrativeEvents.ContainsKey(tinarrativeEventTemplate2.dataName))
				{
					this.narrativeEvents.Remove(tinarrativeEventTemplate2.dataName);
					this.removedNarrativeEvents.Add(tinarrativeEventTemplate2.dataName);
				}
				this.inactiveNarrativeEvents.Remove(tinarrativeEventTemplate2.dataName);
				if (this.priorNarrativeEventData.ContainsKey(eventTemplate.dataName))
				{
					this.priorNarrativeEventData.Remove(eventTemplate.dataName);
				}
			}
			foreach (TIEffectTemplate tieffectTemplate in narrativeEventOutcome.effectTemplates)
			{
				TIEffectsState.AddEffect(tieffectTemplate, null, targetGameState, secondaryGameState, "");
			}
			TINotificationQueueState.LogNarrativeEventResolution(nation, targetGameState, secondaryGameState, eventTemplate, optionSelectedValue, num, eventTemplate.ReportOutcome(narrativeEventOption, narrativeEventOutcome, null, targetGameState, secondaryGameState));
			foreach (TIEffectTemplate tieffectTemplate2 in narrativeEventOutcome.delayedEffectTemplates)
			{
				TIEffectsState.AddEffect(tieffectTemplate2, null, targetGameState, secondaryGameState, "");
			}
			TIGlobalValuesState.ClearNarrativeEvent(prompt);
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x0016A31C File Offset: 0x0016851C
		public void CleanUpOrgs()
		{
			List<TIOrgState> list = (from x in GameStateManager.IterateByClass<TIOrgState>(false)
				where x.factionOrbit == null && x.template.randomized
				select x).ToList<TIOrgState>();
			int num = list.Count<TIOrgState>() - 50;
			List<TIOrgState> list2 = new List<TIOrgState>();
			for (int i = 0; i < num; i++)
			{
				TIOrgState tiorgState = list.SelectRandomWeightedItem<TIOrgState>((TIOrgState x) => (float)(4 - x.tier), -1f, 1E-37f);
				list2.Add(tiorgState);
				list.Remove(tiorgState);
			}
			foreach (TIOrgState tiorgState2 in list2)
			{
				tiorgState2.ArchiveState(true);
				GameStateManager.RemoveGameState<TIOrgState>(tiorgState2.ID, false);
			}
		}

		// Token: 0x06003BCF RID: 15311 RVA: 0x0016A404 File Offset: 0x00168604
		public TIWarState InitiateWarFromStart(TIWarState war, TINationState attacker, TINationState defender, List<TINationState> attackingAlliance, List<TINationState> defendingAlliance)
		{
			war.SetWarData(attacker, defender, attackingAlliance, defendingAlliance, TITimeState.Now());
			Dictionary<TINationState, float> dictionary = war.cohesionGainByNation;
			TINationState tinationState = attacker;
			dictionary[tinationState] += TemplateManager.global.cohesionGainFromDeclaringWarOnOldRival;
			attackingAlliance.ForEach(delegate(TINationState x)
			{
				Dictionary<TINationState, float> cohesionGainByNation = war.cohesionGainByNation;
				cohesionGainByNation[x] += ((x != attacker) ? TemplateManager.global.cohesionGainFromAnsweringAllyCallToOffensiveWar : 0f);
			});
			dictionary = war.cohesionGainByNation;
			tinationState = defender;
			dictionary[tinationState] += TemplateManager.global.cohesionGainFromBeingTargetOfWar;
			defendingAlliance.ForEach(delegate(TINationState x)
			{
				Dictionary<TINationState, float> cohesionGainByNation2 = war.cohesionGainByNation;
				cohesionGainByNation2[x] += ((x != defender) ? TemplateManager.global.cohesionGainFromAnsweringAllyCallToDefensiveWar : 0f);
			});
			this.interstateWars.Add(war);
			return war;
		}

		// Token: 0x06003BD0 RID: 15312 RVA: 0x0016A4E4 File Offset: 0x001686E4
		public TIWarState InitiateWar(TINationState attacker, TINationState defender, List<TINationState> attackingAlliance, List<TINationState> defendingAlliance)
		{
			TIWarState tiwarState = GameStateManager.CreateNewGameState<TIWarState>();
			tiwarState.SetWarData(attacker, defender, attackingAlliance, defendingAlliance, TITimeState.Now());
			this.interstateWars.Add(tiwarState);
			return tiwarState;
		}

		// Token: 0x06003BD1 RID: 15313 RVA: 0x0016A514 File Offset: 0x00168714
		public TIWarState FindWarByInitiators(TINationState attacker, TINationState defender)
		{
			return this.interstateWars.FirstOrDefault<TIWarState>((TIWarState x) => x.attacker == attacker && x.defender == defender);
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x0016A54C File Offset: 0x0016874C
		public void DeleteWar(TIWarState war)
		{
			this.interstateWars.Remove(war);
			foreach (TINationState tinationState in war.attackingAlliance)
			{
				foreach (TINationState tinationState2 in war.defendingAlliance)
				{
					tinationState.SyncWarCount(tinationState2);
					tinationState2.SyncWarCount(tinationState);
				}
			}
			war.ArchiveState(true);
			GameStateManager.RemoveGameState<TIWarState>(war.ID, false);
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x0016A5F8 File Offset: 0x001687F8
		public static void AgglomerateAllWars()
		{
			foreach (TIWarState tiwarState in TIGlobalValuesState.GlobalValues.interstateWars.OrderBy<TIWarState, TIDateTime>((TIWarState x) => x.startDate).ToList<TIWarState>())
			{
				if (TIGameState.Valid(tiwarState) && !tiwarState.archived)
				{
					tiwarState.AgglomerateDuplicateWars();
				}
			}
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x0016A688 File Offset: 0x00168888
		public void CheckGlobalMilestone(GlobalMilestone milestoneToCheck, TIFactionState faction, TIGameState locationOfAchievement)
		{
			if ((faction == null || faction.IsActiveHumanFaction) && !this.globalMilestones.ContainsKey(milestoneToCheck) && milestoneToCheck != GlobalMilestone.none)
			{
				this.globalMilestones.Add(milestoneToCheck, faction);
				if (faction != null)
				{
					List<ResourceValue> list = new List<ResourceValue>();
					if (this.globalMilestoneRewards.ContainsKey(milestoneToCheck))
					{
						list = this.globalMilestoneRewards[milestoneToCheck];
					}
					TINotificationQueueState.LogGlobalMilestoneComplete(faction, milestoneToCheck, locationOfAchievement, list);
					foreach (ResourceValue resourceValue in list)
					{
						faction.AddToCurrentResource(resourceValue.value, resourceValue.resource, true, "Global Milestone");
					}
					GameControl.eventManager.TriggerEvent(new FactionResourcesUpdated(faction), null, new object[] { faction });
				}
			}
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x0016A770 File Offset: 0x00168970
		public void CheckGlobalMilestoneOnHabFounding(TIHabState hab, bool createdFromTemplate)
		{
			if (hab.IsBase && !hab.faction.IsAlienFaction && !hab.coreModule.moduleTemplate.automated)
			{
				TIFactionState tifactionState = (createdFromTemplate ? null : hab.faction);
				GlobalMilestone globalMilestone = GlobalMilestone.none;
				if (hab.habSite.parentBody == GameStateManager.Luna())
				{
					globalMilestone = GlobalMilestone.FirstBaseOnLuna;
				}
				else if (hab.habSite.parentBody == GameStateManager.Mars())
				{
					globalMilestone = GlobalMilestone.FirstBaseOnMars;
				}
				else if (hab.habSite.parentBody.objectType == SpaceObjectType.Asteroid || hab.habSite.parentBody == GameStateManager.Ceres())
				{
					globalMilestone = GlobalMilestone.FirstAsteroidBase;
				}
				else
				{
					TISpaceObjectState getSunOrbitingRelatedObject = hab.GetSunOrbitingRelatedObject;
					if (getSunOrbitingRelatedObject == GameStateManager.Mercury())
					{
						globalMilestone = GlobalMilestone.FirstMercuryBase;
					}
					else if (getSunOrbitingRelatedObject == GameStateManager.Jupiter())
					{
						globalMilestone = GlobalMilestone.FirstJupiterSystemBase;
					}
					else if (getSunOrbitingRelatedObject == GameStateManager.Saturn())
					{
						globalMilestone = GlobalMilestone.FirstSaturnSystemBase;
					}
					else if (getSunOrbitingRelatedObject == GameStateManager.Uranus())
					{
						globalMilestone = GlobalMilestone.FirstUranusSystemBase;
					}
					else if (getSunOrbitingRelatedObject == GameStateManager.Neptune())
					{
						globalMilestone = GlobalMilestone.FirstNeptuneSystemBase;
					}
					else if (GameStateManager.KuiperBeltObjects(true).Contains(getSunOrbitingRelatedObject))
					{
						globalMilestone = GlobalMilestone.FirstKuiperBeltObjectBase;
					}
				}
				this.CheckGlobalMilestone(globalMilestone, tifactionState, hab);
			}
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x0016A89C File Offset: 0x00168A9C
		public void SaveStartSettings()
		{
			if (!this.savedInit)
			{
				this.tutorialMode = GameControl.control.startupTutorialActive;
				this.startDifficulty = GameControl.control.startupDifficulty;
				this.savedInit = true;
			}
			TIGlobalValuesState.isTutorialActive = this.tutorialMode;
			this.difficulty = this.startDifficulty;
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06003BD7 RID: 15319 RVA: 0x0016A8EF File Offset: 0x00168AEF
		public static bool CanDisableFactions
		{
			get
			{
				return TIGlobalValuesState.Customizations.canDisableFactions;
			}
		}

		// Token: 0x06003BD8 RID: 15320 RVA: 0x0016A8FB File Offset: 0x00168AFB
		public static float GetResearchSpeedModifier()
		{
			return TIGlobalValuesState.Customizations.researchSpeedMultiplier;
		}

		// Token: 0x06003BD9 RID: 15321 RVA: 0x0016A907 File Offset: 0x00168B07
		public static float GetAlienProgressionModifiedDuration_years_exact()
		{
			return TITimeState.CampaignDuration_years_Exact() * TIGlobalValuesState.Customizations.alienProgressionSpeed;
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x0016A919 File Offset: 0x00168B19
		public static float GetGlobalMineProductivityModifier()
		{
			return TIGlobalValuesState.Customizations.miningProductivityMultiplier;
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x0016A928 File Offset: 0x00168B28
		public static float GetHabModuleConstructionTimeSettingsModifier(TIFactionState faction)
		{
			if (GameControl.control.activePlayer == faction)
			{
				return 1f / GameStateManager.GlobalValues().scenarioCustomizations.habConstructionSpeedPlayer;
			}
			if (faction.IsAlienFaction)
			{
				return 1f / GameStateManager.GlobalValues().scenarioCustomizations.habConstructionSpeedAlien;
			}
			return 1f / GameStateManager.GlobalValues().scenarioCustomizations.habConstructionSpeedHumanAI;
		}

		// Token: 0x06003BDC RID: 15324 RVA: 0x0016A990 File Offset: 0x00168B90
		public static float GetShipConstructionTimeSettingsModifier(TIFactionState faction)
		{
			if (GameControl.control.activePlayer == faction)
			{
				return 1f / GameStateManager.GlobalValues().scenarioCustomizations.shipConstructionSpeedPlayer;
			}
			if (faction.IsAlienFaction)
			{
				return 1f / GameStateManager.GlobalValues().scenarioCustomizations.shipConstructionSpeedAlien;
			}
			return 1f / GameStateManager.GlobalValues().scenarioCustomizations.shipConstructionSpeedHumanAI;
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x0016A9F8 File Offset: 0x00168BF8
		public static float GetMiningRateSettingsModifier(TIFactionState faction)
		{
			if (GameControl.control.activePlayer == faction)
			{
				return GameStateManager.GlobalValues().scenarioCustomizations.miningRatePlayer;
			}
			if (faction.IsAlienFaction)
			{
				return GameStateManager.GlobalValues().scenarioCustomizations.miningRateAlien;
			}
			return GameStateManager.GlobalValues().scenarioCustomizations.miningRateHumanAI;
		}

		// Token: 0x0400256A RID: 9578
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x0400256B RID: 9579
		public Dictionary<FactionResource, float> resourceMarketValues;

		// Token: 0x0400256F RID: 9583
		public float[] pastEarthAtmosphericCO2_ppm = new float[12];

		// Token: 0x04002570 RID: 9584
		public float[] pastEarthAtmosphericCH4_ppm = new float[12];

		// Token: 0x04002571 RID: 9585
		public float[] pastEarthAtmosphericN2O_ppm = new float[12];

		// Token: 0x04002576 RID: 9590
		public bool globalSeaLevelRise1Triggered;

		// Token: 0x04002577 RID: 9591
		public bool globalSeaLevelRise2Triggered;

		// Token: 0x04002578 RID: 9592
		public bool endOfOil;

		// Token: 0x04002579 RID: 9593
		public Dictionary<GHGSources, double> CO2SourcesRecord_ppm;

		// Token: 0x0400257A RID: 9594
		public Dictionary<GHGSources, double> CH4SourcesRecord_ppm;

		// Token: 0x0400257B RID: 9595
		public Dictionary<GHGSources, double> N2OSourcesRecord_ppm;

		// Token: 0x04002581 RID: 9601
		[fsIgnore]
		public TIRegionState SuezRegion;

		// Token: 0x04002582 RID: 9602
		[fsIgnore]
		public TIRegionState PanamaRegion;

		// Token: 0x04002583 RID: 9603
		[fsIgnore]
		public TIRegionState TurkishStraitRegion;

		// Token: 0x04002584 RID: 9604
		public ScenarioCustomizations scenarioCustomizations;

		// Token: 0x04002585 RID: 9605
		public List<NuclearExchange> currentNuclearExchanges;

		// Token: 0x04002586 RID: 9606
		public static bool isTutorialActive;

		// Token: 0x04002587 RID: 9607
		private GameTimeManager gameTime;

		// Token: 0x04002588 RID: 9608
		public List<string> inactiveNarrativeEvents;

		// Token: 0x04002589 RID: 9609
		public Dictionary<string, float> narrativeEvents;

		// Token: 0x0400258A RID: 9610
		public Dictionary<string, float> narrativeEventsOnCooldown_months;

		// Token: 0x0400258B RID: 9611
		public Dictionary<string, List<EventStateCooldownData>> narrativeEventsTargetSpecificCooldowns;

		// Token: 0x0400258C RID: 9612
		public List<string> triggeredOncePerCampaignEvents;

		// Token: 0x0400258D RID: 9613
		public Dictionary<string, List<TIFactionState>> triggeredOncePerTargetEvents;

		// Token: 0x0400258E RID: 9614
		public Dictionary<string, List<PriorNarrativeEventData>> priorNarrativeEventData;

		// Token: 0x0400258F RID: 9615
		public List<string> altWeightConditionTriggered;

		// Token: 0x04002590 RID: 9616
		public List<string> removedNarrativeEvents;

		// Token: 0x04002591 RID: 9617
		public List<PendingNarrativeEvent> pendingNarrativeEvents;

		// Token: 0x04002592 RID: 9618
		public List<TIWarState> interstateWars;

		// Token: 0x04002596 RID: 9622
		public bool moddingActive;

		// Token: 0x04002597 RID: 9623
		public bool moddingUsedAnytime;

		// Token: 0x04002598 RID: 9624
		public int currentTechSort;

		// Token: 0x04002599 RID: 9625
		public bool techSortAscend = true;

		// Token: 0x0400259A RID: 9626
		public int currentProjectSort;

		// Token: 0x0400259B RID: 9627
		public bool projectSortAscend = true;

		// Token: 0x0400259C RID: 9628
		public bool projectSortShowObsolete = true;

		// Token: 0x0400259D RID: 9629
		public bool fleetScreenClassShowObsolete = true;

		// Token: 0x0400259E RID: 9630
		public bool habQuickBuildToggle;

		// Token: 0x0400259F RID: 9631
		public bool habQuickBuildWithBoostToggle;

		// Token: 0x040025A0 RID: 9632
		public bool showFinderCouncilors = true;

		// Token: 0x040025A1 RID: 9633
		public bool showFinderArmies = true;

		// Token: 0x040025A2 RID: 9634
		public bool showFinderHabs = true;

		// Token: 0x040025A3 RID: 9635
		public bool showFinderFleets = true;

		// Token: 0x040025A4 RID: 9636
		public Dictionary<GlobalMilestone, TIFactionState> globalMilestones;

		// Token: 0x040025A5 RID: 9637
		public int alienInvaderArmies;

		// Token: 0x040025A6 RID: 9638
		private TIPromptQueueState promptQueue;

		// Token: 0x040025A7 RID: 9639
		private TITimeState timeState;

		// Token: 0x040025A8 RID: 9640
		[SerializeField]
		private float baselineUnnormalizedSpaceCombatValue = -1f;

		// Token: 0x040025A9 RID: 9641
		private static float baselineUnnormalizedSpaceCombatValue_Static = -1f;

		// Token: 0x040025AC RID: 9644
		[fsIgnore]
		public List<string> councilorAppearanceTemplatesInUse = new List<string>();

		// Token: 0x040025AF RID: 9647
		[fsIgnore]
		public Dictionary<FactionIdeology, TIFactionIdeologyTemplate> ideologyTemplateLookup = new Dictionary<FactionIdeology, TIFactionIdeologyTemplate>();

		// Token: 0x040025B0 RID: 9648
		public static bool isSpaceCombatEnabled = false;

		// Token: 0x040025B1 RID: 9649
		[fsIgnore]
		public Dictionary<FactionIdeology, Dictionary<FactionIdeology, float>> ideologyDistanceGrid = new Dictionary<FactionIdeology, Dictionary<FactionIdeology, float>>();

		// Token: 0x040025B2 RID: 9650
		[fsIgnore]
		public float worstCasePublicOpinionDispersal;

		// Token: 0x040025B3 RID: 9651
		public const float preindustrialCO2_ppm = 280f;

		// Token: 0x040025B4 RID: 9652
		public const float preindustrialCH4_ppm = 0.7f;

		// Token: 0x040025B5 RID: 9653
		public const float preindustrialN2O_ppm = 0.27f;

		// Token: 0x040025B6 RID: 9654
		public const float safeAtmosphericCO2_ppm = 325.68f;

		// Token: 0x040025B7 RID: 9655
		public const float safeAtmosphericCH4_ppm = 1.3f;

		// Token: 0x040025B8 RID: 9656
		public const float safeAtmosphericN2O_ppm = 0.29f;

		// Token: 0x040025B9 RID: 9657
		public const float safeAtmosphericGICs_ppm = 0f;

		// Token: 0x040025BA RID: 9658
		public const float CH4_relativeImpact = 21f;

		// Token: 0x040025BB RID: 9659
		public const float N2O_relativeImpact = 289f;

		// Token: 0x040025BC RID: 9660
		private const float anomalyFactor = 94.5f;

		// Token: 0x040025BD RID: 9661
		public const float aerosolsFromNukeBarrage_ppm = 0.00777f;

		// Token: 0x040025BE RID: 9662
		public const float aerosolsFromSingleNuke_ppm = 7.77E-05f;

		// Token: 0x040025BF RID: 9663
		public const float aerosolsForCloudCover_ppm = 0.01f;

		// Token: 0x040025C0 RID: 9664
		public const float xenoformingFullCoverageCO2AnnualConsumption_ppm = 3.45f;

		// Token: 0x040025C1 RID: 9665
		public const float globalSeaLevelRise1_cm = 61f;

		// Token: 0x040025C2 RID: 9666
		public const float globalSeaLevelRise2_cm = 305f;

		// Token: 0x040025C3 RID: 9667
		public const float MeltPerCAnomaly = 0.017f;

		// Token: 0x040025C4 RID: 9668
		private int minEventsPerMonth = (TIGlobalValuesState.Customizations.usingCustomizations ? Mathf.Max(0, TIGlobalValuesState.Customizations.averageMonthlyEvents - TemplateManager.global.randomEventsPerMonthVariability) : 3);

		// Token: 0x040025C5 RID: 9669
		private int maxEventsPerMonth = (TIGlobalValuesState.Customizations.usingCustomizations ? (TIGlobalValuesState.Customizations.averageMonthlyEvents + TemplateManager.global.randomEventsPerMonthVariability) : 7);

		// Token: 0x040025C6 RID: 9670
		private Dictionary<GlobalMilestone, List<ResourceValue>> globalMilestoneRewards = new Dictionary<GlobalMilestone, List<ResourceValue>>
		{
			{
				GlobalMilestone.FirstMercuryBase,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 500f),
					new ResourceValue(FactionResource.Influence, 100f)
				}
			},
			{
				GlobalMilestone.FirstBaseOnLuna,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 200f),
					new ResourceValue(FactionResource.Influence, 100f)
				}
			},
			{
				GlobalMilestone.FirstBaseOnMars,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 500f),
					new ResourceValue(FactionResource.Influence, 200f)
				}
			},
			{
				GlobalMilestone.FirstAsteroidBase,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 500f),
					new ResourceValue(FactionResource.Influence, 100f)
				}
			},
			{
				GlobalMilestone.FirstJupiterSystemBase,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 1000f),
					new ResourceValue(FactionResource.Influence, 200f)
				}
			},
			{
				GlobalMilestone.FirstSaturnSystemBase,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 1000f),
					new ResourceValue(FactionResource.Influence, 100f)
				}
			},
			{
				GlobalMilestone.FirstUranusSystemBase,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 500f),
					new ResourceValue(FactionResource.Influence, 100f)
				}
			},
			{
				GlobalMilestone.FirstNeptuneSystemBase,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 500f),
					new ResourceValue(FactionResource.Influence, 100f)
				}
			},
			{
				GlobalMilestone.FirstKuiperBeltObjectBase,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Research, 1000f),
					new ResourceValue(FactionResource.Influence, 200f)
				}
			},
			{
				GlobalMilestone.FirstWarship,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Influence, 200f)
				}
			},
			{
				GlobalMilestone.FirstSpaceCombatVictoryAgainstAliens,
				new List<ResourceValue>
				{
					new ResourceValue(FactionResource.Influence, 500f)
				}
			}
		};

		// Token: 0x040025C7 RID: 9671
		public bool savedInit;

		// Token: 0x040025C8 RID: 9672
		public bool tutorialMode;

		// Token: 0x040025C9 RID: 9673
		public int startDifficulty;
	}
}
