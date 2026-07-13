using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000289 RID: 649
public class TIMissionTemplate : TIDataTemplate
{
	// Token: 0x17000106 RID: 262
	// (get) Token: 0x060008D8 RID: 2264 RVA: 0x00029A38 File Offset: 0x00027C38
	public CouncilorAttribute primaryAttackerStat
	{
		get
		{
			if (!this._primaryAttackerStatSet)
			{
				foreach (TIMissionModifier timissionModifier in this.resolutionMethod.attackingModifiers)
				{
					if (timissionModifier.GetType() == typeof(TIMissionModifier_CouncilorAttackStat))
					{
						this._primaryAttackerStat = (timissionModifier as TIMissionModifier_CouncilorAttackStat).attackerAttribute;
						break;
					}
				}
				this._primaryAttackerStatSet = true;
			}
			return this._primaryAttackerStat;
		}
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x00029AC8 File Offset: 0x00027CC8
	public CouncilorAttribute primaryDefenderStat()
	{
		if (!this._primaryDefenderStatSet)
		{
			foreach (TIMissionModifier timissionModifier in this.resolutionMethod.defendingModifiers)
			{
				if (timissionModifier.GetType() == typeof(TIMissionModifier_CouncilorDefendStat))
				{
					this._primaryDefenderStat = (timissionModifier as TIMissionModifier_CouncilorDefendStat).defenderAttribute;
					break;
				}
			}
			this._primaryDefenderStatSet = true;
		}
		return this._primaryDefenderStat;
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x060008DA RID: 2266 RVA: 0x00029B58 File Offset: 0x00027D58
	public FactionResource primaryResource
	{
		get
		{
			if (!this.hasCost)
			{
				return FactionResource.None;
			}
			return this.cost.resourceType;
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x060008DB RID: 2267 RVA: 0x00029B6F File Offset: 0x00027D6F
	public bool ContestedMission
	{
		get
		{
			return this.resolutionMethod.GetType() == typeof(TIMissionResolution_Contested);
		}
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x060008DC RID: 2268 RVA: 0x00029B8B File Offset: 0x00027D8B
	public bool hasCost
	{
		get
		{
			return this.cost != null;
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x060008DD RID: 2269 RVA: 0x00029B96 File Offset: 0x00027D96
	public bool UsesSlider
	{
		get
		{
			return this.hasCost && this.cost.GetType() == typeof(TIMissionCost_Bonus);
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x060008DE RID: 2270 RVA: 0x00029BBC File Offset: 0x00027DBC
	public bool IsVictoryMission
	{
		get
		{
			return this.targetEffects.Concat<TIMissionEffect>(this.councilorEffects).Any<TIMissionEffect>((TIMissionEffect x) => x is TIMissionEffect_Win);
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x060008DF RID: 2271 RVA: 0x00029BF4 File Offset: 0x00027DF4
	public string description
	{
		get
		{
			return new StringBuilder(Loc.T(new StringBuilder(base.GetType().Name).Append(".description.").Append(base.dataName).ToString())).Append(this.keyValues).ToString();
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00029C48 File Offset: 0x00027E48
	public string descriptionWithTiming
	{
		get
		{
			return new StringBuilder(this.description).AppendLine().AppendLine().AppendLine(Loc.T(new StringBuilder("TIMission.Timing.").Append(this.resolutionOrder.ToString()).ToString()))
				.ToString();
		}
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x00029C98 File Offset: 0x00027E98
	public string CriticalSuccessText(params string[] args)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".CriticalSuccess.").Append(base.dataName).ToString(), args);
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x00029CD8 File Offset: 0x00027ED8
	public string SuccessText(params string[] args)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".Success.").Append(base.dataName).ToString(), args);
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x00029D18 File Offset: 0x00027F18
	public string FailureText(params string[] args)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".Failure.").Append(base.dataName).ToString(), args);
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x00029D58 File Offset: 0x00027F58
	public string CriticalFailureText(params string[] args)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".CriticalFailure.").Append(base.dataName).ToString(), args);
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00029D97 File Offset: 0x00027F97
	public string missionIconImagePath_On
	{
		get
		{
			return new StringBuilder(this.missionIconImagePath).Append("_on").ToString();
		}
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00029DB3 File Offset: 0x00027FB3
	public string missionIconImagePath_Off
	{
		get
		{
			return new StringBuilder(this.missionIconImagePath).Append("_off").ToString();
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00029DCF File Offset: 0x00027FCF
	public string iconAnimationController
	{
		get
		{
			return new StringBuilder(base.dataName).Append("/").Append(base.dataName).Append("_Animator")
				.ToString();
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00029E00 File Offset: 0x00028000
	public string pendingAnimation
	{
		get
		{
			return new StringBuilder(base.dataName).Append("/").Append(base.dataName).Append("_SS_P")
				.ToString();
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00029E31 File Offset: 0x00028031
	public string resolvingAnimation
	{
		get
		{
			return new StringBuilder(base.dataName).Append("/").Append(base.dataName).Append("_SS_R")
				.ToString();
		}
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x00029E64 File Offset: 0x00028064
	public string GetCompletedIllustrationResource(TIGameState missionTarget, TIControlPoint targetControlPoint)
	{
		List<string> list = this.completedIllustrationResource;
		if (list == null || list.Count <= 0)
		{
			return string.Empty;
		}
		string text = this.completedIllustrationResource[0];
		if (text != null)
		{
			if (text == "special_ControlPoint")
			{
				return ((targetControlPoint != null) ? targetControlPoint.GetIllustrationPath() : null) ?? string.Empty;
			}
			if (text == "special_AlienAssetDestroyed")
			{
				return missionTarget.ref_regionAlienAsset.GetDestroyedIllustrationPath();
			}
		}
		if (this.completedIllustrationResource.Count >= 3 && !string.IsNullOrEmpty(this.completedIllustrationResource[2]))
		{
			TIFactionState ref_faction = missionTarget.ref_faction;
			if (ref_faction != null && ref_faction.IsAlienFaction)
			{
				return this.completedIllustrationResource[2];
			}
		}
		if (this.completedIllustrationResource.Count >= 2 && !string.IsNullOrEmpty(this.completedIllustrationResource[1]) && missionTarget.inSpace)
		{
			return this.completedIllustrationResource[1];
		}
		return this.completedIllustrationResource[0];
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060008EB RID: 2283 RVA: 0x00029F64 File Offset: 0x00028164
	public string keyValues
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			CouncilorAttribute primaryAttackerStat = this.primaryAttackerStat;
			if (primaryAttackerStat != CouncilorAttribute.None)
			{
				stringBuilder.Append(" ").Append(Loc.T("UI.Councilor.MissionKeyStat", new object[] { TIUtilities.InlineAttributeStr(primaryAttackerStat) }));
			}
			FactionResource primaryResource = this.primaryResource;
			if (this.primaryResource != FactionResource.None)
			{
				if (this.cost is TIMissionCost_FlatOnEarth)
				{
					stringBuilder.Append(" ").Append(Loc.T("UI.Councilor.MissionResource_FlatOnEarth", new object[]
					{
						TIUtilities.FormatSmallNumber(this.cost.value, 7, 0, true, false),
						TIUtilities.InlineResourceStr(primaryResource)
					}));
				}
				else if (this.cost is TIMissionCost_Flat)
				{
					stringBuilder.Append(" ").Append(Loc.T("UI.Councilor.MissionResource_Flat", new object[]
					{
						TIUtilities.FormatSmallNumber(this.cost.value, 7, 0, true, false),
						TIUtilities.InlineResourceStr(primaryResource)
					}));
				}
				else
				{
					stringBuilder.Append(" ").Append(Loc.T("UI.Councilor.MissionResource", new object[] { TIUtilities.InlineResourceStr(primaryResource) }));
				}
			}
			return stringBuilder.ToString();
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060008EC RID: 2284 RVA: 0x0002A090 File Offset: 0x00028290
	public string multiLineDescriptionWithModifiers
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(TIUtilities.HighlightLine(this.displayName)).AppendLine().AppendLine().Append(this.descriptionWithTiming)
				.AppendLine();
			if (this.ContestedMission)
			{
				if (this.resolutionMethod.attackingModifiers.Count > 0)
				{
					stringBuilder.AppendLine(Loc.T("TIMission_AttackerModifiers"));
					foreach (TIMissionModifier timissionModifier in this.resolutionMethod.attackingModifiers)
					{
						TIMissionModifier_HideInCodex timissionModifier_HideInCodex = timissionModifier as TIMissionModifier_HideInCodex;
						if (timissionModifier_HideInCodex != null)
						{
							if (timissionModifier_HideInCodex.ShowCondition(GameControl.control.activePlayer))
							{
								stringBuilder.AppendLine(timissionModifier.displayName);
							}
						}
						else if (!(timissionModifier is TIMissionModifier_ResourceSpent))
						{
							stringBuilder.AppendLine(timissionModifier.displayName);
						}
					}
					stringBuilder.AppendLine();
				}
				if (this.resolutionMethod.defendingModifiers.Count > 0)
				{
					stringBuilder.AppendLine(Loc.T("TIMission_DefenderModifiers"));
					foreach (TIMissionModifier timissionModifier2 in this.resolutionMethod.defendingModifiers)
					{
						TIMissionModifier_HideInCodex timissionModifier_HideInCodex2 = timissionModifier2 as TIMissionModifier_HideInCodex;
						if (timissionModifier_HideInCodex2 != null)
						{
							if (timissionModifier_HideInCodex2.ShowCondition(GameControl.control.activePlayer))
							{
								stringBuilder.AppendLine(timissionModifier2.displayName);
							}
						}
						else
						{
							stringBuilder.AppendLine(timissionModifier2.displayName);
						}
					}
				}
			}
			return stringBuilder.ToString();
		}
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x0002A234 File Offset: 0x00028434
	public TIMissionTemplate(string name)
		: base(name)
	{
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x0002A2B0 File Offset: 0x000284B0
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TIMissionState>();
		}
		return tigameState;
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0002A2D4 File Offset: 0x000284D4
	public IList<TIGameState> GetValidTargets(TICouncilorState councilor)
	{
		return this.target.GetValidTargets(this, councilor);
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0002A2E4 File Offset: 0x000284E4
	public bool CanAfford(TIFactionState faction, TICouncilorState councilor = null)
	{
		if (this.hasCost)
		{
			TIMissionCost_Flat timissionCost_Flat = this.cost as TIMissionCost_Flat;
			if (timissionCost_Flat != null)
			{
				if (councilor != null)
				{
					TIMissionState activeMission = councilor.activeMission;
					if (activeMission != null && TIMissionPhaseState.InMissionPhase() && activeMission.missionTemplate.cost != null && activeMission.missionTemplate.cost.resourceType == timissionCost_Flat.resourceType)
					{
						float resources = activeMission.resources;
						return faction.GetCurrentResourceAmount(timissionCost_Flat.resourceType) + resources >= this.cost.value;
					}
				}
				return faction.GetCurrentResourceAmount(timissionCost_Flat.resourceType) >= this.cost.value;
			}
		}
		return true;
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x0002A398 File Offset: 0x00028598
	public static string MissionTargetingList(TIFactionState faction, TIGameState target)
	{
		List<MissionOption> list = new List<MissionOption>();
		foreach (TICouncilorState ticouncilorState in faction.activeCouncilors)
		{
			list.AddRange(ticouncilorState.MissionOptionsForTarget(target));
		}
		list = (from x in list
			orderby x.mission.sortOrder, x.baseChance descending
			select x).ToList<MissionOption>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (MissionOption missionOption in list)
		{
			stringBuilder.Append(missionOption.councilor.displayName).Append(" ").Append(missionOption.mission.displayName)
				.Append(" ")
				.Append(missionOption.baseChance.ToPercent("P0"))
				.AppendLine();
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0002A4E0 File Offset: 0x000286E0
	public string MissionDetailText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<TIMissionModifier> list = new List<TIMissionModifier>(this.resolutionMethod.attackingModifiers);
		if (list.Count > 0)
		{
			foreach (TIMissionModifier timissionModifier in this.resolutionMethod.attackingModifiers)
			{
				TIMissionModifier_HideInCodex timissionModifier_HideInCodex = timissionModifier as TIMissionModifier_HideInCodex;
				if (timissionModifier_HideInCodex != null && !timissionModifier_HideInCodex.ShowCondition(GameControl.control.activePlayer))
				{
					list.Remove(timissionModifier);
				}
			}
		}
		List<TIMissionModifier> list2 = new List<TIMissionModifier>(this.resolutionMethod.defendingModifiers);
		if (list2.Count > 0)
		{
			foreach (TIMissionModifier timissionModifier2 in this.resolutionMethod.defendingModifiers)
			{
				TIMissionModifier_HideInCodex timissionModifier_HideInCodex2 = timissionModifier2 as TIMissionModifier_HideInCodex;
				if (timissionModifier_HideInCodex2 != null && !timissionModifier_HideInCodex2.ShowCondition(GameControl.control.activePlayer))
				{
					list2.Remove(timissionModifier2);
				}
			}
		}
		for (int i = 0; i < Math.Max(list.Count, list2.Count); i++)
		{
			if (i == 0 && ((list != null && list[i] != null) || (list2 != null && list2[i] != null)))
			{
				stringBuilder.AppendLine(Loc.T("TIMissionModifier.CodexHeader"));
			}
			if (i < ((list != null) ? list.Count : 0) && list[i] != null)
			{
				if (list[i] is TIMissionModifier_ResourceSpent)
				{
					stringBuilder.Append(Loc.T("TIMissionModifier.Spend", new object[] { TIUtilities.GetResourceString(this.cost.resourceType) }));
				}
				else
				{
					stringBuilder.Append(list[i].displayName);
				}
			}
			if (i < ((list2 != null) ? list2.Count : 0) && list2[i] != null)
			{
				TIMissionModifier_FlatModifier timissionModifier_FlatModifier = list2[i] as TIMissionModifier_FlatModifier;
				if (timissionModifier_FlatModifier != null)
				{
					stringBuilder.Append("<line-height=0.01%>\n<align=\"right\">").Append(Loc.T("TIMissionModifier.Flat", new object[]
					{
						list2[i].displayName,
						timissionModifier_FlatModifier.flatModifier
					})).Append("</align></line-height>");
				}
				else
				{
					stringBuilder.Append("<line-height=0.01%>\n<align=\"right\">").Append(list2[i].displayName).Append("</align></line-height>");
				}
			}
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000625 RID: 1573
	public bool baseMission;

	// Token: 0x04000626 RID: 1574
	public float[] noise = new float[6];

	// Token: 0x04000627 RID: 1575
	public float[] hate = new float[6];

	// Token: 0x04000628 RID: 1576
	public int XPonSuccess;

	// Token: 0x04000629 RID: 1577
	public int resolutionOrder;

	// Token: 0x0400062A RID: 1578
	public MissionMovementRule movementRule;

	// Token: 0x0400062B RID: 1579
	public TIMissionResolution resolutionMethod;

	// Token: 0x0400062C RID: 1580
	public List<Context> attackerContexts = new List<Context>();

	// Token: 0x0400062D RID: 1581
	public List<Context> defenderContexts = new List<Context>();

	// Token: 0x0400062E RID: 1582
	public List<TIMissionEffect> targetEffects = new List<TIMissionEffect>();

	// Token: 0x0400062F RID: 1583
	public List<TIMissionEffect> councilorEffects = new List<TIMissionEffect>();

	// Token: 0x04000630 RID: 1584
	public IMissionTarget target;

	// Token: 0x04000631 RID: 1585
	public List<TIMissionCondition> conditions = new List<TIMissionCondition>();

	// Token: 0x04000632 RID: 1586
	public TIMissionCost cost;

	// Token: 0x04000633 RID: 1587
	public int sortOrder;

	// Token: 0x04000634 RID: 1588
	public MissionContext missionContext;

	// Token: 0x04000635 RID: 1589
	public bool persistentEffect;

	// Token: 0x04000636 RID: 1590
	public float utilityScore;

	// Token: 0x04000637 RID: 1591
	public bool AIDoubleUpAllowed;

	// Token: 0x04000638 RID: 1592
	public int maximumTargetOptionCount = int.MaxValue;

	// Token: 0x04000639 RID: 1593
	public bool specialPost;

	// Token: 0x0400063A RID: 1594
	public bool permanentAssignment;

	// Token: 0x0400063B RID: 1595
	public bool debugForced;

	// Token: 0x0400063C RID: 1596
	public string knowledgeProject;

	// Token: 0x0400063D RID: 1597
	public string successSFX;

	// Token: 0x0400063E RID: 1598
	public string successSFXAlienSpecial;

	// Token: 0x0400063F RID: 1599
	public bool UIalertEnemyOnFail;

	// Token: 0x04000640 RID: 1600
	public bool allowedForAutoDefense;

	// Token: 0x04000641 RID: 1601
	private CouncilorAttribute _primaryAttackerStat;

	// Token: 0x04000642 RID: 1602
	private bool _primaryAttackerStatSet;

	// Token: 0x04000643 RID: 1603
	private CouncilorAttribute _primaryDefenderStat;

	// Token: 0x04000644 RID: 1604
	private bool _primaryDefenderStatSet;

	// Token: 0x04000645 RID: 1605
	public string missionIconImagePath;

	// Token: 0x04000646 RID: 1606
	public List<string> completedIllustrationResource = new List<string>();

	// Token: 0x04000647 RID: 1607
	public Type targetingMethodType;
}
