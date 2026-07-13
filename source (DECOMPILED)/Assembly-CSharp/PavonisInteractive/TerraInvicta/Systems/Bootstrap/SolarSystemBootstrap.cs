using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Systems.UI;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Entities;
using UnityEngine;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Systems.Bootstrap
{
	// Token: 0x020009B0 RID: 2480
	public class SolarSystemBootstrap : IInitializable
	{
		// Token: 0x06005D57 RID: 23895 RVA: 0x002BF061 File Offset: 0x002BD261
		public void Initialize()
		{
			Application.targetFrameRate = TemplateManager.global.targetFrameRate;
			GameControl.control.loadStartTimeStamp = Time.realtimeSinceStartup;
			Log.Time("<color=#00cc00>LoadTime:</color> Solar System Bootstrap:", delegate
			{
				GameControl.control.StartCoroutine(this.LoadGame());
			}, true, true);
		}

		// Token: 0x06005D58 RID: 23896 RVA: 0x002BF099 File Offset: 0x002BD299
		private IEnumerator LoadGame()
		{
			GameStateManager.ClearAllGameStates();
			SolarSystemBootstrap.ClearStaticData();
			bool loadingSave = !string.IsNullOrEmpty(this.savefile);
			DiContainer container = SolarSystemInstaller.container;
			if (!GameControl.control.skirmishMode)
			{
				TemplateManager.ClearAllTemplates();
				container.Resolve<TemplateManager>().Initialize(Application.streamingAssetsPath + "/Templates");
			}
			foreach (ScriptBehaviourManager scriptBehaviourManager in World.Active.BehaviourManagers)
			{
				container.Inject(scriptBehaviourManager);
				ComponentSystemBase componentSystemBase = scriptBehaviourManager as ComponentSystemBase;
				if (componentSystemBase != null)
				{
					componentSystemBase.Enabled = false;
				}
			}
			yield return null;
			GameControl.control.UpdateLoading(10f);
			GameControl.control._assetLoader = this.assetLoader;
			GameControl.assetLoader.Initialize();
			GameControl.control.LoadLoadingIllustration();
			if (!loadingSave)
			{
				TIUtilities.InitRandom(478154);
			}
			List<TIGameState> list = new List<TIGameState>();
			if (loadingSave)
			{
				bool success = false;
				Log.Info("Loading gamestates from " + this.savefile, Array.Empty<object>());
				Log.Time("<color=#00cc00>LoadTime:</color> Load Gamestates from save", delegate
				{
					success = GameStateManager.LoadAllGameStates(this.savefile);
				}, true, true);
				if (GameStateManager.FindGameState<TIMetadataState>() == null)
				{
					GameStateManager.CreateNewGameState<TIMetadataState>();
				}
				if (success && (string.IsNullOrEmpty(GameStateManager.Time().masterMetaTemplateName) || string.IsNullOrEmpty(GameStateManager.Time().scenarioMetaTemplateName)))
				{
					Log.Info("Save repair to add scenario ID", Array.Empty<object>());
					GameStateManager.Time().SetMasterMetaTemplate("FullScenario", "ModernScenario");
				}
				GameControl.control.SetScenarioMetaTemplate(GameStateManager.Time().scenarioMetaTemplateName);
				if (!success)
				{
					goto IL_04A2;
				}
				List<string> list2 = (from x in GameStateManager.IterateByClass<TIRegionState>(false)
					select x.templateName).ToList<string>();
				using (List<TIDataTemplate>.Enumerator enumerator2 = TIMetaTemplate.GetTemplatesOfTypeFromMeta(GameStateManager.Time().scenarioMetaTemplateName, typeof(TIRegionTemplate)).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						TIDataTemplate tidataTemplate = enumerator2.Current;
						if (!list2.Contains(tidataTemplate.dataName))
						{
							Log.Info("Adding Region: " + tidataTemplate.dataName, Array.Empty<object>());
							TIGameState tigameState = tidataTemplate.CreateGameState();
							if (!Error.IsNull<TIGameState>(tigameState, "Failed to create GameState for {0} {1}", new object[]
							{
								typeof(TIRegionTemplate),
								tidataTemplate.dataName
							}))
							{
								tigameState.exists = true;
								tigameState.InitWithTemplate(tidataTemplate);
								list.Add(tigameState);
							}
						}
					}
					goto IL_04A2;
				}
			}
			if (this.scenario == null)
			{
				if (Application.isEditor)
				{
					this.scenario = new TestScenario();
					Log.Info("Loading " + this.scenario.GetType().Name, Array.Empty<object>());
				}
				else
				{
					Log.Error("No Scenario", Array.Empty<object>());
				}
			}
			else
			{
				Log.Info("Loading " + this.scenario.GetType().Name, Array.Empty<object>());
			}
			if (this.scenario == null)
			{
				throw new Exception("Cannot load , no save or scenario provided.");
			}
			if (GameStateManager.FindGameState<TIMetadataState>() == null)
			{
				GameStateManager.CreateNewGameState<TIMetadataState>();
			}
			string text = string.Empty;
			foreach (string text2 in this.scenario.scenarioTemplate.templateNames)
			{
				TIMetaTemplate timetaTemplate = TemplateManager.Find<TIMetaTemplate>(text2, false);
				if (timetaTemplate != null && timetaTemplate.newCampaignOptionCategory == "Scenario")
				{
					text = text2;
					break;
				}
			}
			GameControl.control.SetScenarioMetaTemplate(text);
			this.scenario.Initialize();
			GameStateManager.Time().SetMasterMetaTemplate(this.scenario.scenarioTemplateName, text);
			foreach (TIBilateralTemplate tibilateralTemplate in from x in TemplateManager.IterateByClass<TIBilateralTemplate>(true)
				where x.BilateralIsInScenario()
				select x)
			{
				tibilateralTemplate.CheckToCreateGameState();
			}
			IL_04A2:
			if (!GameStateManager.IsValid())
			{
				yield break;
			}
			TemplateManager.InitializeStaticManagers();
			GameControl.LoadGlobalGameStates();
			World.Active.GetExistingManager<GameTimeManager>().Initialize();
			foreach (TINationState tinationState in GameStateManager.IterateByClass<TINationState>(false).ToList<TINationState>())
			{
				if (!TIGameState.Valid(tinationState) || (!tinationState.extant && tinationState.template == null))
				{
					GameStateManager.RemoveGameState<TINationState>(tinationState.ID, false);
				}
			}
			foreach (TISpaceBodyState tispaceBodyState in GameStateManager.IterateByClass<TISpaceBodyState>(false))
			{
				tispaceBodyState.nations.RemoveAll((TINationState x) => !TIGameState.Valid(x));
			}
			foreach (TIControlPoint ticontrolPoint in GameStateManager.IterateByClass<TIControlPoint>(false).ToList<TIControlPoint>())
			{
				if (!TIGameState.Valid(ticontrolPoint.nation))
				{
					GameStateManager.RemoveGameState<TIControlPoint>(ticontrolPoint.ID, false);
				}
			}
			Log.Time("<color=#00cc00>LoadTime:</color> PostGlobalInit2", delegate
			{
				foreach (TIGameState tigameState3 in from x in GameStateManager.IterateByClass<TIGameState>(true)
					orderby x is TIFactionState descending
					select x)
				{
					tigameState3.PostGlobalGameStateCreateInit_2();
				}
			}, true, true);
			this.playerManager.Initialize();
			if (loadingSave)
			{
				TIFactionState tifactionState = null;
				foreach (TIPlayerState tiplayerState in GameStateManager.IterateByClass<TIPlayerState>(false))
				{
					if (!tiplayerState.isAI)
					{
						tifactionState = tiplayerState.faction;
						break;
					}
				}
				GameControl.SetActivePlayer(tifactionState);
				using (List<TIGameState>.Enumerator enumerator9 = list.GetEnumerator())
				{
					while (enumerator9.MoveNext())
					{
						TIGameState tigameState2 = enumerator9.Current;
						(tigameState2 as TIRegionState).InitializePostCampaignCreation();
					}
					goto IL_06A9;
				}
			}
			GameControl.SetActivePlayer(GameStateManager.FindByTemplate<TIFactionState>(this.scenario.activePlayerFaction.dataName, false));
			IL_06A9:
			Log.Time("<color=#00cc00>LoadTime:</color> CalculateHabStats", delegate
			{
				TIHabSiteState.Statistics.Recalculate();
			}, true, true);
			GameControl.spaceCombat.ResetCombatManager();
			GameControl.spaceCombat.SetupEventListener();
			CanvasManager canvasManager = World.Active.GetExistingManager<CanvasManager>();
			GameControl.control._canvasStack = canvasManager;
			yield return null;
			GameControl.control.UpdateLoading(20f);
			canvasManager.Initialize();
			if (!GameControl.control.skirmishMode)
			{
				GameControl.control.LoadLoadingIllustration();
			}
			yield return null;
			GameControl.control.UpdateLoading(30f);
			Log.Time("<color=#00cc00>LoadTime:</color> PostCanvasInit3", delegate
			{
				foreach (TIGameState tigameState4 in GameStateManager.IterateByClass<TIGameState>(true))
				{
					tigameState4.PostCanvasManagerCreateInit_3();
				}
			}, true, true);
			Log.Time("<color=#00cc00>LoadTime:</color> Initialize Nations", delegate
			{
				this.InitializeNations();
			}, true, true);
			Log.Time("<color=#00cc00>LoadTime:</color> Initialize Factions", delegate
			{
				this.InitializeFactions();
			}, true, true);
			List<TIGameState> gameStates = GameStateManager.IterateByClass<TIGameState>(true).ToList<TIGameState>();
			Log.Time("<color=#00cc00>LoadTime:</color> PostInit4", delegate
			{
				foreach (TIGameState tigameState5 in gameStates)
				{
					tigameState5.PostInitializationInit_4();
				}
			}, true, true);
			gameStates = GameStateManager.IterateByClass<TIGameState>(true).ToList<TIGameState>();
			Log.Time("<color=#00cc00>LoadTime:</color> PostStartUpInit5", delegate
			{
				foreach (TIGameState tigameState6 in gameStates)
				{
					tigameState6.PostAllStartUpInit_5();
				}
			}, true, true);
			Log.Time("<color=#00cc00>LoadTime:</color> ViewControlInit", delegate
			{
				this.viewControl.Initialize();
			}, true, true);
			yield return null;
			GameControl.control.UpdateLoading(40f);
			if (!loadingSave && !GameControl.control.skirmishMode)
			{
				Log.Time("<color=#00cc00>LoadTime:</color> InitNewCampaignAI", delegate
				{
					AIDailyFactionPlanner.InitializeAIForNewCampaign();
				}, true, true);
			}
			GameControl.bootstrapFinished = true;
			GameControl.control.Initialize(loadingSave, this.scenario);
			Log.Time("<color=#00cc00>LoadTime:</color> BakeJourneyHeuristic", delegate
			{
				TIArmyState.BakeJourneyHeuristic();
			}, true, true);
			yield break;
		}

		// Token: 0x06005D59 RID: 23897 RVA: 0x002BF0A8 File Offset: 0x002BD2A8
		public static void ClearStaticData()
		{
			AIEvaluators.ClearStaticData();
			TIHistoricalData.ClearStaticData();
			HabPlanner.ClearStaticData();
			TISpaceFleetState.ClearStaticData();
			TISpaceShipTemplate.ClearStaticData();
			TIHabModuleTemplate.ClearStaticData();
		}

		// Token: 0x06005D5A RID: 23898 RVA: 0x002BF0C8 File Offset: 0x002BD2C8
		private void InitializeFactions()
		{
			EntityManager existingManager = World.Active.GetExistingManager<EntityManager>();
			foreach (TIFactionState tifactionState in GameStateManager.IterateByClass<TIFactionState>(false))
			{
				Entity entity = existingManager.CreateEntity(new ComponentType[] { typeof(Faction) });
				existingManager.SetComponentData<Faction>(entity, new Faction
				{
					ID = tifactionState.ID
				});
				tifactionState.NewCampaign();
			}
		}

		// Token: 0x06005D5B RID: 23899 RVA: 0x002BF160 File Offset: 0x002BD360
		private void InitializeNations()
		{
			EntityManager existingManager = World.Active.GetExistingManager<EntityManager>();
			foreach (TINationState tinationState in GameStateManager.IterateByClass<TINationState>(false))
			{
				Entity entity = existingManager.CreateEntity(new ComponentType[] { typeof(Nation) });
				existingManager.SetComponentData<Nation>(entity, new Nation
				{
					ID = tinationState.ID
				});
			}
			TIGlobalValuesState.AgglomerateAllWars();
		}

		// Token: 0x0400427F RID: 17023
		[global::Zenject.Inject]
		private PlayerManager playerManager;

		// Token: 0x04004280 RID: 17024
		[global::Zenject.Inject]
		private AssetLoader assetLoader;

		// Token: 0x04004281 RID: 17025
		[InjectOptional]
		private string savefile;

		// Token: 0x04004282 RID: 17026
		[InjectOptional]
		private IScenario scenario;

		// Token: 0x04004283 RID: 17027
		[global::Zenject.Inject]
		private ViewControl viewControl;
	}
}
