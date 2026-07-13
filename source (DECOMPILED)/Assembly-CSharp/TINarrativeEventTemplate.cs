using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002A0 RID: 672
public class TINarrativeEventTemplate : TIDataTemplate
{
	// Token: 0x06000933 RID: 2355 RVA: 0x0002D765 File Offset: 0x0002B965
	public string summary(TIGameState actingState, TIGameState target, TIGameState secondaryTarget)
	{
		return this.NarrativeEventStringReplacement(new StringBuilder(Loc.T(new StringBuilder("TINarrativeEventTemplate.").Append(base.dataName).Append(".summary").ToString())), actingState, target, secondaryTarget, true).ToString();
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x0002D7A4 File Offset: 0x0002B9A4
	public string query(TIFactionState faction, TIGameState target, TIGameState secondaryTarget)
	{
		return this.NarrativeEventStringReplacement(new StringBuilder(this.summary(faction, target, secondaryTarget)).AppendLine().AppendLine().Append(Loc.T(new StringBuilder("TINarrativeEventTemplate.").Append(base.dataName).Append(".query").ToString())), faction, target, secondaryTarget, false).ToString();
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x0002D808 File Offset: 0x0002BA08
	public string optionButtonText(TIGameState actor, TIGameState target, TIGameState secondaryTarget, int idx)
	{
		return this.NarrativeEventStringReplacement(new StringBuilder(Loc.T(new StringBuilder("TINarrativeEventTemplate.").Append(base.dataName).Append(".option").Append(idx.ToString())
			.ToString())), actor, target, secondaryTarget, false).ToString();
	}

	// Token: 0x06000936 RID: 2358 RVA: 0x0002D860 File Offset: 0x0002BA60
	public string optionButtonDetail(TIFactionState faction, TIGameState target, TIGameState secondaryTarget, int idx, Dictionary<TIGameState, TIGameState> allTargets)
	{
		return this.NarrativeEventStringReplacement(this.eventOptions[idx].OptionDetail(faction, target, secondaryTarget, base.dataName, idx, allTargets, this), faction, target, secondaryTarget, false).ToString();
	}

	// Token: 0x06000937 RID: 2359 RVA: 0x0002D8A0 File Offset: 0x0002BAA0
	public string optionSummary(TIGameState actingState, TIGameState target, TIGameState secondaryTarget, int idx)
	{
		return this.NarrativeEventStringReplacement(new StringBuilder(Loc.T(new StringBuilder("TINarrativeEventTemplate.").Append(base.dataName).Append(".optionResult").Append(idx.ToString())
			.ToString())), actingState, target, secondaryTarget, false).ToString();
	}

	// Token: 0x06000938 RID: 2360 RVA: 0x0002D8F8 File Offset: 0x0002BAF8
	public string outcomeSummary(TIGameState actingState, TIGameState target, TIGameState secondaryTarget, int optionIdx, int outcomeIdx)
	{
		return this.NarrativeEventStringReplacement(new StringBuilder(Loc.T(new StringBuilder("TINarrativeEventTemplate.").Append(base.dataName).Append(".option").Append(optionIdx.ToString())
			.Append(".outcome")
			.Append(outcomeIdx.ToString())
			.Append(".Summary")
			.ToString())), actingState, target, secondaryTarget, false).ToString();
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x0002D970 File Offset: 0x0002BB70
	public string outcomeDetail(TIGameState actingState, TIGameState target, TIGameState secondaryTarget, int optionIdx, int outcomeIdx)
	{
		return this.NarrativeEventStringReplacement(new StringBuilder(Loc.T(new StringBuilder("TINarrativeEventTemplate.").Append(base.dataName).Append(".option").Append(optionIdx.ToString())
			.Append(".outcome")
			.Append(outcomeIdx.ToString())
			.Append(".Detail")
			.ToString())), actingState, target, secondaryTarget, false).ToString();
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x0002D9E8 File Offset: 0x0002BBE8
	public override bool IsValid(out string error)
	{
		if (this.eventOptions[0].outcomes.Any<NarrativeEventOutcome>((NarrativeEventOutcome x) => x.GetRawCosts().anyDebit))
		{
			if (this.eventOptions[0].outcomes.Any<NarrativeEventOutcome>((NarrativeEventOutcome x) => x.GetRawCosts().anyDebit) && (this.targetConditions == null || this.targetConditions.Count == 0))
			{
				error = "Option zero in " + base.dataName + " has positive resource costs or target conditions. Could potentially lock up the game by presenting no options";
				return false;
			}
		}
		return base.IsValid(out error);
	}

	// Token: 0x0600093B RID: 2363 RVA: 0x0002DA98 File Offset: 0x0002BC98
	public bool ActorCanAffordAnyOption(TIFactionState faction, TIGameState target, TIGameState secondary)
	{
		if (faction != null)
		{
			IEnumerable<NarrativeEventOption> enumerable = this.eventOptions;
			Func<NarrativeEventOption, IEnumerable<NarrativeEventOutcome>> <>9__0;
			Func<NarrativeEventOption, IEnumerable<NarrativeEventOutcome>> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (NarrativeEventOption x) => x.possibleOutcomes(faction, target, secondary));
			}
			foreach (NarrativeEventOutcome narrativeEventOutcome in enumerable.SelectMany<NarrativeEventOption, NarrativeEventOutcome>(func))
			{
				TIResourcesCost costs = narrativeEventOutcome.GetCosts(null);
				if (costs == null || !costs.anyDebit)
				{
					return true;
				}
				if (costs.CanAfford(faction, 1f, null, float.PositiveInfinity))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x0600093C RID: 2364 RVA: 0x0002DB70 File Offset: 0x0002BD70
	public bool ShouldCacheEventData
	{
		get
		{
			return this.targetType == NarrativeEventTargetType.priorActor || this.targetType == NarrativeEventTargetType.priorSecondary || this.targetType == NarrativeEventTargetType.priorTarget || this.secondaryStateType == EffectSecondaryStateType.PriorEvent_Actor || this.secondaryStateType == EffectSecondaryStateType.PriorEvent_SecondaryTarget || this.secondaryStateType == EffectSecondaryStateType.PriorEvent_Target;
		}
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x0002DBB0 File Offset: 0x0002BDB0
	private StringBuilder NarrativeEventStringReplacement(StringBuilder baseString, TIGameState actingState, TIGameState target, TIGameState secondaryTarget, bool isSummary = false)
	{
		StringBuilder stringBuilder = new StringBuilder(baseString.ToString());
		stringBuilder.Replace("{eventDisplayName}", this.displayName);
		stringBuilder.Replace("{actorName}", actingState.displayName);
		StringBuilder stringBuilder2 = stringBuilder;
		string text = "{actorNameWithArticle}";
		string text2;
		if (!(actingState is TINationState))
		{
			TIFactionState ref_faction = actingState.ref_faction;
			text2 = ((ref_faction != null) ? ref_faction.displayNameWithColor : null);
		}
		else
		{
			text2 = actingState.ref_nation.displayNameWithArticle;
		}
		stringBuilder2.Replace(text, text2);
		StringBuilder stringBuilder3 = stringBuilder;
		string text3 = "{actorNameWithArticleCap}";
		string text4;
		if (!(actingState is TINationState))
		{
			TIFactionState ref_faction2 = actingState.ref_faction;
			text4 = ((ref_faction2 != null) ? ref_faction2.displayNameCapitalizedWithColor : null);
		}
		else
		{
			text4 = actingState.ref_nation.displayNameWithArticleCapitalized;
		}
		stringBuilder3.Replace(text3, text4);
		StringBuilder stringBuilder4 = stringBuilder;
		string text5 = "{actingFactionAdjective}";
		TIFactionState ref_faction3 = actingState.ref_faction;
		stringBuilder4.Replace(text5, (ref_faction3 != null) ? ref_faction3.adjectiveWithColor : null);
		StringBuilder stringBuilder5 = stringBuilder;
		string text6 = "{targetFactionName}";
		TIFactionState ref_faction4 = target.ref_faction;
		stringBuilder5.Replace(text6, (ref_faction4 != null) ? ref_faction4.displayNameWithColor : null);
		StringBuilder stringBuilder6 = stringBuilder;
		string text7 = "{targetFactionNameCap}";
		TIFactionState ref_faction5 = target.ref_faction;
		stringBuilder6.Replace(text7, (ref_faction5 != null) ? ref_faction5.displayNameCapitalizedWithColor : null);
		StringBuilder stringBuilder7 = stringBuilder;
		string text8 = "{targetFactionAdjective}";
		TIFactionState ref_faction6 = target.ref_faction;
		stringBuilder7.Replace(text8, (ref_faction6 != null) ? ref_faction6.adjectiveWithColor : null);
		StringBuilder stringBuilder8 = stringBuilder;
		string text9 = "{targetNationName}";
		TINationState ref_nation = target.ref_nation;
		stringBuilder8.Replace(text9, (ref_nation != null) ? ref_nation.displayName : null);
		StringBuilder stringBuilder9 = stringBuilder;
		string text10 = "{targetNationNameWithArticle}";
		TINationState ref_nation2 = target.ref_nation;
		stringBuilder9.Replace(text10, (ref_nation2 != null) ? ref_nation2.displayNameWithArticle : null);
		StringBuilder stringBuilder10 = stringBuilder;
		string text11 = "{targetNationNameWithArticleCap}";
		TINationState ref_nation3 = target.ref_nation;
		stringBuilder10.Replace(text11, (ref_nation3 != null) ? ref_nation3.displayNameWithArticleCapitalized : null);
		StringBuilder stringBuilder11 = stringBuilder;
		string text12 = "{targetNationNameWithArticleAndPlacePrep}";
		TINationState ref_nation4 = target.ref_nation;
		stringBuilder11.Replace(text12, (ref_nation4 != null) ? ref_nation4.displayNameWithArticleAndPlacePrep : null);
		StringBuilder stringBuilder12 = stringBuilder;
		string text13 = "{targetNationAdjective}";
		TINationState ref_nation5 = target.ref_nation;
		stringBuilder12.Replace(text13, (ref_nation5 != null) ? ref_nation5.nationalAdjective : null);
		StringBuilder stringBuilder13 = stringBuilder;
		string text14 = "{targetRegionName}";
		TIRegionState ref_region = target.ref_region;
		stringBuilder13.Replace(text14, (ref_region != null) ? ref_region.displayName : null);
		StringBuilder stringBuilder14 = stringBuilder;
		string text15 = "{targetRegionNameSentIn}";
		TIRegionState ref_region2 = target.ref_region;
		stringBuilder14.Replace(text15, (ref_region2 != null) ? ref_region2.displayNameSentIn : null);
		StringBuilder stringBuilder15 = stringBuilder;
		string text16 = "{targetRegionNameSentOf}";
		TIRegionState ref_region3 = target.ref_region;
		stringBuilder15.Replace(text16, (ref_region3 != null) ? ref_region3.displayNameSentOf : null);
		StringBuilder stringBuilder16 = stringBuilder;
		string text17 = "{targetRegionBoostFacilityName}";
		TIRegionState ref_region4 = target.ref_region;
		string text18;
		if (ref_region4 == null)
		{
			text18 = null;
		}
		else
		{
			TIRegionSpaceFacilityState regionSpaceFacility = ref_region4.GetRegionSpaceFacility(SpaceFacilityType.launchFacility);
			text18 = ((regionSpaceFacility != null) ? regionSpaceFacility.displayName : null);
		}
		stringBuilder16.Replace(text17, text18);
		StringBuilder stringBuilder17 = stringBuilder;
		string text19 = "{secondaryFactionName}";
		string text20;
		if (secondaryTarget == null)
		{
			text20 = null;
		}
		else
		{
			TIFactionState ref_faction7 = secondaryTarget.ref_faction;
			text20 = ((ref_faction7 != null) ? ref_faction7.displayNameWithColor : null);
		}
		stringBuilder17.Replace(text19, text20);
		StringBuilder stringBuilder18 = stringBuilder;
		string text21 = "{secondaryFactionNameWithArticleCap}";
		string text22;
		if (secondaryTarget == null)
		{
			text22 = null;
		}
		else
		{
			TIFactionState ref_faction8 = secondaryTarget.ref_faction;
			text22 = ((ref_faction8 != null) ? ref_faction8.displayNameCapitalizedWithColor : null);
		}
		stringBuilder18.Replace(text21, text22);
		StringBuilder stringBuilder19 = stringBuilder;
		string text23 = "{secondaryTargetNationName}";
		string text24;
		if (secondaryTarget == null)
		{
			text24 = null;
		}
		else
		{
			TINationState ref_nation6 = secondaryTarget.ref_nation;
			text24 = ((ref_nation6 != null) ? ref_nation6.displayName : null);
		}
		stringBuilder19.Replace(text23, text24);
		StringBuilder stringBuilder20 = stringBuilder;
		string text25 = "{secondaryTargetNationNameWithArticle}";
		string text26;
		if (secondaryTarget == null)
		{
			text26 = null;
		}
		else
		{
			TINationState ref_nation7 = secondaryTarget.ref_nation;
			text26 = ((ref_nation7 != null) ? ref_nation7.displayNameWithArticle : null);
		}
		stringBuilder20.Replace(text25, text26);
		StringBuilder stringBuilder21 = stringBuilder;
		string text27 = "{secondaryTargetNationNameWithArticleCap}";
		string text28;
		if (secondaryTarget == null)
		{
			text28 = null;
		}
		else
		{
			TINationState ref_nation8 = secondaryTarget.ref_nation;
			text28 = ((ref_nation8 != null) ? ref_nation8.displayNameWithArticleCapitalized : null);
		}
		stringBuilder21.Replace(text27, text28);
		StringBuilder stringBuilder22 = stringBuilder;
		string text29 = "{secondaryTargetNationNameWithArticleAndPlacePrep}";
		string text30;
		if (secondaryTarget == null)
		{
			text30 = null;
		}
		else
		{
			TINationState ref_nation9 = secondaryTarget.ref_nation;
			text30 = ((ref_nation9 != null) ? ref_nation9.displayNameWithArticleAndPlacePrep : null);
		}
		stringBuilder22.Replace(text29, text30);
		StringBuilder stringBuilder23 = stringBuilder;
		string text31 = "{secondaryTargetNationAdjective}";
		string text32;
		if (secondaryTarget == null)
		{
			text32 = null;
		}
		else
		{
			TINationState ref_nation10 = secondaryTarget.ref_nation;
			text32 = ((ref_nation10 != null) ? ref_nation10.nationalAdjective : null);
		}
		stringBuilder23.Replace(text31, text32);
		StringBuilder stringBuilder24 = stringBuilder;
		string text33 = "{secondaryTargetRegionName}";
		string text34;
		if (secondaryTarget == null)
		{
			text34 = null;
		}
		else
		{
			TIRegionState ref_region5 = secondaryTarget.ref_region;
			text34 = ((ref_region5 != null) ? ref_region5.displayName : null);
		}
		stringBuilder24.Replace(text33, text34);
		StringBuilder stringBuilder25 = stringBuilder;
		string text35 = "{targetHabName}";
		TIHabState ref_hab = target.ref_hab;
		stringBuilder25.Replace(text35, (ref_hab != null) ? ref_hab.displayName : null);
		StringBuilder stringBuilder26 = stringBuilder;
		string text36 = "{secondaryTargetHabName}";
		string text37;
		if (secondaryTarget == null)
		{
			text37 = null;
		}
		else
		{
			TIHabState ref_hab2 = secondaryTarget.ref_hab;
			text37 = ((ref_hab2 != null) ? ref_hab2.displayName : null);
		}
		stringBuilder26.Replace(text36, text37);
		StringBuilder stringBuilder27 = stringBuilder;
		string text38 = "{targetHabSiteName}";
		TIHabSiteState ref_habSite = target.ref_habSite;
		stringBuilder27.Replace(text38, (ref_habSite != null) ? ref_habSite.displayName : null);
		StringBuilder stringBuilder28 = stringBuilder;
		string text39 = "{targetNaturalSpaceObjectName}";
		TINaturalSpaceObjectState ref_naturalSpaceObject = target.ref_naturalSpaceObject;
		stringBuilder28.Replace(text39, (ref_naturalSpaceObject != null) ? ref_naturalSpaceObject.displayName : null);
		StringBuilder stringBuilder29 = stringBuilder;
		string text40 = "{secondaryTargetNaturalSpaceObjectName}";
		string text41;
		if (secondaryTarget == null)
		{
			text41 = null;
		}
		else
		{
			TINaturalSpaceObjectState ref_naturalSpaceObject2 = secondaryTarget.ref_naturalSpaceObject;
			text41 = ((ref_naturalSpaceObject2 != null) ? ref_naturalSpaceObject2.displayName : null);
		}
		stringBuilder29.Replace(text40, text41);
		StringBuilder stringBuilder30 = stringBuilder;
		string text42 = "{targetSunOrbitingRelatedObjectName}";
		TINaturalSpaceObjectState ref_naturalSpaceObject3 = target.ref_naturalSpaceObject;
		string text43;
		if (ref_naturalSpaceObject3 == null)
		{
			text43 = null;
		}
		else
		{
			TISpaceObjectState getSunOrbitingRelatedObject = ref_naturalSpaceObject3.GetSunOrbitingRelatedObject;
			text43 = ((getSunOrbitingRelatedObject != null) ? getSunOrbitingRelatedObject.displayName : null);
		}
		stringBuilder30.Replace(text42, text43);
		StringBuilder stringBuilder31 = stringBuilder;
		string text44 = "{targetOrbitName}";
		TIOrbitState ref_orbit = target.ref_orbit;
		stringBuilder31.Replace(text44, (ref_orbit != null) ? ref_orbit.displayName : null);
		StringBuilder stringBuilder32 = stringBuilder;
		string text45 = "{targetArmyName}";
		TIArmyState ref_army = target.ref_army;
		stringBuilder32.Replace(text45, (ref_army != null) ? ref_army.displayName : null);
		StringBuilder stringBuilder33 = stringBuilder;
		string text46 = "{targetArmyNameWithArticle}";
		TIArmyState ref_army2 = target.ref_army;
		stringBuilder33.Replace(text46, (ref_army2 != null) ? ref_army2.displayNameWithArticle : null);
		StringBuilder stringBuilder34 = stringBuilder;
		string text47 = "{targetArmyNameWithArticleCap}";
		TIArmyState ref_army3 = target.ref_army;
		stringBuilder34.Replace(text47, (ref_army3 != null) ? ref_army3.displayNameWithArticleCapitalized : null);
		StringBuilder stringBuilder35 = stringBuilder;
		string text48 = "{targetCouncilorFullName}";
		TICouncilorState ref_councilor = target.ref_councilor;
		stringBuilder35.Replace(text48, (ref_councilor != null) ? ref_councilor.displayName : null);
		StringBuilder stringBuilder36 = stringBuilder;
		string text49 = "{targetCouncilorPersonalName}";
		TICouncilorState ref_councilor2 = target.ref_councilor;
		stringBuilder36.Replace(text49, (ref_councilor2 != null) ? ref_councilor2.personalName : null);
		StringBuilder stringBuilder37 = stringBuilder;
		string text50 = "{targetCouncilorFamilyName}";
		TICouncilorState ref_councilor3 = target.ref_councilor;
		stringBuilder37.Replace(text50, (ref_councilor3 != null) ? ref_councilor3.familyName : null);
		StringBuilder stringBuilder38 = stringBuilder;
		string text51 = "{targetCouncilorSubjectivePronoun}";
		TICouncilorState ref_councilor4 = target.ref_councilor;
		stringBuilder38.Replace(text51, (ref_councilor4 != null) ? ref_councilor4.subjectivePronoun(false) : null);
		StringBuilder stringBuilder39 = stringBuilder;
		string text52 = "{targetCouncilorSubjectivePronounCap}";
		TICouncilorState ref_councilor5 = target.ref_councilor;
		stringBuilder39.Replace(text52, Utilities.Capitalize((ref_councilor5 != null) ? ref_councilor5.subjectivePronoun(true) : null));
		StringBuilder stringBuilder40 = stringBuilder;
		string text53 = "{targetCouncilorObjectivePronoun}";
		TICouncilorState ref_councilor6 = target.ref_councilor;
		stringBuilder40.Replace(text53, (ref_councilor6 != null) ? ref_councilor6.objectivePronoun(false) : null);
		StringBuilder stringBuilder41 = stringBuilder;
		string text54 = "{targetCouncilorObjectivePronounCap}";
		TICouncilorState ref_councilor7 = target.ref_councilor;
		stringBuilder41.Replace(text54, Utilities.Capitalize((ref_councilor7 != null) ? ref_councilor7.objectivePronoun(true) : null));
		StringBuilder stringBuilder42 = stringBuilder;
		string text55 = "{targetCouncilorPossessivePronoun}";
		TICouncilorState ref_councilor8 = target.ref_councilor;
		stringBuilder42.Replace(text55, (ref_councilor8 != null) ? ref_councilor8.possessivePronoun(false) : null);
		StringBuilder stringBuilder43 = stringBuilder;
		string text56 = "{targetCouncilorPossessivePronounCap}";
		TICouncilorState ref_councilor9 = target.ref_councilor;
		stringBuilder43.Replace(text56, Utilities.Capitalize((ref_councilor9 != null) ? ref_councilor9.possessivePronoun(true) : null));
		StringBuilder stringBuilder44 = stringBuilder;
		string text57 = "{targetCouncilorHomeNationWithArticle}";
		TICouncilorState ref_councilor10 = target.ref_councilor;
		stringBuilder44.Replace(text57, (ref_councilor10 != null) ? ref_councilor10.homeNation.displayNameWithArticle : null);
		StringBuilder stringBuilder45 = stringBuilder;
		string text58 = "{targetCouncilorHomeNationWithArticleCap}";
		TICouncilorState ref_councilor11 = target.ref_councilor;
		stringBuilder45.Replace(text58, (ref_councilor11 != null) ? ref_councilor11.homeNation.displayNameWithArticleCapitalized : null);
		StringBuilder stringBuilder46 = stringBuilder;
		string text59 = "{targetCouncilorHomeRegionName}";
		TICouncilorState ref_councilor12 = target.ref_councilor;
		stringBuilder46.Replace(text59, (ref_councilor12 != null) ? ref_councilor12.homeRegion.displayName : null);
		StringBuilder stringBuilder47 = stringBuilder;
		string text60 = "{secondaryTargetCouncilorFullName}";
		string text61;
		if (secondaryTarget == null)
		{
			text61 = null;
		}
		else
		{
			TICouncilorState ref_councilor13 = secondaryTarget.ref_councilor;
			text61 = ((ref_councilor13 != null) ? ref_councilor13.displayName : null);
		}
		stringBuilder47.Replace(text60, text61);
		StringBuilder stringBuilder48 = stringBuilder;
		string text62 = "{secondaryTargetCouncilorPersonalName}";
		string text63;
		if (secondaryTarget == null)
		{
			text63 = null;
		}
		else
		{
			TICouncilorState ref_councilor14 = secondaryTarget.ref_councilor;
			text63 = ((ref_councilor14 != null) ? ref_councilor14.personalName : null);
		}
		stringBuilder48.Replace(text62, text63);
		StringBuilder stringBuilder49 = stringBuilder;
		string text64 = "{secondaryTargetCouncilorFamilyName}";
		string text65;
		if (secondaryTarget == null)
		{
			text65 = null;
		}
		else
		{
			TICouncilorState ref_councilor15 = secondaryTarget.ref_councilor;
			text65 = ((ref_councilor15 != null) ? ref_councilor15.familyName : null);
		}
		stringBuilder49.Replace(text64, text65);
		StringBuilder stringBuilder50 = stringBuilder;
		string text66 = "{secondaryTargetCouncilorPossessivePronoun}";
		string text67;
		if (secondaryTarget == null)
		{
			text67 = null;
		}
		else
		{
			TICouncilorState ref_councilor16 = secondaryTarget.ref_councilor;
			text67 = ((ref_councilor16 != null) ? ref_councilor16.possessivePronoun(false) : null);
		}
		stringBuilder50.Replace(text66, text67);
		StringBuilder stringBuilder51 = stringBuilder;
		string text68 = "{secondaryTargetCouncilorHomeNationWithArticle}";
		string text69;
		if (secondaryTarget == null)
		{
			text69 = null;
		}
		else
		{
			TICouncilorState ref_councilor17 = secondaryTarget.ref_councilor;
			text69 = ((ref_councilor17 != null) ? ref_councilor17.homeNation.displayNameWithArticle : null);
		}
		stringBuilder51.Replace(text68, text69);
		StringBuilder stringBuilder52 = stringBuilder;
		string text70 = "{secondaryTargetCouncilorHomeNationWithArticleCap}";
		string text71;
		if (secondaryTarget == null)
		{
			text71 = null;
		}
		else
		{
			TICouncilorState ref_councilor18 = secondaryTarget.ref_councilor;
			text71 = ((ref_councilor18 != null) ? ref_councilor18.homeNation.displayNameWithArticleCapitalized : null);
		}
		stringBuilder52.Replace(text70, text71);
		StringBuilder stringBuilder53 = stringBuilder;
		string text72 = "{secondaryTargetCouncilorHomeRegionName}";
		string text73;
		if (secondaryTarget == null)
		{
			text73 = null;
		}
		else
		{
			TICouncilorState ref_councilor19 = secondaryTarget.ref_councilor;
			text73 = ((ref_councilor19 != null) ? ref_councilor19.homeRegion.displayName : null);
		}
		stringBuilder53.Replace(text72, text73);
		StringBuilder stringBuilder54 = stringBuilder;
		string text74 = "{targetSpaceShipName}";
		TISpaceShipState ref_ship = target.ref_ship;
		stringBuilder54.Replace(text74, (ref_ship != null) ? ref_ship.displayName : null);
		StringBuilder stringBuilder55 = stringBuilder;
		string text75 = "{secondaryTargetSpaceShipName}";
		string text76;
		if (secondaryTarget == null)
		{
			text76 = null;
		}
		else
		{
			TISpaceShipState ref_ship2 = secondaryTarget.ref_ship;
			text76 = ((ref_ship2 != null) ? ref_ship2.displayName : null);
		}
		stringBuilder55.Replace(text75, text76);
		StringBuilder stringBuilder56 = stringBuilder;
		string text77 = "{targetSpaceFleetName}";
		TISpaceFleetState ref_fleet = target.ref_fleet;
		stringBuilder56.Replace(text77, (ref_fleet != null) ? ref_fleet.GetDisplayName(GameControl.control.activePlayer) : null);
		StringBuilder stringBuilder57 = stringBuilder;
		string text78 = "{secondaryTargetSpaceFleetName}";
		string text79;
		if (secondaryTarget == null)
		{
			text79 = null;
		}
		else
		{
			TISpaceFleetState ref_fleet2 = secondaryTarget.ref_fleet;
			text79 = ((ref_fleet2 != null) ? ref_fleet2.GetDisplayName(GameControl.control.activePlayer) : null);
		}
		stringBuilder57.Replace(text78, text79);
		StringBuilder stringBuilder58 = stringBuilder;
		string text80 = "{targetOfficerFullName}";
		TIOfficerState ref_officer = target.ref_officer;
		stringBuilder58.Replace(text80, (ref_officer != null) ? ref_officer.officerName : null);
		StringBuilder stringBuilder59 = stringBuilder;
		string text81 = "{targetOfficerFullNameWithRank}";
		TIOfficerState ref_officer2 = target.ref_officer;
		stringBuilder59.Replace(text81, (ref_officer2 != null) ? ref_officer2.displayName : null);
		StringBuilder stringBuilder60 = stringBuilder;
		string text82 = "{targetOfficerFullNameWithRankAndJob}";
		TIOfficerState ref_officer3 = target.ref_officer;
		stringBuilder60.Replace(text82, (ref_officer3 != null) ? ref_officer3.DisplayNameAndJob : null);
		StringBuilder stringBuilder61 = stringBuilder;
		string text83 = "{targetOfficerRank}";
		TIOfficerState ref_officer4 = target.ref_officer;
		stringBuilder61.Replace(text83, (ref_officer4 != null) ? ref_officer4.template.GetRankString(target.ref_officer.maxRank) : null);
		StringBuilder stringBuilder62 = stringBuilder;
		string text84 = "{targetOfficerNextRank}";
		TIOfficerState ref_officer5 = target.ref_officer;
		stringBuilder62.Replace(text84, (ref_officer5 != null) ? ref_officer5.template.GetRankString(target.ref_officer.maxRank + 1) : null);
		StringBuilder stringBuilder63 = stringBuilder;
		string text85 = "{targetOfficerJob}";
		TIOfficerState ref_officer6 = target.ref_officer;
		stringBuilder63.Replace(text85, (ref_officer6 != null) ? ref_officer6.template.displayName : null);
		StringBuilder stringBuilder64 = stringBuilder;
		string text86 = "{secondaryTargetOfficerFullName}";
		string text87;
		if (secondaryTarget == null)
		{
			text87 = null;
		}
		else
		{
			TIOfficerState ref_officer7 = secondaryTarget.ref_officer;
			text87 = ((ref_officer7 != null) ? ref_officer7.officerName : null);
		}
		stringBuilder64.Replace(text86, text87);
		StringBuilder stringBuilder65 = stringBuilder;
		string text88 = "{secondaryTargetOfficerFullNameWithRank}";
		string text89;
		if (secondaryTarget == null)
		{
			text89 = null;
		}
		else
		{
			TIOfficerState ref_officer8 = secondaryTarget.ref_officer;
			text89 = ((ref_officer8 != null) ? ref_officer8.displayName : null);
		}
		stringBuilder65.Replace(text88, text89);
		StringBuilder stringBuilder66 = stringBuilder;
		string text90 = "{secondaryTargetOfficerFullNameWithRankAndJob}";
		string text91;
		if (secondaryTarget == null)
		{
			text91 = null;
		}
		else
		{
			TIOfficerState ref_officer9 = secondaryTarget.ref_officer;
			text91 = ((ref_officer9 != null) ? ref_officer9.DisplayNameAndJob : null);
		}
		stringBuilder66.Replace(text90, text91);
		StringBuilder stringBuilder67 = stringBuilder;
		string text92 = "{secondaryTargetOfficerRank}";
		string text93;
		if (secondaryTarget == null)
		{
			text93 = null;
		}
		else
		{
			TIOfficerState ref_officer10 = secondaryTarget.ref_officer;
			text93 = ((ref_officer10 != null) ? ref_officer10.template.GetRankString(target.ref_officer.maxRank) : null);
		}
		stringBuilder67.Replace(text92, text93);
		StringBuilder stringBuilder68 = stringBuilder;
		string text94 = "{secondaryTargetOfficerNextRank}";
		string text95;
		if (secondaryTarget == null)
		{
			text95 = null;
		}
		else
		{
			TIOfficerState ref_officer11 = secondaryTarget.ref_officer;
			text95 = ((ref_officer11 != null) ? ref_officer11.template.GetRankString(target.ref_officer.maxRank + 1) : null);
		}
		stringBuilder68.Replace(text94, text95);
		StringBuilder stringBuilder69 = stringBuilder;
		string text96 = "{secondaryTargetOfficerJob}";
		string text97;
		if (secondaryTarget == null)
		{
			text97 = null;
		}
		else
		{
			TIOfficerState ref_officer12 = secondaryTarget.ref_officer;
			text97 = ((ref_officer12 != null) ? ref_officer12.template.displayName : null);
		}
		stringBuilder69.Replace(text96, text97);
		if (!isSummary)
		{
			stringBuilder.Replace("{summary}", this.summary(actingState, target, secondaryTarget));
		}
		return stringBuilder;
	}

	// Token: 0x0600093E RID: 2366 RVA: 0x0002E5A1 File Offset: 0x0002C7A1
	public bool ReportOutcome(NarrativeEventOption selectedOption, NarrativeEventOutcome outcome, TIFactionState faction, TIGameState targetState, TIGameState secondaryState)
	{
		return outcome.forceAlert || (selectedOption.possibleOutcomes(faction, targetState, secondaryState).Count > 1 && outcome.ReportOutcome(targetState));
	}

	// Token: 0x04000793 RID: 1939
	public string illustrationResource;

	// Token: 0x04000794 RID: 1940
	public string soundResource;

	// Token: 0x04000795 RID: 1941
	public bool requiresAliens;

	// Token: 0x04000796 RID: 1942
	public int? year;

	// Token: 0x04000797 RID: 1943
	public int? endYear;

	// Token: 0x04000798 RID: 1944
	public int? earliestMonth;

	// Token: 0x04000799 RID: 1945
	public int? latestMonth;

	// Token: 0x0400079A RID: 1946
	public string reqTechDataName;

	// Token: 0x0400079B RID: 1947
	public bool reqEventUnlock;

	// Token: 0x0400079C RID: 1948
	public PublicityType logPublicity;

	// Token: 0x0400079D RID: 1949
	public PublicityType alertPublicity;

	// Token: 0x0400079E RID: 1950
	public RepeatableStatus repeatable;

	// Token: 0x0400079F RID: 1951
	public int numOptions;

	// Token: 0x040007A0 RID: 1952
	public bool forceEvent;

	// Token: 0x040007A1 RID: 1953
	public float baseWeight;

	// Token: 0x040007A2 RID: 1954
	public float monthlyWeightDelta;

	// Token: 0x040007A3 RID: 1955
	public float altMonthlyWeightDelta;

	// Token: 0x040007A4 RID: 1956
	public float weightDeltaWhenTriggered;

	// Token: 0x040007A5 RID: 1957
	public NarrativeEventWeightModifier altBaseWeight;

	// Token: 0x040007A6 RID: 1958
	public int global_cooldown_months;

	// Token: 0x040007A7 RID: 1959
	public int target_cooldown_months;

	// Token: 0x040007A8 RID: 1960
	public NarrativeEventTargetType targetType;

	// Token: 0x040007A9 RID: 1961
	public bool hitAllQualifyingTargets;

	// Token: 0x040007AA RID: 1962
	public bool firstTargetNotificationOnly;

	// Token: 0x040007AB RID: 1963
	public List<string> possibleTargetDataNames = new List<string>();

	// Token: 0x040007AC RID: 1964
	public List<TICondition> targetConditions;

	// Token: 0x040007AD RID: 1965
	public List<NarrativeEventWeightModifier> targetWeightModifiers = new List<NarrativeEventWeightModifier>();

	// Token: 0x040007AE RID: 1966
	public EffectSecondaryStateType secondaryStateType;

	// Token: 0x040007AF RID: 1967
	public List<TICondition> secondaryStateConditions;

	// Token: 0x040007B0 RID: 1968
	public bool sameSecondaryForAllTargets;

	// Token: 0x040007B1 RID: 1969
	public List<string> possibleSecondaryStateDataNames = new List<string>();

	// Token: 0x040007B2 RID: 1970
	public List<NarrativeEventWeightModifier> secondaryWeightModifiers = new List<NarrativeEventWeightModifier>();

	// Token: 0x040007B3 RID: 1971
	public List<NarrativeEventOption> eventOptions = new List<NarrativeEventOption>();
}
