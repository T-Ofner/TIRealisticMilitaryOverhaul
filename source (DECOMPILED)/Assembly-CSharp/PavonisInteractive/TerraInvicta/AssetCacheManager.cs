using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005AF RID: 1455
	public static class AssetCacheManager
	{
		// Token: 0x04001D02 RID: 7426
		public static readonly Sprite armyIconBackground = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmyIconBackground);

		// Token: 0x04001D03 RID: 7427
		public static readonly Sprite navalArmyIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathNavalArmyIcon);

		// Token: 0x04001D04 RID: 7428
		public static readonly Sprite councilorIconBackground = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathCouncilorIconBackground);

		// Token: 0x04001D05 RID: 7429
		public static readonly Sprite controlPointCircle = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathEmptyControlPoint);

		// Token: 0x04001D06 RID: 7430
		public static readonly Sprite coreEconomicRegionIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathCoreEconomicRegion);

		// Token: 0x04001D07 RID: 7431
		public static readonly Sprite coreResourceRegionOilIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathCoreResourceRegion_Oil);

		// Token: 0x04001D08 RID: 7432
		public static readonly Sprite coreResourceRegionMiningIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathCoreResourceRegion_Mining);

		// Token: 0x04001D09 RID: 7433
		public static readonly Sprite launchFacilitySmallIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeLaunchSite1);

		// Token: 0x04001D0A RID: 7434
		public static readonly Sprite launchFacilityMediumIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeLaunchSite2);

		// Token: 0x04001D0B RID: 7435
		public static readonly Sprite launchFacilityLargeIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeLaunchSite3);

		// Token: 0x04001D0C RID: 7436
		public static readonly Sprite missionControlFacilitySmallIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeMissionControl1);

		// Token: 0x04001D0D RID: 7437
		public static readonly Sprite missionControlFacilityMediumIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeMissionControl2);

		// Token: 0x04001D0E RID: 7438
		public static readonly Sprite missionControlFacilityLargeIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeMissionControl3);

		// Token: 0x04001D0F RID: 7439
		public static readonly Sprite spaceDefensesIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeSpaceDefenses);

		// Token: 0x04001D10 RID: 7440
		public static readonly Sprite STOFighterIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathSTOFighter);

		// Token: 0x04001D11 RID: 7441
		public static readonly Sprite airliner1 = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeAirliner1);

		// Token: 0x04001D12 RID: 7442
		public static readonly Sprite airliner2 = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeAirliner2);

		// Token: 0x04001D13 RID: 7443
		public static readonly Sprite privateJet1 = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapePrivateJet1);

		// Token: 0x04001D14 RID: 7444
		public static readonly Sprite privateJet2 = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapePrivateJet2);

		// Token: 0x04001D15 RID: 7445
		public static readonly Sprite armyCombatIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmyCombatIcon);

		// Token: 0x04001D16 RID: 7446
		public static readonly Sprite humanArmy0_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy0_attacking);

		// Token: 0x04001D17 RID: 7447
		public static readonly Sprite humanArmy1_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy1_attacking);

		// Token: 0x04001D18 RID: 7448
		public static readonly Sprite humanArmy2_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy2_attacking);

		// Token: 0x04001D19 RID: 7449
		public static readonly Sprite humanArmy3_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy3_attacking);

		// Token: 0x04001D1A RID: 7450
		public static readonly Sprite humanArmy4_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy4_attacking);

		// Token: 0x04001D1B RID: 7451
		public static readonly Sprite humanArmy5_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy5_attacking);

		// Token: 0x04001D1C RID: 7452
		public static readonly Sprite humanArmy6_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy6_attacking);

		// Token: 0x04001D1D RID: 7453
		public static readonly Sprite humanArmy7_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy7_attacking);

		// Token: 0x04001D1E RID: 7454
		public static readonly Sprite humanArmy0_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy0_defending);

		// Token: 0x04001D1F RID: 7455
		public static readonly Sprite humanArmy1_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy1_defending);

		// Token: 0x04001D20 RID: 7456
		public static readonly Sprite humanArmy2_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy2_defending);

		// Token: 0x04001D21 RID: 7457
		public static readonly Sprite humanArmy3_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy3_defending);

		// Token: 0x04001D22 RID: 7458
		public static readonly Sprite humanArmy4_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy4_defending);

		// Token: 0x04001D23 RID: 7459
		public static readonly Sprite humanArmy5_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy5_defending);

		// Token: 0x04001D24 RID: 7460
		public static readonly Sprite humanArmy6_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy6_defending);

		// Token: 0x04001D25 RID: 7461
		public static readonly Sprite humanArmy7_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy7_defending);

		// Token: 0x04001D26 RID: 7462
		public static readonly Sprite alienMegafaunaArmy = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathAlienMegafaunaArmy);

		// Token: 0x04001D27 RID: 7463
		public static readonly Sprite alienArmy_def = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathAlienArmy_defending);

		// Token: 0x04001D28 RID: 7464
		public static readonly Sprite alienArmy_att = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathAlienArmy_defending);

		// Token: 0x04001D29 RID: 7465
		public static readonly Sprite navyTransportIcon_0 = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy0_sea);

		// Token: 0x04001D2A RID: 7466
		public static readonly Sprite navyTransportIcon_2 = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathArmy2_sea);

		// Token: 0x04001D2B RID: 7467
		public static readonly Sprite alienNavyTransportIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathAlienArmy_defending);

		// Token: 0x04001D2C RID: 7468
		public static readonly Sprite warningIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathWarningIcon);

		// Token: 0x04001D2D RID: 7469
		public static readonly Sprite rammingSpeedIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.rammingSpeedIcon);

		// Token: 0x04001D2E RID: 7470
		public static readonly Sprite disengageIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.disengageIcon);

		// Token: 0x04001D2F RID: 7471
		public static readonly Sprite unidentifiedCouncilor = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathGeoscapeUnidentifiedCouncilor);

		// Token: 0x04001D30 RID: 7472
		public static readonly Sprite defendInterestsIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.defendInterestsMissionIconPath);

		// Token: 0x04001D31 RID: 7473
		public static readonly Sprite crackdownIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.crackdownMissionIconPath);

		// Token: 0x04001D32 RID: 7474
		public static readonly Sprite smallDefendInterestsIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.smallDefendInterestsMissionIconPath);

		// Token: 0x04001D33 RID: 7475
		public static readonly Sprite smallCrackdownIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.smallCrackdownMissionIconPath);

		// Token: 0x04001D34 RID: 7476
		public static readonly Sprite spaceCombatIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathFleetCombatIcon);

		// Token: 0x04001D35 RID: 7477
		public static readonly Sprite orbitIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathOrbitIcon);

		// Token: 0x04001D36 RID: 7478
		public static readonly Sprite prospectedHabSiteIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathProspectedHabSite);

		// Token: 0x04001D37 RID: 7479
		public static readonly Sprite notProspectedHabSiteIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathNotProspectedHabSite);

		// Token: 0x04001D38 RID: 7480
		public static readonly Sprite beyondRangeHabSiteIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathBeyondRangeHabSite);

		// Token: 0x04001D39 RID: 7481
		public static readonly Sprite prospectedIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathProbeComplete);

		// Token: 0x04001D3A RID: 7482
		public static readonly Sprite prospectingUnderway = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathProbeEnRoute);

		// Token: 0x04001D3B RID: 7483
		public static readonly Sprite plusButtonIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathPlusButtonIconPath);

		// Token: 0x04001D3C RID: 7484
		public static readonly Sprite plusButtonHoverIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathPlusHoverButtonIconPath);

		// Token: 0x04001D3D RID: 7485
		public static readonly Sprite minusButtonIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathMinusButtonIconPath);

		// Token: 0x04001D3E RID: 7486
		public static readonly Sprite minusButtonHoverIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathMinusHoverButtonIconPath);

		// Token: 0x04001D3F RID: 7487
		public static readonly Sprite notificationPlusButtonIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathNotificationPlusButtonIconPath);

		// Token: 0x04001D40 RID: 7488
		public static readonly Sprite notificationPlusButtonHoverIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathNotificationPlusHoverButtonIconPath);

		// Token: 0x04001D41 RID: 7489
		public static readonly Sprite notificationMinusButtonIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathNotificationMinusButtonIconPath);

		// Token: 0x04001D42 RID: 7490
		public static readonly Sprite notificationMinusButtonHoverIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathNotificationMinusHoverButtonIconPath);

		// Token: 0x04001D43 RID: 7491
		public static readonly Sprite MaximizeButtonIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathMaximizeButtonIconPath);

		// Token: 0x04001D44 RID: 7492
		public static readonly Sprite MaximizeButtonHoverIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathMaximizeHoverButtonIconPath);

		// Token: 0x04001D45 RID: 7493
		public static readonly Sprite MinimizeButtonIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathMinimizeButtonIconPath);

		// Token: 0x04001D46 RID: 7494
		public static readonly Sprite MinimizeButtonHoverIcon = GameControl.assetLoader.LoadAsset<Sprite>(TemplateManager.global.pathMinimizeHoverButtonIconPath);

		// Token: 0x04001D47 RID: 7495
		public static readonly GameObject stationPrefab = Resources.Load<GameObject>("Prefabs/StationPrefab");

		// Token: 0x04001D48 RID: 7496
		public static readonly GameObject basePrefab = Resources.Load<GameObject>("Prefabs/BasePrefab");

		// Token: 0x04001D49 RID: 7497
		public static readonly GameObject surfaceBasePrefab = Resources.Load<GameObject>("Prefabs/SurfaceBasePrefab");

		// Token: 0x04001D4A RID: 7498
		public static readonly GameObject basicAlienConnectorPrefab = GameControl.assetLoader.LoadAsset<GameObject>("habmodules/Alien_Connector_Module");

		// Token: 0x04001D4B RID: 7499
		public static readonly GameObject stationShuttleSoyuz = GameControl.assetLoader.LoadAsset<GameObject>("ships/Soyuz");

		// Token: 0x04001D4C RID: 7500
		public static readonly GameObject stationShuttleA = GameControl.assetLoader.LoadAsset<GameObject>("ships/Shuttle_A");

		// Token: 0x04001D4D RID: 7501
		public static readonly GameObject stationShuttleB = GameControl.assetLoader.LoadAsset<GameObject>("ships/Shuttle_B");

		// Token: 0x04001D4E RID: 7502
		public static readonly Dictionary<string, GameObject> stationModulePrefabs = (from x in TemplateManager.IterateByClass<TIHabModuleTemplate>(true)
			where !string.IsNullOrEmpty(x.stationModelResource)
			group x by x.stationModelResource into x
			select x.FirstOrDefault<TIHabModuleTemplate>()).ToDictionary<TIHabModuleTemplate, string, GameObject>((TIHabModuleTemplate x) => x.stationModelResource, (TIHabModuleTemplate x) => GameControl.assetLoader.LoadAsset<GameObject>(x.stationModelResource));

		// Token: 0x04001D4F RID: 7503
		public static readonly Dictionary<string, Sprite> habStationModuleIcons = (from x in TemplateManager.IterateByClass<TIHabModuleTemplate>(true)
			where !string.IsNullOrEmpty(x.iconResource(HabType.Station))
			group x by x.iconResource(HabType.Station) into x
			select x.FirstOrDefault<TIHabModuleTemplate>()).ToDictionary<TIHabModuleTemplate, string, Sprite>((TIHabModuleTemplate x) => x.iconResource(HabType.Station), (TIHabModuleTemplate x) => GameControl.assetLoader.LoadAsset<Sprite>(x.iconResource(HabType.Station)));

		// Token: 0x04001D50 RID: 7504
		public static readonly Dictionary<string, Sprite> habBaseModuleIcons = (from x in TemplateManager.IterateByClass<TIHabModuleTemplate>(true)
			where !string.IsNullOrEmpty(x.iconResource(HabType.Base))
			group x by x.iconResource(HabType.Base) into x
			select x.FirstOrDefault<TIHabModuleTemplate>()).ToDictionary<TIHabModuleTemplate, string, Sprite>((TIHabModuleTemplate x) => x.iconResource(HabType.Base), (TIHabModuleTemplate x) => GameControl.assetLoader.LoadAsset<Sprite>(x.iconResource(HabType.Base)));

		// Token: 0x04001D51 RID: 7505
		public static readonly Dictionary<string, GameObject> constructionModulePrefabs = new Dictionary<string, GameObject>
		{
			{
				TemplateManager.global.station_human_underconstruction_t1_module,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_human_underconstruction_t1_module)
			},
			{
				TemplateManager.global.station_human_underconstruction_t2_module,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_human_underconstruction_t2_module)
			},
			{
				TemplateManager.global.station_human_underconstruction_t3_module,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_human_underconstruction_t3_module)
			},
			{
				TemplateManager.global.station_alien_underconstruction_t1_module,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_alien_underconstruction_t1_module)
			},
			{
				TemplateManager.global.station_alien_underconstruction_t2_module,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_alien_underconstruction_t2_module)
			},
			{
				TemplateManager.global.station_alien_underconstruction_t3_module,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_alien_underconstruction_t3_module)
			},
			{
				TemplateManager.global.station_human_underconstruction_t1_module_destruction,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_human_underconstruction_t1_module_destruction)
			},
			{
				TemplateManager.global.station_human_underconstruction_t2_module_destruction,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_human_underconstruction_t2_module_destruction)
			},
			{
				TemplateManager.global.station_human_underconstruction_t3_module_destruction,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_human_underconstruction_t3_module_destruction)
			},
			{
				TemplateManager.global.station_alien_underconstruction_t1_module_destruction,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_alien_underconstruction_t1_module_destruction)
			},
			{
				TemplateManager.global.station_alien_underconstruction_t2_module_destruction,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_alien_underconstruction_t2_module_destruction)
			},
			{
				TemplateManager.global.station_alien_underconstruction_t3_module_destruction,
				GameControl.assetLoader.LoadAsset<GameObject>(TemplateManager.global.station_alien_underconstruction_t3_module_destruction)
			}
		};

		// Token: 0x04001D52 RID: 7506
		public static readonly Dictionary<string, GameObject> destructionSequencePrefabs = new Dictionary<string, GameObject>
		{
			{
				"habmodules/stationdestruction_T1_generic",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_T1_generic")
			},
			{
				"habmodules/stationdestruction_T1_large",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_T1_large")
			},
			{
				"habmodules/stationdestruction_T1_solar",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_T1_solar")
			},
			{
				"habmodules/stationdestruction_T2_generic",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_T2_generic")
			},
			{
				"habmodules/stationdestruction_T2_large",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_T2_large")
			},
			{
				"habmodules/stationdestruction_T3_generic",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_T3_generic")
			},
			{
				"habmodules/stationdestruction_T3_large",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_T3_large")
			},
			{
				"habmodules/stationdestruction_alien_T1_generic",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_alien_T1_generic")
			},
			{
				"habmodules/stationdestruction_alien_T2_generic",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_alien_T2_generic")
			},
			{
				"habmodules/stationdestruction_alien_T3_generic",
				GameControl.assetLoader.LoadAsset<GameObject>("habmodules/stationdestruction_alien_T3_generic")
			}
		};

		// Token: 0x04001D53 RID: 7507
		public static readonly GameObject stationCouncilorMarker = GameControl.assetLoader.LoadAsset<GameObject>("ui/StationCouncilorMarker");

		// Token: 0x04001D54 RID: 7508
		public static readonly Dictionary<string, GameObject> vectorThrusterFXPrefabs = new Dictionary<string, GameObject>
		{
			{
				"ships/AlienThrusterVector",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/AlienThrusterVector")
			},
			{
				"ships/HumanThrusterVectorAdvanced",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThrusterVectorAdvanced")
			},
			{
				"ships/HumanThrusterVectorBasic",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThrusterVectorBasic")
			}
		};

		// Token: 0x04001D55 RID: 7509
		public static readonly Dictionary<string, GameObject> thrusterFXPrefabs = new Dictionary<string, GameObject>
		{
			{
				"ships/HumanThrusterBasic",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThrusterBasic")
			},
			{
				"ships/HumanThruster_Chemical",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_Chemical")
			},
			{
				"ships/HumanThruster_NuclearSalt",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_NuclearSalt")
			},
			{
				"ships/HumanThruster_Hydrogen",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_Hydrogen")
			},
			{
				"ships/HumanThruster_MassDriver",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_MassDriver")
			},
			{
				"ships/HumanThruster_FissionFrag",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_FissionFrag")
			},
			{
				"ships/HumanThruster_Noble",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_Noble")
			},
			{
				"ships/HumanThruster_ReactionProducts",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_ReactionProducts")
			},
			{
				"ships/HumanThruster_Fission",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_Fission")
			},
			{
				"ships/HumanThruster_PCT",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/HumanThruster_PCT")
			},
			{
				"ships/AlienThruster",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/AlienThruster")
			},
			{
				"ships/NuclearThruster",
				GameControl.assetLoader.LoadAsset<GameObject>("ships/NuclearThruster")
			}
		};
	}
}
