using System;

// Token: 0x020002C5 RID: 709
public enum EffectSecondaryStateType
{
	// Token: 0x040008C6 RID: 2246
	none,
	// Token: 0x040008C7 RID: 2247
	InputState,
	// Token: 0x040008C8 RID: 2248
	Nation_FederationMember,
	// Token: 0x040008C9 RID: 2249
	Nation_FederationLeader,
	// Token: 0x040008CA RID: 2250
	Nation_Ally,
	// Token: 0x040008CB RID: 2251
	Nation_NonAlly,
	// Token: 0x040008CC RID: 2252
	Nation_LargerAlly,
	// Token: 0x040008CD RID: 2253
	Nation_Ally_HigherMiltech,
	// Token: 0x040008CE RID: 2254
	Nation_AllyOfCouncilorHomeNation,
	// Token: 0x040008CF RID: 2255
	Nation_NormalRelations,
	// Token: 0x040008D0 RID: 2256
	Nation_AllyOrRival,
	// Token: 0x040008D1 RID: 2257
	Nation_Rival,
	// Token: 0x040008D2 RID: 2258
	Nation_Rival_NMF,
	// Token: 0x040008D3 RID: 2259
	Nation_NonRival,
	// Token: 0x040008D4 RID: 2260
	Nation_SmallerRival_NMF,
	// Token: 0x040008D5 RID: 2261
	Nation_EqualRival_NMF,
	// Token: 0x040008D6 RID: 2262
	Nation_LargerRival_NMF,
	// Token: 0x040008D7 RID: 2263
	Nation_Rival_Neighbor,
	// Token: 0x040008D8 RID: 2264
	Nation_Rival_Neighbor_NMF,
	// Token: 0x040008D9 RID: 2265
	Nation_Rival_Accessible,
	// Token: 0x040008DA RID: 2266
	Nation_RivalOfCouncilorHomeNation,
	// Token: 0x040008DB RID: 2267
	Nation_WarEnemy,
	// Token: 0x040008DC RID: 2268
	Nation_WarEnemy_Accessible,
	// Token: 0x040008DD RID: 2269
	Nation_OffensiveWarEnemy_Accessible,
	// Token: 0x040008DE RID: 2270
	Nation_OffensiveWarEnemy_AtrocityVictim,
	// Token: 0x040008DF RID: 2271
	Nation_Neighbor,
	// Token: 0x040008E0 RID: 2272
	Nation_OpenControlPoint,
	// Token: 0x040008E1 RID: 2273
	Nation_OpenControlPoint_NonExec,
	// Token: 0x040008E2 RID: 2274
	Nation_NMF,
	// Token: 0x040008E3 RID: 2275
	Nation_MyFaction,
	// Token: 0x040008E4 RID: 2276
	Nation_AlienNation,
	// Token: 0x040008E5 RID: 2277
	Region_CouncilorHomeRegion,
	// Token: 0x040008E6 RID: 2278
	Region_Neighbor,
	// Token: 0x040008E7 RID: 2279
	Region_Neighbor_Rival,
	// Token: 0x040008E8 RID: 2280
	Region_Neighbor_WarEnemy,
	// Token: 0x040008E9 RID: 2281
	Region_Claimed,
	// Token: 0x040008EA RID: 2282
	Region_Claimed_Rival,
	// Token: 0x040008EB RID: 2283
	Region_Claimed_Neighbor,
	// Token: 0x040008EC RID: 2284
	Region_ArmyHome,
	// Token: 0x040008ED RID: 2285
	Faction_AlienFaction,
	// Token: 0x040008EE RID: 2286
	Faction_AlienProxy,
	// Token: 0x040008EF RID: 2287
	Faction_AlienAppeaser,
	// Token: 0x040008F0 RID: 2288
	Faction_NonExecFaction,
	// Token: 0x040008F1 RID: 2289
	Faction_AnyHuman,
	// Token: 0x040008F2 RID: 2290
	Faction_MostPopularInNation,
	// Token: 0x040008F3 RID: 2291
	Faction_MostPopularOnEarth,
	// Token: 0x040008F4 RID: 2292
	Faction_NMF_CloseIdeology,
	// Token: 0x040008F5 RID: 2293
	Councilor_MyFaction,
	// Token: 0x040008F6 RID: 2294
	Councilor_MyFaction_OpposedWealth,
	// Token: 0x040008F7 RID: 2295
	Councilor_MyFaction_OpposedScience,
	// Token: 0x040008F8 RID: 2296
	Councilor_MyFaction_OpposedGovStatus,
	// Token: 0x040008F9 RID: 2297
	Councilor_MyFaction_OpposedPersonality,
	// Token: 0x040008FA RID: 2298
	Councilor_MyFaction_OpposedLearner,
	// Token: 0x040008FB RID: 2299
	Councilor_SharedHomeRegion,
	// Token: 0x040008FC RID: 2300
	Councilor_MyFactionOrCloseIdeology,
	// Token: 0x040008FD RID: 2301
	Councilor_NMF_CloseIdeology,
	// Token: 0x040008FE RID: 2302
	Councilor_MyFaction_AllyHomeNation,
	// Token: 0x040008FF RID: 2303
	Councilor_MyFaction_RivalHomeNation,
	// Token: 0x04000900 RID: 2304
	Orbit_ThisSpaceObject,
	// Token: 0x04000901 RID: 2305
	Hab_Any,
	// Token: 0x04000902 RID: 2306
	Hab_AnyHuman,
	// Token: 0x04000903 RID: 2307
	Hab_InOrbit,
	// Token: 0x04000904 RID: 2308
	Hab_CouncilorOnBoard,
	// Token: 0x04000905 RID: 2309
	Hab_NMF_CloseIdeology,
	// Token: 0x04000906 RID: 2310
	SpaceBody_HabSiteParent,
	// Token: 0x04000907 RID: 2311
	SpaceBody_FleetInOrbit,
	// Token: 0x04000908 RID: 2312
	Ship_MyFaction_AnotherFleet,
	// Token: 0x04000909 RID: 2313
	PriorEvent_Actor,
	// Token: 0x0400090A RID: 2314
	PriorEvent_Target,
	// Token: 0x0400090B RID: 2315
	PriorEvent_SecondaryTarget
}
