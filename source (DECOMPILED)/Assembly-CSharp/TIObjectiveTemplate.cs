using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002D3 RID: 723
public class TIObjectiveTemplate : TIDataTemplate
{
	// Token: 0x06000AB0 RID: 2736 RVA: 0x0003B49C File Offset: 0x0003969C
	public new string displayName(TIFactionState faction)
	{
		if (this.objectiveType != ObjectiveType.General)
		{
			return Loc.T(new StringBuilder("TIObjectiveTemplate.displayName.").Append(base.dataName).Append(".").Append(faction.templateName)
				.ToString());
		}
		return Loc.T(new StringBuilder("TIObjectiveTemplate.displayName.").Append(base.dataName).ToString());
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x0003B508 File Offset: 0x00039708
	public string description(TIFactionState faction)
	{
		if (this.objectiveType != ObjectiveType.General)
		{
			return TIObjectiveTemplate.ParseObjectiveTags(faction, Loc.T(new StringBuilder("TIObjectiveTemplate.description.").Append(base.dataName).Append(".").Append(faction.templateName)
				.ToString()));
		}
		return Loc.T(new StringBuilder("TIObjectiveTemplate.description.").Append(base.dataName).ToString());
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x0003B578 File Offset: 0x00039778
	public string solution(TIFactionState faction)
	{
		if (this.objectiveType != ObjectiveType.General)
		{
			return TIUtilities.GreenLine(TIObjectiveTemplate.ParseObjectiveTags(faction, Loc.T(new StringBuilder("TIObjectiveTemplate.solution.").Append(base.dataName).Append(".").Append(faction.templateName)
				.ToString())));
		}
		return TIUtilities.GreenLine(Loc.T(new StringBuilder("TIObjectiveTemplate.solution.").Append(base.dataName).ToString()));
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x0003B5F4 File Offset: 0x000397F4
	public string solutionUnresolved(TIFactionState faction)
	{
		if (this.objectiveType != ObjectiveType.General)
		{
			return TIUtilities.YellowLine(TIObjectiveTemplate.ParseObjectiveTags(faction, Loc.T(new StringBuilder("TIObjectiveTemplate.solution.").Append(base.dataName).Append(".").Append(faction.templateName)
				.ToString())));
		}
		return TIUtilities.YellowLine(Loc.T(new StringBuilder("TIObjectiveTemplate.solution.").Append(base.dataName).ToString()));
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x0003B66E File Offset: 0x0003986E
	public string resolution(TIFactionState faction)
	{
		return TIObjectiveTemplate.ParseObjectiveTags(faction, Loc.T(new StringBuilder("TIObjectiveTemplate.resolution.").Append(base.dataName).Append(".").Append(faction.templateName)
			.ToString()));
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0003B6AA File Offset: 0x000398AA
	public bool grantsResources
	{
		get
		{
			return this.resourcesGranted.Any<ResourceValue>((ResourceValue x) => x.resource != FactionResource.None && x.value > 0f);
		}
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x0003B6D8 File Offset: 0x000398D8
	public string fullDescription(TIFactionState faction, bool unresolvedSolution = false)
	{
		StringBuilder stringBuilder = new StringBuilder(this.description(faction)).AppendLine().AppendLine().Append(unresolvedSolution ? this.solutionUnresolved(faction) : this.solution(faction));
		if (this.targetTechTemplate != null || this.targetProjectTemplate != null || this.targetHabModuleTemplate != null)
		{
			stringBuilder.AppendLine().AppendLine().AppendLine(this.NeededTechsAndProjects(faction))
				.AppendLine();
		}
		if (this.objectiveType == ObjectiveType.Victory)
		{
			TIVictoryTemplate victoryTemplate = faction.victoryTemplate;
			List<TIVictoryTemplate.VictoryCondition> list = victoryTemplate.victoryConditions.Where<TIVictoryTemplate.VictoryCondition>((TIVictoryTemplate.VictoryCondition x) => x.conditionType > TIVictoryTemplate.VictoryConditionType.none).ToList<TIVictoryTemplate.VictoryCondition>();
			if (list.Any<TIVictoryTemplate.VictoryCondition>())
			{
				stringBuilder.AppendLine().AppendLine();
				stringBuilder.AppendLine(Loc.T((list.Count == 1) ? "UI.Objectives.VictoryConditions1" : "UI.Objectives.VictoryConditionsMult")).AppendLine().AppendLine();
				foreach (TIVictoryTemplate.VictoryCondition victoryCondition in list)
				{
					List<TISpaceAssetState> list2;
					stringBuilder.AppendLine(victoryTemplate.SingleVictoryConditionDescriptionWithScore(faction, victoryCondition, out list2));
				}
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x0003B820 File Offset: 0x00039A20
	public string fullParentMilestoneDescription(TIFactionState faction)
	{
		StringBuilder stringBuilder = new StringBuilder(this.description(faction));
		int num = 1;
		foreach (TIObjectiveTemplate tiobjectiveTemplate in this.GetChildMilestones(faction, this))
		{
			stringBuilder.AppendLine().AppendLine().Append(num)
				.Append(") ");
			if (faction.milestones.Contains(faction.GetMileStoneFromObjective(tiobjectiveTemplate)))
			{
				stringBuilder.Append(tiobjectiveTemplate.solution(faction));
			}
			else
			{
				stringBuilder.Append(tiobjectiveTemplate.solutionUnresolved(faction));
			}
			num++;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x0003B8D8 File Offset: 0x00039AD8
	public string milestoneDescription(TIFactionState faction)
	{
		if (this.objectiveType != ObjectiveType.General)
		{
			return TIObjectiveTemplate.ParseObjectiveTags(faction, Loc.T(new StringBuilder("TIObjectiveTemplate.solution.").Append(base.dataName).Append(".").Append(faction.templateName)
				.ToString()));
		}
		return Loc.T(new StringBuilder("TIObjectiveTemplate.solution.").Append(base.dataName).ToString());
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x0003B948 File Offset: 0x00039B48
	public string VictorySummary(TIFactionState faction)
	{
		TIVictoryTemplate victoryTemplate = faction.victoryTemplate;
		List<TIVictoryTemplate.VictoryCondition> list = victoryTemplate.victoryConditions.Where<TIVictoryTemplate.VictoryCondition>((TIVictoryTemplate.VictoryCondition x) => x.conditionType > TIVictoryTemplate.VictoryConditionType.none).ToList<TIVictoryTemplate.VictoryCondition>();
		if (list.Any<TIVictoryTemplate.VictoryCondition>())
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T((list.Count == 1) ? "UI.Objectives.VictoryConditions1" : "UI.Objectives.VictoryConditionsMult")).AppendLine().AppendLine();
			foreach (TIVictoryTemplate.VictoryCondition victoryCondition in list)
			{
				List<TISpaceAssetState> list2;
				stringBuilder.AppendLine(victoryTemplate.SingleVictoryConditionDescriptionWithScore(faction, victoryCondition, out list2));
			}
			return stringBuilder.ToString();
		}
		return Loc.T("TIVictoryCondition.None");
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x0003BA1C File Offset: 0x00039C1C
	public static string ParseObjectiveTags(TIFactionState faction, string inputString)
	{
		StringBuilder stringBuilder = new StringBuilder(inputString);
		stringBuilder.Replace("{factionName}", faction.displayName).Replace("{factionNameCapitalized}", faction.displayNameCapitalized).Replace("{leaderAddress}", faction.leaderAddress)
			.Replace("{winnerOrg}", faction.winningOrgTemplate.displayName)
			.Replace("{winnerOrgMission}", faction.winningOrgTemplate.missionsGranted[0].displayName);
		return stringBuilder.ToString();
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x0003BA9C File Offset: 0x00039C9C
	public string NeededTechsAndProjects(TIFactionState faction)
	{
		StringBuilder stringBuilder = new StringBuilder();
		TIGenericTechTemplate tigenericTechTemplate = this.targetProjectTemplate;
		if (tigenericTechTemplate == null)
		{
			tigenericTechTemplate = this.targetTechTemplate;
		}
		if (tigenericTechTemplate == null && this.targetHabModuleTemplate != null)
		{
			tigenericTechTemplate = this.targetHabModuleTemplate.RequiredProject;
		}
		if (tigenericTechTemplate != null)
		{
			int num = 0;
			foreach (TIGenericTechTemplate tigenericTechTemplate2 in tigenericTechTemplate.TechPrereqs)
			{
				if (num == 0)
				{
					stringBuilder.AppendLine(Loc.T("UI.Objectives.TechProjectPrereqs"));
					if (this.targetHabModuleTemplate != null)
					{
						if (faction.completedProjects.Contains(this.targetHabModuleTemplate.RequiredProject))
						{
							stringBuilder.AppendLine(TIUtilities.GreenLine(this.targetHabModuleTemplate.RequiredProject.displayName));
						}
						else
						{
							stringBuilder.AppendLine(TIUtilities.RedLine(this.targetHabModuleTemplate.RequiredProject.displayName));
						}
					}
				}
				if ((tigenericTechTemplate2.isGlobalTech() && TIGlobalResearchState.FinishedTechs().Contains(tigenericTechTemplate2.ref_tech)) || (tigenericTechTemplate2.isProject() && faction.completedProjects.Contains(tigenericTechTemplate2.ref_project)))
				{
					stringBuilder.Append(TIUtilities.GreenLine(tigenericTechTemplate2.displayName));
				}
				else
				{
					stringBuilder.Append(TIUtilities.RedLine(tigenericTechTemplate2.displayName));
				}
				if (num == 0 && tigenericTechTemplate.AltTechPrereq0 != null)
				{
					if ((tigenericTechTemplate.AltTechPrereq0.isGlobalTech() && TIGlobalResearchState.FinishedTechs().Contains(tigenericTechTemplate.AltTechPrereq0.ref_tech)) || (tigenericTechTemplate.AltTechPrereq0.isProject() && faction.completedProjects.Contains(tigenericTechTemplate.AltTechPrereq0.ref_project)))
					{
						stringBuilder.AppendLine(Loc.T("UI.Objectives.TechProjectPrereq_or", new object[] { TIUtilities.GreenLine(tigenericTechTemplate.AltTechPrereq0.displayName) }));
					}
					else
					{
						stringBuilder.AppendLine(Loc.T("UI.Objectives.TechProjectPrereq_or", new object[] { TIUtilities.RedLine(tigenericTechTemplate.AltTechPrereq0.displayName) }));
					}
				}
				else
				{
					stringBuilder.AppendLine();
				}
				num++;
			}
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x06000ABC RID: 2748 RVA: 0x0003BCCC File Offset: 0x00039ECC
	public List<TIFactionState> factions
	{
		get
		{
			if (this._factions == null)
			{
				this._factions = new List<TIFactionState>();
				foreach (string text in this.factionDataNames)
				{
					if (!string.IsNullOrEmpty(text))
					{
						TIFactionState tifactionState = GameStateManager.FindByTemplate<TIFactionState>(text, false);
						this._factions.Add(tifactionState);
					}
				}
			}
			return this._factions;
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06000ABD RID: 2749 RVA: 0x0003BD50 File Offset: 0x00039F50
	public List<TIObjectiveTemplate> unlockingObjectives
	{
		get
		{
			List<TIObjectiveTemplate> list = new List<TIObjectiveTemplate>();
			foreach (string text in this.unlockingObjectiveNames)
			{
				if (!string.IsNullOrEmpty(text))
				{
					TIObjectiveTemplate tiobjectiveTemplate = TemplateManager.Find<TIObjectiveTemplate>(text, false);
					if (tiobjectiveTemplate == null)
					{
						Log.Error(base.dataName + " has bad unlocking objective template: " + text, Array.Empty<object>());
					}
					list.Add(tiobjectiveTemplate);
				}
			}
			return list;
		}
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06000ABE RID: 2750 RVA: 0x0003BDD8 File Offset: 0x00039FD8
	public TIProjectTemplate targetProjectTemplate
	{
		get
		{
			return TemplateManager.Find<TIProjectTemplate>(this.targetProjectTemplateName, false);
		}
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06000ABF RID: 2751 RVA: 0x0003BDE6 File Offset: 0x00039FE6
	public TITechTemplate targetTechTemplate
	{
		get
		{
			return TemplateManager.Find<TITechTemplate>(this.targetTechTemplateName, false);
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0003BDF4 File Offset: 0x00039FF4
	public TIMissionTemplate targetMissionTemplate
	{
		get
		{
			return TemplateManager.Find<TIMissionTemplate>(this.targetMissionTemplateName, false);
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0003BE02 File Offset: 0x0003A002
	public TIHabModuleTemplate targetHabModuleTemplate
	{
		get
		{
			return TemplateManager.Find<TIHabModuleTemplate>(this.targetHabModuleName, false);
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x0003BE10 File Offset: 0x0003A010
	public TIGameState targetHabLocationState
	{
		get
		{
			return GameStateManager.FindByTemplate<TIGameState>(this.targetHabLocation, true);
		}
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x0003BE1E File Offset: 0x0003A01E
	public ObjectiveStatus GetObjectiveStatus(TIFactionState faction)
	{
		return faction.GetObjectiveStatus(this);
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x0003BE27 File Offset: 0x0003A027
	public bool IsObjectiveComplete(TIFactionState faction)
	{
		return faction.IsObjectiveComplete(this);
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x0003BE30 File Offset: 0x0003A030
	public bool passedUnlockingObjectives(TIFactionState faction)
	{
		if (this.unlockingObjectivesConjunction == Conjunction.And)
		{
			foreach (TIObjectiveTemplate tiobjectiveTemplate in this.unlockingObjectives)
			{
				if (faction.GetObjectiveStatus(tiobjectiveTemplate) != ObjectiveStatus.Completed)
				{
					return false;
				}
			}
			return true;
		}
		if (this.unlockingObjectivesConjunction == Conjunction.Or)
		{
			foreach (TIObjectiveTemplate tiobjectiveTemplate2 in this.unlockingObjectives)
			{
				if (faction.GetObjectiveStatus(tiobjectiveTemplate2) == ObjectiveStatus.Completed)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x0003BEEC File Offset: 0x0003A0EC
	public bool ValidObjectiveTarget(TIGameState candidate, TIFactionState faction)
	{
		switch (this.targetMissionTarget)
		{
		case ObjectiveMissionTargetType.UFOCrashdown:
			return candidate.isRegionUFOCrashdown;
		case ObjectiveMissionTargetType.Abductions:
			return candidate.isRegionAlienActivity && candidate.ref_regionAlienActivity.MissionDetectedByFaction(faction, TIFactionState.abductionsMission.dataName);
		case ObjectiveMissionTargetType.Xenoforming:
			return candidate.isRegionXenoformingState && candidate.ref_xenoforming.xenoformingLevel > 0f;
		case ObjectiveMissionTargetType.EnthrallMission:
			return candidate.isRegionAlienActivity && (candidate.ref_regionAlienActivity.MissionDetectedByFaction(faction, TIFactionState.enthrallElitesMission.dataName) || candidate.ref_regionAlienActivity.MissionDetectedByFaction(faction, TIFactionState.enthrallOrgMission.dataName) || candidate.ref_regionAlienActivity.MissionDetectedByFaction(faction, TIFactionState.enthrallNonAlignedElitesMission.dataName) || candidate.ref_regionAlienActivity.MissionDetectedByFaction(faction, TIFactionState.enthrallPublicMission.dataName));
		case ObjectiveMissionTargetType.AlienTech:
			return (candidate.isRegionAlienFacility && candidate.ref_alienFacility.built) || candidate.isRegionLandedUFO;
		case ObjectiveMissionTargetType.LandedUFO:
			return candidate.isRegionLandedUFO;
		case ObjectiveMissionTargetType.HumanCouncilor:
			return candidate.isCouncilorState && candidate.ref_councilor.isHuman;
		case ObjectiveMissionTargetType.HumanExtremistCouncilor:
			return candidate.isCouncilorState && candidate.ref_councilor.isHuman && candidate.ref_councilor.faction.extremist;
		case ObjectiveMissionTargetType.HumanAntiAlienCouncilor:
			return candidate.isCouncilorState && candidate.ref_councilor.isHuman && candidate.ref_councilor.faction.antiAlien;
		case ObjectiveMissionTargetType.HumanProAlienCouncilor:
			return candidate.isCouncilorState && candidate.ref_councilor.isHuman && candidate.ref_councilor.faction.proAlien;
		case ObjectiveMissionTargetType.HumanAppeaserCouncilor:
			return candidate.isCouncilorState && candidate.ref_councilor.isHuman && candidate.ref_councilor.faction.isAlienAppeaser;
		case ObjectiveMissionTargetType.HumanProxyCouncilor:
			return candidate.isCouncilorState && candidate.ref_councilor.isHuman && candidate.ref_councilor.faction.IsAlienProxy;
		case ObjectiveMissionTargetType.HydraCouncilor:
			return candidate.isCouncilorState && candidate.ref_councilor.isAlien;
		case ObjectiveMissionTargetType.AlienHQ:
			return candidate.isHabModuleState && candidate.ref_hab == GameStateManager.AlienFaction().primaryHab;
		case ObjectiveMissionTargetType.NewYorkRegion:
			return candidate.isRegionState && candidate.ref_region.mapRegionTemplateName == "map_NewYork";
		case ObjectiveMissionTargetType.EscapeLaunchSite:
			return candidate.isHabModuleState && candidate.ref_hab.ActiveSpecialAbilities(faction).Contains(HabModuleSpecialRule.InterstellarLaunchModule);
		case ObjectiveMissionTargetType.AppeaseSentinel:
			return candidate.isHabModuleState && candidate.ref_hab.ActiveSpecialAbilities(faction).Contains(HabModuleSpecialRule.SentinelModule);
		default:
			switch (this.targetMilestone)
			{
			case CampaignMilestone.AccessHydraCorpus:
			case CampaignMilestone.AccessLiveHydra:
				return candidate.isCouncilorState && candidate.ref_councilor.isAlien;
			case CampaignMilestone.AccessAlienTech:
				return candidate.isRegionLandedUFO || candidate.isRegionAlienFacility || (candidate.isHabState && candidate.ref_faction.IsAlienFaction);
			case CampaignMilestone.AccessAlienShip:
				return candidate.isRegionLandedUFO || (candidate.isSpaceShipState && candidate.ref_ship.faction.IsAlienFaction);
			}
			Log.Error(string.Concat(new string[]
			{
				faction.displayName,
				" ",
				base.dataName,
				" ",
				this.targetMissionTarget.ToString(),
				" missing"
			}), Array.Empty<object>());
			return false;
		}
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x0003C274 File Offset: 0x0003A474
	public List<TIGameState> ValidObjectiveTargets(List<TIGameState> candidateList, TIFactionState faction)
	{
		return candidateList.Where<TIGameState>((TIGameState x) => this.ValidObjectiveTarget(x, faction)).ToList<TIGameState>();
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0003C2AC File Offset: 0x0003A4AC
	public static bool IsTutorialMilestone(CampaignMilestone milestone)
	{
		return milestone >= CampaignMilestone.TutorialSelectCouncilor && milestone < CampaignMilestone.UITutorial_END;
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0003C2BD File Offset: 0x0003A4BD
	public static bool MilestoneRequiresDeadHydraAccess(CampaignMilestone milestone)
	{
		return milestone == CampaignMilestone.AccessGriffinCorpus || milestone == CampaignMilestone.AccessLiveGriffin || milestone == CampaignMilestone.AccessSalamanderCorpus || milestone == CampaignMilestone.AccessLiveSalamander || milestone == CampaignMilestone.AccessWarDogCorpus;
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x0003C2D7 File Offset: 0x0003A4D7
	public static bool MilestoneRequiresLiveAlienAccess(CampaignMilestone milestone)
	{
		return milestone == CampaignMilestone.AccessLiveHydra || milestone == CampaignMilestone.AccessLiveSalamander || milestone == CampaignMilestone.AccessLiveGriffin;
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x0003C2E8 File Offset: 0x0003A4E8
	public static bool SuppressMilestoneReporting(CampaignMilestone milestone)
	{
		return TIObjectiveTemplate.IsTutorialMilestone(milestone) || milestone == CampaignMilestone.AlienDiplomacy || milestone == CampaignMilestone.DetectXenoforming || milestone == CampaignMilestone.AlienArmyDestroyed || milestone == CampaignMilestone.TargetedByTerrorMission || milestone == CampaignMilestone.AccessAlienLanguage;
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x0003C30C File Offset: 0x0003A50C
	public static bool HasChildMilestone(TIFactionState faction, TIObjectiveTemplate objective)
	{
		foreach (TIObjectiveTemplate tiobjectiveTemplate in faction.GetObjectives())
		{
			if (tiobjectiveTemplate.targetMilestone == objective.targetMilestone && tiobjectiveTemplate.isChildObjective)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x0003C378 File Offset: 0x0003A578
	public List<TIObjectiveTemplate> GetChildMilestones(TIFactionState faction, TIObjectiveTemplate objective)
	{
		List<TIObjectiveTemplate> list = new List<TIObjectiveTemplate>();
		foreach (TIObjectiveTemplate tiobjectiveTemplate in faction.GetObjectives())
		{
			if (tiobjectiveTemplate.targetMilestone == objective.targetMilestone)
			{
				list.Add(tiobjectiveTemplate);
			}
		}
		return list;
	}

	// Token: 0x04000D7A RID: 3450
	public ObjectiveType objectiveType;

	// Token: 0x04000D7B RID: 3451
	public List<string> factionDataNames;

	// Token: 0x04000D7C RID: 3452
	public bool starter;

	// Token: 0x04000D7D RID: 3453
	public Conjunction unlockingObjectivesConjunction;

	// Token: 0x04000D7E RID: 3454
	public List<string> unlockingObjectiveNames;

	// Token: 0x04000D7F RID: 3455
	public string targetMissionTemplateName;

	// Token: 0x04000D80 RID: 3456
	public ObjectiveMissionTargetType targetMissionTarget;

	// Token: 0x04000D81 RID: 3457
	public string targetProjectTemplateName;

	// Token: 0x04000D82 RID: 3458
	public string targetTechTemplateName;

	// Token: 0x04000D83 RID: 3459
	public CampaignMilestone targetMilestone;

	// Token: 0x04000D84 RID: 3460
	public string targetHabModuleName;

	// Token: 0x04000D85 RID: 3461
	public string targetHabLocation;

	// Token: 0x04000D86 RID: 3462
	public int targetCount = 1;

	// Token: 0x04000D87 RID: 3463
	public ResourceValue[] resourcesGranted;

	// Token: 0x04000D88 RID: 3464
	public int AIValuesIndex;

	// Token: 0x04000D89 RID: 3465
	public bool setsWinConditionForFaction;

	// Token: 0x04000D8A RID: 3466
	public string assignedIllustrationResource;

	// Token: 0x04000D8B RID: 3467
	public string completedIllustrationResource;

	// Token: 0x04000D8C RID: 3468
	public string completedVoicePathAppease;

	// Token: 0x04000D8D RID: 3469
	public string completedVoicePathCooperate;

	// Token: 0x04000D8E RID: 3470
	public string completedVoicePathDestroy;

	// Token: 0x04000D8F RID: 3471
	public string completedVoicePathEscape;

	// Token: 0x04000D90 RID: 3472
	public string completedVoicePathExploit;

	// Token: 0x04000D91 RID: 3473
	public string completedVoicePathResist;

	// Token: 0x04000D92 RID: 3474
	public string completedVoicePathSubmit;

	// Token: 0x04000D93 RID: 3475
	public string completedVoicePathAlien;

	// Token: 0x04000D94 RID: 3476
	public string completedVoicePathMod1;

	// Token: 0x04000D95 RID: 3477
	public string completedVoicePathMod2;

	// Token: 0x04000D96 RID: 3478
	public string completedVoicePathMod3;

	// Token: 0x04000D97 RID: 3479
	public string completedVoicePathMod4;

	// Token: 0x04000D98 RID: 3480
	public string completedVoicePathMod5;

	// Token: 0x04000D99 RID: 3481
	public string completedVoicePathMod6;

	// Token: 0x04000D9A RID: 3482
	public string completedVoicePathMod7;

	// Token: 0x04000D9B RID: 3483
	public string completedVoicePathMod8;

	// Token: 0x04000D9C RID: 3484
	public bool isChildObjective;

	// Token: 0x04000D9D RID: 3485
	private List<TIFactionState> _factions;
}
