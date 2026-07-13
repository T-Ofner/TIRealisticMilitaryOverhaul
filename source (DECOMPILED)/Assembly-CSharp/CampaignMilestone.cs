using System;

// Token: 0x020002D7 RID: 727
public enum CampaignMilestone
{
	// Token: 0x04000DBB RID: 3515
	None,
	// Token: 0x04000DBC RID: 3516
	AccessHydraCorpus,
	// Token: 0x04000DBD RID: 3517
	AccessLiveHydra,
	// Token: 0x04000DBE RID: 3518
	AccessAlienLanguage,
	// Token: 0x04000DBF RID: 3519
	AccessAlienTech,
	// Token: 0x04000DC0 RID: 3520
	AccessAlienShip,
	// Token: 0x04000DC1 RID: 3521
	AccessGriffinCorpus,
	// Token: 0x04000DC2 RID: 3522
	AccessLiveGriffin,
	// Token: 0x04000DC3 RID: 3523
	AccessSalamanderCorpus,
	// Token: 0x04000DC4 RID: 3524
	AccessLiveSalamander,
	// Token: 0x04000DC5 RID: 3525
	AccessWarDogCorpus,
	// Token: 0x04000DC6 RID: 3526
	DetectXenoforming,
	// Token: 0x04000DC7 RID: 3527
	DestroyXenoforming,
	// Token: 0x04000DC8 RID: 3528
	TargetedByTerrorMission,
	// Token: 0x04000DC9 RID: 3529
	AccessAlienMegafauna,
	// Token: 0x04000DCA RID: 3530
	AliensLandArmy,
	// Token: 0x04000DCB RID: 3531
	AlienArmyDestroyed,
	// Token: 0x04000DCC RID: 3532
	AliensBombardEarth,
	// Token: 0x04000DCD RID: 3533
	AliensAttackInSpace,
	// Token: 0x04000DCE RID: 3534
	AlienMegafaunaSpawns,
	// Token: 0x04000DCF RID: 3535
	AlienInfrastructureExists,
	// Token: 0x04000DD0 RID: 3536
	AlienDiplomacy,
	// Token: 0x04000DD1 RID: 3537
	TutorialSelectCouncilor,
	// Token: 0x04000DD2 RID: 3538
	TutorialSelectMission,
	// Token: 0x04000DD3 RID: 3539
	TutorialUseMissionSlider,
	// Token: 0x04000DD4 RID: 3540
	TutorialAssignMission,
	// Token: 0x04000DD5 RID: 3541
	TutorialAssignControlNationMission,
	// Token: 0x04000DD6 RID: 3542
	TutorialGainControlPoint,
	// Token: 0x04000DD7 RID: 3543
	TutorialCheckNationalPriority,
	// Token: 0x04000DD8 RID: 3544
	TutorialAssignPublicCampaign,
	// Token: 0x04000DD9 RID: 3545
	TutorialTakeOverAdjacentControlPoint,
	// Token: 0x04000DDA RID: 3546
	TutorialTakeOverFederationControlPoint,
	// Token: 0x04000DDB RID: 3547
	TutorialGainLargeNationControlPoint,
	// Token: 0x04000DDC RID: 3548
	TutorialGainLargeNationExecutiveControlPoint,
	// Token: 0x04000DDD RID: 3549
	TutorialSetResearchPriority,
	// Token: 0x04000DDE RID: 3550
	TutorialRecruitCouncilor3,
	// Token: 0x04000DDF RID: 3551
	TutorialRecruitCouncilor4,
	// Token: 0x04000DE0 RID: 3552
	TutorialResearchWeAreNotAlone,
	// Token: 0x04000DE1 RID: 3553
	TutorialResearchClandestineCells,
	// Token: 0x04000DE2 RID: 3554
	TutorialBuildCouncil,
	// Token: 0x04000DE3 RID: 3555
	TutorialPurchaseOrg,
	// Token: 0x04000DE4 RID: 3556
	TutorialFoundStation,
	// Token: 0x04000DE5 RID: 3557
	TutorialBuildStationPower,
	// Token: 0x04000DE6 RID: 3558
	TutorialBuildStationLab,
	// Token: 0x04000DE7 RID: 3559
	TutorialResearchMissionToMoonMars,
	// Token: 0x04000DE8 RID: 3560
	TutorialProbeSpaceBody,
	// Token: 0x04000DE9 RID: 3561
	TutorialResearchMissionToSpace,
	// Token: 0x04000DEA RID: 3562
	TutorialResearchOutpostHabs,
	// Token: 0x04000DEB RID: 3563
	TutorialResearchOutpostCore,
	// Token: 0x04000DEC RID: 3564
	TutorialFoundBase,
	// Token: 0x04000DED RID: 3565
	TutorialResearchOrbitalShipbuilding,
	// Token: 0x04000DEE RID: 3566
	TutorialResearchSpaceDock,
	// Token: 0x04000DEF RID: 3567
	TutorialResearchInterplanetaryWarships,
	// Token: 0x04000DF0 RID: 3568
	TutorialSpaceDock,
	// Token: 0x04000DF1 RID: 3569
	TutorialDesignShip,
	// Token: 0x04000DF2 RID: 3570
	TutorialBuildShip,
	// Token: 0x04000DF3 RID: 3571
	TutorialResearchSpaceMining,
	// Token: 0x04000DF4 RID: 3572
	TutorialResearchOutpostMining,
	// Token: 0x04000DF5 RID: 3573
	TutorialBuildMine,
	// Token: 0x04000DF6 RID: 3574
	TutorialAssignCrackdown,
	// Token: 0x04000DF7 RID: 3575
	TutorialAssignPurge,
	// Token: 0x04000DF8 RID: 3576
	TutorialAssignDefendInterests,
	// Token: 0x04000DF9 RID: 3577
	TutorialAssignIncreaseUnrest,
	// Token: 0x04000DFA RID: 3578
	TutorialAssignCoup,
	// Token: 0x04000DFB RID: 3579
	UITutorial_GeneralControlsCanvas = 200,
	// Token: 0x04000DFC RID: 3580
	UITutorial_CouncilorMissionControlsCanvas1,
	// Token: 0x04000DFD RID: 3581
	UITutorial_CouncilorMissionControlsCanvas2,
	// Token: 0x04000DFE RID: 3582
	UITutorial_ObjectivesScreenCanvas,
	// Token: 0x04000DFF RID: 3583
	UITutorial_CouncilManagementCanvas_Grid,
	// Token: 0x04000E00 RID: 3584
	UITutorial_CouncilManagementCanvas_Detail,
	// Token: 0x04000E01 RID: 3585
	UITutorial_CouncilManagementCanvas_Recruiting,
	// Token: 0x04000E02 RID: 3586
	UITutorial_NationsScreenCanvas_Nations,
	// Token: 0x04000E03 RID: 3587
	UITutorial_NationsScreenCanvas_DesignPreset,
	// Token: 0x04000E04 RID: 3588
	UITutorial_NationsInfoCanvas_NationPanel,
	// Token: 0x04000E05 RID: 3589
	UITutorial_NationsInfoCanvas_Priorities,
	// Token: 0x04000E06 RID: 3590
	UITutorial_NationsInfoCanvas_DirectInvestment,
	// Token: 0x04000E07 RID: 3591
	UITutorial_HabScreenCanvas,
	// Token: 0x04000E08 RID: 3592
	UITutorial_HabScreenCanvasManagement,
	// Token: 0x04000E09 RID: 3593
	UITutorial_FleetsScreenCanvas_FleetsList,
	// Token: 0x04000E0A RID: 3594
	UITutorial_FleetsScreenCanvas_ClassList,
	// Token: 0x04000E0B RID: 3595
	UITutorial_FleetsScreenCanvas_ShipDetail,
	// Token: 0x04000E0C RID: 3596
	UITutorial_FleetsScreenCanvas_ShipDesigner,
	// Token: 0x04000E0D RID: 3597
	UITutorial_FleetsScreenCanvas_ConstructionManager,
	// Token: 0x04000E0E RID: 3598
	UITutorial_FleetsScreenCanvas_DesignModuleWeapons,
	// Token: 0x04000E0F RID: 3599
	UITutorial_FleetsScreenCanvas_DesignModuleDrive,
	// Token: 0x04000E10 RID: 3600
	UITutorial_FleetsScreenCanvas_DesignModulePower,
	// Token: 0x04000E11 RID: 3601
	UITutorial_FleetsScreenCanvas_DesignModuleRadiator,
	// Token: 0x04000E12 RID: 3602
	UITutorial_FleetsScreenCanvas_DesignModuleHeatSink,
	// Token: 0x04000E13 RID: 3603
	UITutorial_FleetsScreenCanvas_DesignModuleBattery,
	// Token: 0x04000E14 RID: 3604
	UITutorial_ResearchScreenCanvas_Primary,
	// Token: 0x04000E15 RID: 3605
	UITutorial_IntelScreenCanvas_Factions,
	// Token: 0x04000E16 RID: 3606
	UITutorial_IntelScreenCanvas_Aliens,
	// Token: 0x04000E17 RID: 3607
	UITutorial_IntelScreenCanvas_Global,
	// Token: 0x04000E18 RID: 3608
	UITutorial_IntelScreenCanvas_SolarSystem,
	// Token: 0x04000E19 RID: 3609
	UITutorial_IntelScreenCanvas_TransferPlanner,
	// Token: 0x04000E1A RID: 3610
	UITutorial_IntelScreenCanvas_Prospecting,
	// Token: 0x04000E1B RID: 3611
	UITutorial_SpaceCombatCanvas,
	// Token: 0x04000E1C RID: 3612
	UITutorial_SpaceCombatCanvas_FriendlyShipDetail,
	// Token: 0x04000E1D RID: 3613
	UITutorial_SpaceCombatCanvas_Waypoints,
	// Token: 0x04000E1E RID: 3614
	UITutorial_OperationScreenCanvas_ArmyOperations,
	// Token: 0x04000E1F RID: 3615
	UITutorial_OperationScreenCanvas_SpacebodyOperations,
	// Token: 0x04000E20 RID: 3616
	UITutorial_OperationScreenCanvas_FleetOperations,
	// Token: 0x04000E21 RID: 3617
	UITutorial_OperationScreenCanvas_FleetTransfer,
	// Token: 0x04000E22 RID: 3618
	UITutorial_SpaceObjectDetailCanvas_Spacebody,
	// Token: 0x04000E23 RID: 3619
	UITutorial_SpaceObjectDetailCanvas_Lagrange,
	// Token: 0x04000E24 RID: 3620
	UITutorial_SpaceObjectDetailCanvas_Hab,
	// Token: 0x04000E25 RID: 3621
	UITutorial_SpaceObjectDetailCanvas_MyFleet,
	// Token: 0x04000E26 RID: 3622
	UITutorial_SpaceObjectDetailCanvas_EnemyFleet,
	// Token: 0x04000E27 RID: 3623
	UITutorial_SelectCouncilor,
	// Token: 0x04000E28 RID: 3624
	UITutorial_Intro,
	// Token: 0x04000E29 RID: 3625
	UITutorial_NewsFeed,
	// Token: 0x04000E2A RID: 3626
	UITutorial_IntelScreenCanvas_AlienThreat,
	// Token: 0x04000E2B RID: 3627
	UITutorial_SpaceCombatCanvas_GroupSelection,
	// Token: 0x04000E2C RID: 3628
	UITutorial_SpaceCombatCanvas_Formations,
	// Token: 0x04000E2D RID: 3629
	UITutorial_CodexCanvas,
	// Token: 0x04000E2E RID: 3630
	UITutorial_Objectives,
	// Token: 0x04000E2F RID: 3631
	UITutorial_InterfactionDiplomacyTrade,
	// Token: 0x04000E30 RID: 3632
	UITutorial_CouncilManagementCanvas_OrgManager,
	// Token: 0x04000E31 RID: 3633
	UITutorial_CouncilManagementCanvas_Ledger,
	// Token: 0x04000E32 RID: 3634
	UITutorial_CouncilManagementCanvas_Calendar,
	// Token: 0x04000E33 RID: 3635
	UITutorial_ResearchScreenCanvas_Archives,
	// Token: 0x04000E34 RID: 3636
	UITutorial_ResearchScreenCanvas_TechTree,
	// Token: 0x04000E35 RID: 3637
	UITutorial_ResearchScreenCanvas_Modifiers,
	// Token: 0x04000E36 RID: 3638
	UITutorial_NationInfoCanvas_BuildExofighters,
	// Token: 0x04000E37 RID: 3639
	UITutorial_OperationsScreenCanvas_LaunchExofighters,
	// Token: 0x04000E38 RID: 3640
	UITutorial_GeneralControlsCanvas_SellResources,
	// Token: 0x04000E39 RID: 3641
	UITutorial_END
}
