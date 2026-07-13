using System;

// Token: 0x02000164 RID: 356
public enum Context
{
	// Token: 0x0400030A RID: 778
	None,
	// Token: 0x0400030B RID: 779
	CanContactAliens,
	// Token: 0x0400030C RID: 780
	AlienRelationsEstablished,
	// Token: 0x0400030D RID: 781
	CanTransferTerritoryToAliens,
	// Token: 0x0400030E RID: 782
	DetectAliensOnEarth,
	// Token: 0x0400030F RID: 783
	DetectAlienActivity,
	// Token: 0x04000310 RID: 784
	CanCaptureHydra,
	// Token: 0x04000311 RID: 785
	DetectAlienSpaceAssetsRange,
	// Token: 0x04000312 RID: 786
	PherocyteResistance,
	// Token: 0x04000313 RID: 787
	ManyAliensOnEarth,
	// Token: 0x04000314 RID: 788
	CouncilSize,
	// Token: 0x04000315 RID: 789
	NewCouncilorRecruitXP,
	// Token: 0x04000316 RID: 790
	MaxAvailableOrgs,
	// Token: 0x04000317 RID: 791
	OrgPurchaseCost,
	// Token: 0x04000318 RID: 792
	HumanLifespan,
	// Token: 0x04000319 RID: 793
	AdvancedAircraft,
	// Token: 0x0400031A RID: 794
	AllRecruitStats,
	// Token: 0x0400031B RID: 795
	AllRecruitTraits,
	// Token: 0x0400031C RID: 796
	TraitSpawnChance,
	// Token: 0x0400031D RID: 797
	ControlPointMaintenance,
	// Token: 0x0400031E RID: 798
	ConsolidatePowerDurationMultiplier,
	// Token: 0x0400031F RID: 799
	BilateralRelationsCooldownMultiplier,
	// Token: 0x04000320 RID: 800
	ProjectUnlockChance,
	// Token: 0x04000321 RID: 801
	MonthlyProjectTriggerChance,
	// Token: 0x04000322 RID: 802
	EconomyPriority,
	// Token: 0x04000323 RID: 803
	Economy_BasePCGDPIncrease,
	// Token: 0x04000324 RID: 804
	Economy_CoreEcoPCGDPMultiplier,
	// Token: 0x04000325 RID: 805
	Economy_ResourcePCGDPMultiplier,
	// Token: 0x04000326 RID: 806
	Economy_InequalityMultiplier,
	// Token: 0x04000327 RID: 807
	WelfarePriority,
	// Token: 0x04000328 RID: 808
	WelfareInequalityReductionBonus,
	// Token: 0x04000329 RID: 809
	EnvironmentPriority,
	// Token: 0x0400032A RID: 810
	Environment_SustainabilityChange,
	// Token: 0x0400032B RID: 811
	Welfare_CO2_ppm,
	// Token: 0x0400032C RID: 812
	Welfare_CH4_ppm,
	// Token: 0x0400032D RID: 813
	Welfare_N2O_ppm,
	// Token: 0x0400032E RID: 814
	Environment_BestSustainabilityValue,
	// Token: 0x0400032F RID: 815
	KnowledgePriority,
	// Token: 0x04000330 RID: 816
	GovernmentPriority,
	// Token: 0x04000331 RID: 817
	UnityPriority,
	// Token: 0x04000332 RID: 818
	OppressionPriority,
	// Token: 0x04000333 RID: 819
	SpoilsPriority,
	// Token: 0x04000334 RID: 820
	SpoilsOutput,
	// Token: 0x04000335 RID: 821
	SpaceDevPriority,
	// Token: 0x04000336 RID: 822
	SpaceflightPriority,
	// Token: 0x04000337 RID: 823
	LaunchFacilitiesPriority,
	// Token: 0x04000338 RID: 824
	MissionControlPriority,
	// Token: 0x04000339 RID: 825
	MilitaryPriority,
	// Token: 0x0400033A RID: 826
	BuildArmyPriority,
	// Token: 0x0400033B RID: 827
	UpgradeArmyPriority,
	// Token: 0x0400033C RID: 828
	BuildNuclearWeaponsPriority,
	// Token: 0x0400033D RID: 829
	BuildSpaceDefensesPriority,
	// Token: 0x0400033E RID: 830
	BuildSTOSquadronPriority,
	// Token: 0x0400033F RID: 831
	DirectInvestGlobalDiscount_Money_PCT,
	// Token: 0x04000340 RID: 832
	DirectInvestGlobalDiscount_Influence_PCT,
	// Token: 0x04000341 RID: 833
	DirectInvestGlobalDiscount_Ops_PCT,
	// Token: 0x04000342 RID: 834
	ControlPointResearch,
	// Token: 0x04000343 RID: 835
	DetectHumanCouncilorsOnEarth,
	// Token: 0x04000344 RID: 836
	MaxMissionSliderSteps,
	// Token: 0x04000345 RID: 837
	Mission_GainControlPoint,
	// Token: 0x04000346 RID: 838
	Mission_GainInfluence_Att,
	// Token: 0x04000347 RID: 839
	Mission_Propaganda_Att,
	// Token: 0x04000348 RID: 840
	Mission_Terrorize_Def,
	// Token: 0x04000349 RID: 841
	Mission_Abductions_Att,
	// Token: 0x0400034A RID: 842
	Mission_Abductions_Def,
	// Token: 0x0400034B RID: 843
	Mission_EnthrallElites_Def,
	// Token: 0x0400034C RID: 844
	Mission_EnthrallPublic_Def,
	// Token: 0x0400034D RID: 845
	Mission_AssaultAlienAsset_Att,
	// Token: 0x0400034E RID: 846
	Mission_Xenoform_Def,
	// Token: 0x0400034F RID: 847
	Mission_HostileTakeover_Att,
	// Token: 0x04000350 RID: 848
	Mission_HostileTakeover_Def,
	// Token: 0x04000351 RID: 849
	Mission_SabotageProject_Att,
	// Token: 0x04000352 RID: 850
	Mission_SabotageProject_Def,
	// Token: 0x04000353 RID: 851
	Mission_StealProject_Att,
	// Token: 0x04000354 RID: 852
	Mission_StealProject_Def,
	// Token: 0x04000355 RID: 853
	Mission_InvestigateCouncilor_Att,
	// Token: 0x04000356 RID: 854
	Mission_Inspire_Att,
	// Token: 0x04000357 RID: 855
	Mission_Detain_Att,
	// Token: 0x04000358 RID: 856
	Mission_Detain_Def,
	// Token: 0x04000359 RID: 857
	Mission_Assassination_Att,
	// Token: 0x0400035A RID: 858
	Mission_Assassinate_Def,
	// Token: 0x0400035B RID: 859
	Mission_Coup_Att,
	// Token: 0x0400035C RID: 860
	Mission_Unrest_Att,
	// Token: 0x0400035D RID: 861
	Mission_Stabilize_Att,
	// Token: 0x0400035E RID: 862
	Mission_Turn_Att,
	// Token: 0x0400035F RID: 863
	Mission_Crackdown_Att,
	// Token: 0x04000360 RID: 864
	Mission_Crackdown_Def,
	// Token: 0x04000361 RID: 865
	Mission_Purge_Att,
	// Token: 0x04000362 RID: 866
	Mission_Purge_Def,
	// Token: 0x04000363 RID: 867
	Mission_SabotageFacilities_Att,
	// Token: 0x04000364 RID: 868
	Mission_SabotageFacilities_Def,
	// Token: 0x04000365 RID: 869
	Mission_SabotageHabModule_Att,
	// Token: 0x04000366 RID: 870
	Mission_SabotageHabModule_Def,
	// Token: 0x04000367 RID: 871
	Mission_ControlAsset_Def,
	// Token: 0x04000368 RID: 872
	Mission_SeizeSpaceAsset_Att,
	// Token: 0x04000369 RID: 873
	Mission_SeizeSpaceAsset_Def,
	// Token: 0x0400036A RID: 874
	PublicCampaignStrength,
	// Token: 0x0400036B RID: 875
	DefendInterestEarthDuration,
	// Token: 0x0400036C RID: 876
	DefendInterestsValue,
	// Token: 0x0400036D RID: 877
	InterrogationBonus,
	// Token: 0x0400036E RID: 878
	Corruption,
	// Token: 0x0400036F RID: 879
	BreakawayChance,
	// Token: 0x04000370 RID: 880
	AtrocityMitigation,
	// Token: 0x04000371 RID: 881
	PostRegimeChangeUnrestReduction,
	// Token: 0x04000372 RID: 882
	PostRegimeLossUnrestIncrease,
	// Token: 0x04000373 RID: 883
	ArmyUnrestReductionImpact,
	// Token: 0x04000374 RID: 884
	ArmyHealRate,
	// Token: 0x04000375 RID: 885
	ArmyUrbanWarfare,
	// Token: 0x04000376 RID: 886
	ArmyRuggedWarfare,
	// Token: 0x04000377 RID: 887
	XenoformingDestructionStrength,
	// Token: 0x04000378 RID: 888
	ArmyDamageBonustoMegafauna,
	// Token: 0x04000379 RID: 889
	ArmyDamageBonustoInvaderArmy,
	// Token: 0x0400037A RID: 890
	ArmyDamageBonustoHumanArmy,
	// Token: 0x0400037B RID: 891
	ArmyDamageBonustoAllArmies,
	// Token: 0x0400037C RID: 892
	MegafaunaDamageMitigation,
	// Token: 0x0400037D RID: 893
	MegafaunaRepellent,
	// Token: 0x0400037E RID: 894
	MegafaunaMastery,
	// Token: 0x0400037F RID: 895
	ArmyNuclearHardening,
	// Token: 0x04000380 RID: 896
	NuclearStrikeDamageReduction,
	// Token: 0x04000381 RID: 897
	BombardmentArmyDefenseBonus,
	// Token: 0x04000382 RID: 898
	LaserDefenseType,
	// Token: 0x04000383 RID: 899
	LaserDefenseFreq,
	// Token: 0x04000384 RID: 900
	MCFreeSpaceMineNetwork,
	// Token: 0x04000385 RID: 901
	HabMissionControlReduction,
	// Token: 0x04000386 RID: 902
	ShipMissionControlReduction,
	// Token: 0x04000387 RID: 903
	AlienHateFromMCUsage,
	// Token: 0x04000388 RID: 904
	MissionControlDisruption_PCT,
	// Token: 0x04000389 RID: 905
	CanFoundTier1Station,
	// Token: 0x0400038A RID: 906
	CanFoundTier2Station,
	// Token: 0x0400038B RID: 907
	CanFoundTier3Station,
	// Token: 0x0400038C RID: 908
	CanFoundTier1Base,
	// Token: 0x0400038D RID: 909
	CanFoundTier2Base,
	// Token: 0x0400038E RID: 910
	CanFoundTier3Base,
	// Token: 0x0400038F RID: 911
	CanFoundAutomatedT1Station,
	// Token: 0x04000390 RID: 912
	CanFoundAutomatedT1Base,
	// Token: 0x04000391 RID: 913
	GenericModuleTransferTime,
	// Token: 0x04000392 RID: 914
	GenericTransferEV_kps,
	// Token: 0x04000393 RID: 915
	GenericTransfer_OffDate_PCT,
	// Token: 0x04000394 RID: 916
	ProbeTransferTime,
	// Token: 0x04000395 RID: 917
	InnerExplorationRange_AU,
	// Token: 0x04000396 RID: 918
	ExploreLuna,
	// Token: 0x04000397 RID: 919
	ExploreEarthLagrangePoints,
	// Token: 0x04000398 RID: 920
	OuterExplorationRange_AU,
	// Token: 0x04000399 RID: 921
	SpaceCameraResolution,
	// Token: 0x0400039A RID: 922
	HabResearchProduction,
	// Token: 0x0400039B RID: 923
	HabNuclearFreighters,
	// Token: 0x0400039C RID: 924
	BombardmentHabDefenseBonus,
	// Token: 0x0400039D RID: 925
	CanAmassAntimatter,
	// Token: 0x0400039E RID: 926
	CanAmassExotics,
	// Token: 0x0400039F RID: 927
	SpaceMiningBonus,
	// Token: 0x040003A0 RID: 928
	MiningWaterBonus,
	// Token: 0x040003A1 RID: 929
	MiningVolatilesBonus,
	// Token: 0x040003A2 RID: 930
	MiningMetalsBonus,
	// Token: 0x040003A3 RID: 931
	MiningNoblesBonus,
	// Token: 0x040003A4 RID: 932
	MiningFissilesBonus,
	// Token: 0x040003A5 RID: 933
	ResourceMarketSales,
	// Token: 0x040003A6 RID: 934
	ShipConstructionTime,
	// Token: 0x040003A7 RID: 935
	ShipOfficerPromotion,
	// Token: 0x040003A8 RID: 936
	Ship_MaxSurvivableCombatAcceleration_Bonus,
	// Token: 0x040003A9 RID: 937
	Ship_MaxSurvivableCruiseAcceleration_Bonus,
	// Token: 0x040003AA RID: 938
	DockyardRepairSpeed,
	// Token: 0x040003AB RID: 939
	ShipLaserDamage,
	// Token: 0x040003AC RID: 940
	ParticleLaserDamage,
	// Token: 0x040003AD RID: 941
	ShipMagDamage,
	// Token: 0x040003AE RID: 942
	ShipConvMissileDamage,
	// Token: 0x040003AF RID: 943
	BonusDamagetoAlienShips,
	// Token: 0x040003B0 RID: 944
	GlobalECMBonus,
	// Token: 0x040003B1 RID: 945
	STOFighterECM,
	// Token: 0x040003B2 RID: 946
	HumanECMAgainstAliens,
	// Token: 0x040003B3 RID: 947
	TargetingComputerBonus,
	// Token: 0x040003B4 RID: 948
	GlobalTargetingBonus,
	// Token: 0x040003B5 RID: 949
	MissileECM,
	// Token: 0x040003B6 RID: 950
	DamageReductionAgainstAllShips,
	// Token: 0x040003B7 RID: 951
	DamageReductionAgainstAlienShips,
	// Token: 0x040003B8 RID: 952
	ShipLaserCooldownTime,
	// Token: 0x040003B9 RID: 953
	ShipLaserEfficiencyBonus,
	// Token: 0x040003BA RID: 954
	ShipMagWeaponEfficiencyBonus,
	// Token: 0x040003BB RID: 955
	ShipMagRechargeTime,
	// Token: 0x040003BC RID: 956
	ShipWeaponTargetingRange,
	// Token: 0x040003BD RID: 957
	Combat_ShipRepairSpeed,
	// Token: 0x040003BE RID: 958
	SpaceAssaultBonus,
	// Token: 0x040003BF RID: 959
	BombardmentDamageBonus,
	// Token: 0x040003C0 RID: 960
	MiningOutputPerformanceRecord,
	// Token: 0x040003C1 RID: 961
	BuddyMovie,
	// Token: 0x040003C2 RID: 962
	FakedDeath,
	// Token: 0x040003C3 RID: 963
	GlobalFissionTechLevel,
	// Token: 0x040003C4 RID: 964
	GlobalFusionTechLevel,
	// Token: 0x040003C5 RID: 965
	MarkedChain,
	// Token: 0x040003C6 RID: 966
	MarkedCombatChain,
	// Token: 0x040003C7 RID: 967
	InfiltratedCombatChain,
	// Token: 0x040003C8 RID: 968
	InfiltratedMoneyChain,
	// Token: 0x040003C9 RID: 969
	InfiltratedInfluenceChain,
	// Token: 0x040003CA RID: 970
	InfiltratedChain,
	// Token: 0x040003CB RID: 971
	InfiltratedCount,
	// Token: 0x040003CC RID: 972
	VaccineChips,
	// Token: 0x040003CD RID: 973
	InfluenceLies
}
