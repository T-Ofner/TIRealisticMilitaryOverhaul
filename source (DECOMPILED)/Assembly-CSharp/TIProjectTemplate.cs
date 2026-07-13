using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200034F RID: 847
public class TIProjectTemplate : TIGenericTechTemplate
{
	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x00048C90 File Offset: 0x00046E90
	public TechCategory TechCategory
	{
		get
		{
			return this.techCategory;
		}
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x00048C98 File Offset: 0x00046E98
	public override bool isGlobalTech()
	{
		return false;
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x00048C9B File Offset: 0x00046E9B
	public override bool isProject()
	{
		return true;
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00048C9E File Offset: 0x00046E9E
	public override TIProjectTemplate ref_project
	{
		get
		{
			return this;
		}
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x00048CA4 File Offset: 0x00046EA4
	public bool SomeoneHasDoneIt()
	{
		return GameStateManager.AllHumanFactions().Any<TIFactionState>((TIFactionState x) => x.completedProjects.Contains(this)) || base.dataName == TemplateManager.global.alienMasterProject || base.dataName == TemplateManager.global.alienAdvancedMasterProject;
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00048CF7 File Offset: 0x00046EF7
	public override float GetResearchCost(TIFactionState faction)
	{
		return (this.repeatable ? (this.researchCost * (float)(1 + faction.completedProjects.Count<TIProjectTemplate>((TIProjectTemplate x) => x == this))) : this.researchCost) / TIGlobalValuesState.GetResearchSpeedModifier();
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x00048D30 File Offset: 0x00046F30
	public override string summary
	{
		get
		{
			string text = Loc.T(new StringBuilder(base.GetType().Name).Append(".summary.").Append(base.dataName).ToString());
			if (text != null)
			{
				if (!(text == "<habmodule>"))
				{
					if (!(text == "<shipmodule>"))
					{
						return text;
					}
					List<TIShipPartTemplate> shipPartUnlocks = this.ShipPartUnlocks;
					if (shipPartUnlocks.Count > 0)
					{
						return shipPartUnlocks[0].description;
					}
				}
				else
				{
					List<TIHabModuleTemplate> list = this.HabModuleUnlocks();
					if (list.Count == 1)
					{
						return list[0].description;
					}
				}
				return text;
			}
			return text;
		}
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x00048DCC File Offset: 0x00046FCC
	public string AllUnlocksDetails(bool includeHeader, bool truncateDescriptions = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<TIHabModuleTemplate> list = this.HabModuleUnlocks();
		List<TIShipPartTemplate> shipPartUnlocks = this.ShipPartUnlocks;
		if (list.Count > 0 || shipPartUnlocks.Count > 0)
		{
			if (includeHeader)
			{
				stringBuilder.AppendLine(TIUtilities.GreenLine(Loc.T("UI.Science.UnlockDetails")));
			}
			foreach (TIHabModuleTemplate tihabModuleTemplate in list)
			{
				stringBuilder.AppendLine(tihabModuleTemplate.displayName);
				stringBuilder.AppendLine(Loc.T("UI.Habs.CostFromSpace", new object[] { tihabModuleTemplate.BuildMaterials(0f, GameStateManager.Luna(), GameStateManager.Luna(), GameControl.control.activePlayer, 1f).ToResourcesCost(1f).GetString("Relevant", false, true, false, 2, false, false, null, false, FactionResource.None) }));
				stringBuilder.AppendLine(tihabModuleTemplate.benefitsAndCostsDescription(GameControl.control.activePlayer, null, false));
				stringBuilder.AppendLine(tihabModuleTemplate.extendedDescription);
				stringBuilder.AppendLine();
			}
			int num = 1;
			foreach (TIShipPartTemplate tishipPartTemplate in shipPartUnlocks)
			{
				if ((!truncateDescriptions || !tishipPartTemplate.isDrive || tishipPartTemplate.ref_drive.thrusters <= 1) && (!tishipPartTemplate.isWeapon || !tishipPartTemplate.ref_weapon.fighterOnlyWeapon || TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSTOSquadron)))
				{
					stringBuilder.AppendLine(tishipPartTemplate.displayName);
					if (truncateDescriptions && tishipPartTemplate.isWeapon && num > 1)
					{
						stringBuilder.AppendLine(tishipPartTemplate.ref_weapon.GetTruncatedDescriptionData(null, null, true, ShipModuleSlotType.None));
					}
					else
					{
						stringBuilder.AppendLine(tishipPartTemplate.GetFullDescription(null, null, true, ShipModuleSlotType.None, false));
						if (tishipPartTemplate.isWeapon || tishipPartTemplate is TIShipHullTemplate || tishipPartTemplate.isUtilityModule)
						{
							stringBuilder.AppendLine();
						}
					}
					if (tishipPartTemplate.exoFighterPart && TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSTOSquadron))
					{
						stringBuilder.AppendLine(Loc.T("UI.Science.UnlockFighterParts"));
					}
					num++;
				}
			}
		}
		return stringBuilder.ToString().Trim();
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x0004901C File Offset: 0x0004721C
	protected override string filteredDescription(TechBenefitsContext context)
	{
		if (!(this.description == "<skip/>") && !(this.description == base.descriptionPath) && context != TechBenefitsContext.Prospective)
		{
			return this.description;
		}
		return string.Empty;
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x00049052 File Offset: 0x00047252
	public override string GetCompletedIllustrationPath()
	{
		if (!string.IsNullOrEmpty(this.completedIllustrationPath))
		{
			return this.completedIllustrationPath;
		}
		return TemplateManager.global.illus_projectCompletePath[this.techCategory];
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00049080 File Offset: 0x00047280
	public List<TIBilateralTemplate> associatedBilaterals
	{
		get
		{
			if (this._associatedBilatals == null)
			{
				this._associatedBilatals = new List<TIBilateralTemplate>();
				foreach (TIBilateralTemplate tibilateralTemplate in TemplateManager.IterateByClass<TIBilateralTemplate>(true))
				{
					if (tibilateralTemplate.projectUnlockName == base.dataName && tibilateralTemplate.BilateralIsInScenario())
					{
						this._associatedBilatals.Add(tibilateralTemplate);
					}
				}
			}
			return this._associatedBilatals;
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00049108 File Offset: 0x00047308
	public List<TIBilateralTemplate> associatedClaims
	{
		get
		{
			if (this._associatedClaims == null)
			{
				this._associatedClaims = this.associatedBilaterals.Where<TIBilateralTemplate>((TIBilateralTemplate x) => x.relationType == BilateralRelationType.Claim).ToList<TIBilateralTemplate>();
			}
			return this._associatedClaims;
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06000ECD RID: 3789 RVA: 0x00049158 File Offset: 0x00047358
	public TIOrgTemplate OrgGranted
	{
		get
		{
			if (!string.IsNullOrEmpty(this.orgGranted))
			{
				TIOrgTemplate tiorgTemplate = TemplateManager.Find<TIOrgTemplate>(this.orgGranted, false);
				if (tiorgTemplate != null)
				{
					return tiorgTemplate;
				}
				Log.Error("Bad org template name " + this.orgGranted + " in " + base.dataName, Array.Empty<object>());
			}
			return null;
		}
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x000491AC File Offset: 0x000473AC
	public TIObjectiveTemplate FulfillsObjective(TIFactionState faction, bool ignoreLocked)
	{
		foreach (TIObjectiveTemplate tiobjectiveTemplate in TemplateManager.IterateByClass<TIObjectiveTemplate>(true))
		{
			if (tiobjectiveTemplate.factionDataNames.Contains(faction.templateName) && (ignoreLocked || faction.GetObjectiveStatus(tiobjectiveTemplate) != ObjectiveStatus.Locked))
			{
				if (tiobjectiveTemplate.targetProjectTemplate == this && (tiobjectiveTemplate.objectiveType != ObjectiveType.Tutorial || TIGlobalValuesState.isTutorialActive))
				{
					return tiobjectiveTemplate;
				}
				if (tiobjectiveTemplate.targetProjectTemplate != null)
				{
					foreach (TIGenericTechTemplate tigenericTechTemplate in tiobjectiveTemplate.targetProjectTemplate.TechPrereqs)
					{
						if (tigenericTechTemplate.isProject() && tigenericTechTemplate == this && !faction.completedProjects.Contains(tigenericTechTemplate.ref_project))
						{
							return tiobjectiveTemplate;
						}
					}
				}
				TIHabModuleTemplate targetHabModuleTemplate = tiobjectiveTemplate.targetHabModuleTemplate;
				if (targetHabModuleTemplate != null && targetHabModuleTemplate.objectiveModule && targetHabModuleTemplate.requiredProjectName == base.dataName)
				{
					return tiobjectiveTemplate;
				}
			}
		}
		return null;
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x000492D8 File Offset: 0x000474D8
	public bool IsVictoryRelated(TIFactionState faction)
	{
		TIObjectiveTemplate objective = this.FulfillsObjective(faction, false);
		return objective != null && (objective.objectiveType == ObjectiveType.Victory || faction.GetObjectivesByType(ObjectiveType.Victory).Any<TIObjectiveTemplate>((TIObjectiveTemplate x) => x.unlockingObjectiveNames.Contains(objective.dataName)));
	}

	// Token: 0x06000ED0 RID: 3792 RVA: 0x00049330 File Offset: 0x00047530
	public override string WarningsDescription(TIFactionState faction, TechBenefitsContext context)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.oneTimeGlobally && context != TechBenefitsContext.JustCompleted)
		{
			stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.Science.UniqueProject")));
		}
		else if (this.repeatable)
		{
			float num = this.researchCost * (float)(1 + faction.completedProjects.Count<TIProjectTemplate>((TIProjectTemplate x) => x == this));
			stringBuilder.AppendLine(TIUtilities.GreenLine(Loc.T("UI.Science.Repeating", new object[]
			{
				(this.researchCost / TIGlobalValuesState.GetResearchSpeedModifier()).ToString("N0"),
				(num / TIGlobalValuesState.GetResearchSpeedModifier()).ToString("N0"),
				TemplateManager.global.researchInlineSpritePath
			})));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000ED1 RID: 3793 RVA: 0x000493F8 File Offset: 0x000475F8
	public override bool ShouldHide(TIFactionState faction)
	{
		return !faction.completedProjects.Contains(this) && (!this.FactionPrereqsSatisfied(faction) || ((this.techCategory == TechCategory.Xenology || this.HasUncompletedXenologyInChain(faction)) && !faction.availableProjects.Contains(this) && !faction.completedProjects.Contains(this)) || !this.ObjectivePrereqsSatisfied(faction) || !this.MilestoneReqsSatisfied(faction) || (TIGlobalResearchState.UseHarshTechTree && !this.TechPrereqsSatisfied(TIGlobalResearchState.FinishedTechs(), faction.completedProjects)));
	}

	// Token: 0x06000ED2 RID: 3794 RVA: 0x00049484 File Offset: 0x00047684
	public bool HasUncompletedXenologyInChain(TIFactionState faction)
	{
		if (base.TechPrereqs.Count > 0)
		{
			foreach (TIGenericTechTemplate tigenericTechTemplate in base.TechPrereqs)
			{
				if (tigenericTechTemplate.techCategory == TechCategory.Xenology && !faction.completedProjects.Contains(tigenericTechTemplate) && !faction.availableProjects.Contains(tigenericTechTemplate))
				{
					if (base.AltTechPrereq0 == null)
					{
						return true;
					}
					if (!faction.completedProjects.Contains(base.AltTechPrereq0) && !faction.availableProjects.Contains(base.AltTechPrereq0))
					{
						return true;
					}
				}
				if (tigenericTechTemplate.TechPrereqs.Count > 0)
				{
					foreach (TIGenericTechTemplate tigenericTechTemplate2 in tigenericTechTemplate.TechPrereqs)
					{
						if (tigenericTechTemplate2.ref_project != null && tigenericTechTemplate2.ref_project.HasUncompletedXenologyInChain(faction))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000ED3 RID: 3795 RVA: 0x000495B0 File Offset: 0x000477B0
	public override string BenefitsDescription(TIFactionState faction, TechBenefitsContext benefitsContext, TIOrgState newOrg = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		TIObjectiveTemplate tiobjectiveTemplate = this.FulfillsObjective(faction, false);
		if (tiobjectiveTemplate != null)
		{
			stringBuilder.AppendLine(TIUtilities.HighlightLine(Loc.T("UI.Science.FulfillsObjective", new object[] { tiobjectiveTemplate.displayName(faction) })));
		}
		foreach (TIEffectTemplate tieffectTemplate in base.Effects)
		{
			stringBuilder.AppendLine(tieffectTemplate.description(faction, null)).AppendLine();
		}
		if (newOrg != null && benefitsContext == TechBenefitsContext.JustCompleted)
		{
			stringBuilder.AppendLine(Loc.T("UI.Notifications.ProjectComplete.OrgGained", new object[] { newOrg.displayNameWithArticle })).AppendLine();
		}
		else if (this.OrgGranted != null)
		{
			stringBuilder.AppendLine(Loc.T("UI.Science.Spinoff")).AppendLine();
		}
		if (this.resourcesGranted.Any<ResourceValue>((ResourceValue x) => x.resource != FactionResource.None && x.value > 0f))
		{
			stringBuilder.AppendLine(Loc.T("UI.Science.GrantsResources", new object[] { TIUtilities.BuildResourceValueString(this.resourcesGranted.ToArray()) })).AppendLine();
		}
		List<TIHabModuleTemplate> list = this.HabModuleUnlocks();
		if (list.Count > 0)
		{
			stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksHabModules"));
			for (int i = 0; i < list.Count; i++)
			{
				stringBuilder.Append(list[i].displayName);
			}
			stringBuilder.AppendLine().AppendLine();
		}
		List<TIShipPartTemplate> shipPartUnlocks = this.ShipPartUnlocks;
		if (shipPartUnlocks.Count > 0)
		{
			stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksShipComponents"));
			foreach (TIShipPartTemplate tishipPartTemplate in shipPartUnlocks)
			{
				stringBuilder.AppendLine(tishipPartTemplate.displayName);
			}
			stringBuilder.AppendLine();
			if (benefitsContext == TechBenefitsContext.JustCompleted)
			{
				List<TIShipWeaponTemplate> list2 = new List<TIShipWeaponTemplate>();
				foreach (TIShipPartTemplate tishipPartTemplate2 in shipPartUnlocks)
				{
					TIShipWeaponTemplate tishipWeaponTemplate = tishipPartTemplate2 as TIShipWeaponTemplate;
					if (tishipWeaponTemplate != null)
					{
						list2.Add(tishipWeaponTemplate);
					}
				}
				foreach (TIShipWeaponTemplate tishipWeaponTemplate2 in list2)
				{
					for (int j = 1; j <= 3; j++)
					{
						if (faction.GetBestHabWeapon(false, j, tishipWeaponTemplate2.weaponClass, null, list2) == tishipWeaponTemplate2.dataName)
						{
							stringBuilder.AppendLine(Loc.T("UI.Science.StationWeapon", new object[]
							{
								tishipWeaponTemplate2.displayName,
								j.ToString()
							}));
						}
					}
				}
			}
			stringBuilder.AppendLine();
		}
		List<TITraitTemplate> list3 = this.CyberneticUnlocks();
		if (list3.Count > 0)
		{
			stringBuilder.AppendLine().AppendLine(Loc.T("UI.Science.UnlocksCouncilorUpgrades"));
			foreach (TITraitTemplate titraitTemplate in list3)
			{
				stringBuilder.AppendLine(titraitTemplate.displayName);
			}
			stringBuilder.AppendLine();
		}
		if (this.oneTimeGlobally)
		{
			bool flag = false;
			Dictionary<TINationState, List<TIGameState>> dictionary = new Dictionary<TINationState, List<TIGameState>>();
			Dictionary<TINationState, List<TIGameState>> dictionary2 = new Dictionary<TINationState, List<TIGameState>>();
			Dictionary<TINationState, TIRegionState> dictionary3 = new Dictionary<TINationState, TIRegionState>();
			foreach (TIBilateralTemplate tibilateralTemplate in this.associatedBilaterals)
			{
				flag = true;
				if (tibilateralTemplate.relationType == BilateralRelationType.Claim)
				{
					if (!dictionary.ContainsKey(tibilateralTemplate.nationState1))
					{
						dictionary.Add(tibilateralTemplate.nationState1, new List<TIGameState>());
					}
					dictionary[tibilateralTemplate.nationState1].Add(tibilateralTemplate.regionState1);
					if (tibilateralTemplate.capitalClaim)
					{
						dictionary3.Add(tibilateralTemplate.nationState1, tibilateralTemplate.regionState1);
					}
					if (tibilateralTemplate.hostileClaim)
					{
						if (!dictionary2.ContainsKey(tibilateralTemplate.nationState1))
						{
							dictionary2.Add(tibilateralTemplate.nationState1, new List<TIGameState>());
						}
						dictionary2[tibilateralTemplate.nationState1].Add(tibilateralTemplate.regionState1);
					}
				}
				else if (tibilateralTemplate.relationType == BilateralRelationType.PhysicalAdjacency)
				{
					if (tibilateralTemplate.friendlyOnly)
					{
						stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksFriendlyAdjacency", new object[]
						{
							tibilateralTemplate.regionState1.displayName,
							tibilateralTemplate.regionState2.displayName
						}));
					}
					else
					{
						stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksAllAdjacency", new object[]
						{
							tibilateralTemplate.regionState1.displayName,
							tibilateralTemplate.regionState2.displayName
						}));
					}
				}
			}
			if (dictionary.Count > 0)
			{
				foreach (TINationState tinationState in dictionary.Keys)
				{
					List<string> list4 = new List<string>();
					foreach (TIGameState tigameState in dictionary[tinationState])
					{
						if (dictionary2.ContainsKey(tinationState) && dictionary2[tinationState].Contains(tigameState))
						{
							list4.Add(new StringBuilder(TemplateManager.global.unrestInlineSpritePath).Append(TIUtilities.RedLine(tigameState.displayName)).ToString());
						}
						else
						{
							list4.Add(tigameState.displayName);
						}
					}
					if (!tinationState.extant && dictionary3.ContainsKey(tinationState))
					{
						stringBuilder.Append(Loc.T("UI.Science.UnlocksClaim", new object[]
						{
							tinationState.displayNameWithArticleCapitalized,
							TIUtilities.ConstructTextList(list4, false, false)
						}));
						stringBuilder.AppendLine(Loc.T("UI.Science.CapitalClaim", new object[]
						{
							tinationState.displayName,
							dictionary3[tinationState].displayName
						}));
					}
					else
					{
						stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksClaim", new object[]
						{
							tinationState.displayNameWithArticleCapitalized,
							TIUtilities.ConstructTextList(list4, false, false)
						}));
					}
				}
			}
			if (flag)
			{
				stringBuilder.AppendLine();
			}
		}
		if (benefitsContext == TechBenefitsContext.JustCompleted || benefitsContext == TechBenefitsContext.Archive)
		{
			List<TIDataTemplate> list5 = base.CodexUnlocks();
			if (list5.Count > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksCodexEntries"));
				foreach (TIDataTemplate tidataTemplate in list5)
				{
					TICodexEntryTemplate ticodexEntryTemplate = tidataTemplate as TICodexEntryTemplate;
					if (ticodexEntryTemplate != null)
					{
						stringBuilder.AppendLine(ticodexEntryTemplate.titleText);
					}
					else
					{
						TIMissionTemplate timissionTemplate = tidataTemplate as TIMissionTemplate;
						if (timissionTemplate != null)
						{
							stringBuilder.AppendLine(Loc.T("UI.Science.UnlocksCodexMission", new object[]
							{
								Loc.T("UI.Codex.codex_missionList_alien.Title"),
								timissionTemplate.displayName
							}));
						}
					}
				}
				stringBuilder.AppendLine();
			}
		}
		switch (benefitsContext)
		{
		case TechBenefitsContext.Prospective:
		{
			string text = base.UnlockableTechString(faction, benefitsContext);
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.AppendLine(text).AppendLine();
			}
			break;
		}
		case TechBenefitsContext.JustCompleted:
		{
			string text2 = base.UnlockableTechString(faction, benefitsContext);
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.AppendLine(text2);
			}
			break;
		}
		case TechBenefitsContext.Archive:
		{
			string text3 = base.PrereqForStr_Archive(faction, false);
			if (!string.IsNullOrEmpty(text3))
			{
				stringBuilder.AppendLine(text3);
			}
			break;
		}
		}
		return stringBuilder.ToString().TrimEnd(Array.Empty<char>());
	}

	// Token: 0x06000ED4 RID: 3796 RVA: 0x00049E18 File Offset: 0x00048018
	public List<TIHabModuleTemplate> HabModuleUnlocks()
	{
		if (this._habModuleUnlocks == null)
		{
			this._habModuleUnlocks = new List<TIHabModuleTemplate>();
			foreach (TIHabModuleTemplate tihabModuleTemplate in TemplateManager.IterateByClass<TIHabModuleTemplate>(true))
			{
				if (tihabModuleTemplate.RequiredProject == this)
				{
					this._habModuleUnlocks.Add(tihabModuleTemplate);
				}
			}
		}
		return this._habModuleUnlocks.ToList<TIHabModuleTemplate>();
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x00049E94 File Offset: 0x00048094
	public List<TIShipPartTemplate> ShipPartUnlocks
	{
		get
		{
			if (this._shipPartUnlocks == null)
			{
				this._shipPartUnlocks = new List<TIShipPartTemplate>();
				foreach (TIShipPartTemplate tishipPartTemplate in TemplateManager.IterateByClass<TIShipPartTemplate>(true))
				{
					if (tishipPartTemplate != null && tishipPartTemplate.requiredProject == this)
					{
						this._shipPartUnlocks.AddUnique(tishipPartTemplate);
					}
				}
			}
			return this._shipPartUnlocks.ToList<TIShipPartTemplate>();
		}
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x00049F14 File Offset: 0x00048114
	public List<TIShipPartTemplate> ChildProjectShipPartUnlocks(TIFactionState faction)
	{
		if (this._childShipPartUnlocks == null)
		{
			this._childShipPartUnlocks = new List<TIShipPartTemplate>();
			TemplateManager.IterateByClass<TIShipPartTemplate>(true);
			foreach (TIProjectTemplate tiprojectTemplate in from x in base.AllPrereqFor(faction, true)
				select x.ref_project)
			{
				this._childShipPartUnlocks.AddRangeUnique<TIShipPartTemplate>(tiprojectTemplate.ShipPartUnlocks);
				this._childShipPartUnlocks.AddRangeUnique<TIShipPartTemplate>(tiprojectTemplate.ChildProjectShipPartUnlocks(faction));
			}
		}
		return this._childShipPartUnlocks.ToList<TIShipPartTemplate>();
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x00049FCC File Offset: 0x000481CC
	public List<TITraitTemplate> CyberneticUnlocks()
	{
		List<TITraitTemplate> list = new List<TITraitTemplate>();
		foreach (TITraitTemplate titraitTemplate in TemplateManager.IterateByClass<TITraitTemplate>(true))
		{
			if (titraitTemplate.requiredProject == this)
			{
				list.Add(titraitTemplate);
			}
		}
		return list;
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0004A02C File Offset: 0x0004822C
	private TIObjectiveTemplate requiredObjective
	{
		get
		{
			if (!string.IsNullOrEmpty(this.requiredObjectiveName))
			{
				TIObjectiveTemplate tiobjectiveTemplate = TemplateManager.Find<TIObjectiveTemplate>(this.requiredObjectiveName, false);
				if (tiobjectiveTemplate == null)
				{
					Log.Error("Bad " + this.requiredObjectiveName + "in Project json", Array.Empty<object>());
				}
				return tiobjectiveTemplate;
			}
			return null;
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x0004A06B File Offset: 0x0004826B
	private TIObjectiveTemplate altRequiredObjective
	{
		get
		{
			if (!string.IsNullOrEmpty(this.altRequiredObjectiveName))
			{
				TIObjectiveTemplate tiobjectiveTemplate = TemplateManager.Find<TIObjectiveTemplate>(this.altRequiredObjectiveName, false);
				if (tiobjectiveTemplate == null)
				{
					Log.Error("Bad " + this.altRequiredObjectiveName + "in Project json", Array.Empty<object>());
				}
				return tiobjectiveTemplate;
			}
			return null;
		}
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x0004A0AC File Offset: 0x000482AC
	public bool ObjectivePrereqsSatisfied(TIFactionState faction)
	{
		if (this.requiredObjective == null)
		{
			return true;
		}
		List<TIObjectiveTemplate> objectives = faction.GetObjectives();
		return (objectives.Contains(this.requiredObjective) && faction.GetObjectiveStatus(this.requiredObjective) == ObjectiveStatus.Completed) || (this.altRequiredObjective != null && objectives.Contains(this.altRequiredObjective) && faction.GetObjectiveStatus(this.altRequiredObjective) == ObjectiveStatus.Completed);
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x0004A114 File Offset: 0x00048314
	public bool FactionPrereqsSatisfied(TIFactionState faction)
	{
		List<string> list = this.factionPrereq.Where<string>((string x) => !string.IsNullOrEmpty(x)).ToList<string>();
		if (list.Count == 0)
		{
			return true;
		}
		using (List<string>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (GameStateManager.FindByTemplate<TIFactionState>(enumerator.Current, false) == faction)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x0004A1AC File Offset: 0x000483AC
	public bool TechPrereqsSatisfied(List<TITechTemplate> finishedTechs, List<TIProjectTemplate> finishedProjects)
	{
		List<TIGenericTechTemplate> techPrereqs = base.TechPrereqs;
		for (int i = 0; i < techPrereqs.Count; i++)
		{
			if (!finishedTechs.Contains(techPrereqs[i].ref_tech) && !finishedProjects.Contains(techPrereqs[i].ref_project) && !TIGlobalResearchState.globalResearch.finishedOneTimeOnlyProjects.Contains(techPrereqs[i].ref_project))
			{
				if (i == 0)
				{
					TIGenericTechTemplate altTechPrereq = base.AltTechPrereq0;
					if (finishedTechs.Contains(altTechPrereq) || finishedProjects.Contains(altTechPrereq) || TIGlobalResearchState.globalResearch.finishedOneTimeOnlyProjects.Contains(techPrereqs[i].ref_project))
					{
						goto IL_008E;
					}
				}
				return false;
			}
			IL_008E:;
		}
		return true;
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x06000EDD RID: 3805 RVA: 0x0004A258 File Offset: 0x00048458
	public TINationState requiredNationState
	{
		get
		{
			TINationState tinationState;
			if (!string.IsNullOrEmpty(this.requiresNation))
			{
				if ((tinationState = GameStateManager.FindByTemplate<TINationState>(this.requiresNation, false)) == null)
				{
					if (GameControl.control.scenarioTemplate.scenarioPrefix == null)
					{
						return null;
					}
					return GameStateManager.FindByTemplate<TINationState>(new StringBuilder(GameControl.control.scenarioTemplate.scenarioPrefix).Append(this.requiresNation).ToString(), false);
				}
			}
			else
			{
				tinationState = null;
			}
			return tinationState;
		}
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x0004A2C1 File Offset: 0x000484C1
	public bool MilestoneReqsSatisfied(TIFactionState faction)
	{
		return this.requiredMilestone == CampaignMilestone.None || faction.MilestoneCompleted(this.requiredMilestone);
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x0004A2D9 File Offset: 0x000484D9
	public bool UniquenessReqsSatisfied()
	{
		return !this.oneTimeGlobally || !this.SomeoneHasDoneIt();
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x0004A2F0 File Offset: 0x000484F0
	public bool PrereqsSatisfied(List<TITechTemplate> finishedTechs, List<TIProjectTemplate> finishedProjects, TIFactionState faction)
	{
		TINationState requiredNationState = this.requiredNationState;
		return (!(requiredNationState != null) || requiredNationState.extant) && this.UniquenessReqsSatisfied() && this.FactionPrereqsSatisfied(faction) && this.ObjectivePrereqsSatisfied(faction) && this.MilestoneReqsSatisfied(faction) && this.TechPrereqsSatisfied(finishedTechs, finishedProjects);
	}

	// Token: 0x04000E7A RID: 3706
	public float factionAvailableChance = 100f;

	// Token: 0x04000E7B RID: 3707
	public string factionAlways;

	// Token: 0x04000E7C RID: 3708
	public float initialUnlockChance = 100f;

	// Token: 0x04000E7D RID: 3709
	public float deltaUnlockChance;

	// Token: 0x04000E7E RID: 3710
	public float maxUnlockChance = 100f;

	// Token: 0x04000E7F RID: 3711
	public string requiredObjectiveName;

	// Token: 0x04000E80 RID: 3712
	public string altRequiredObjectiveName;

	// Token: 0x04000E81 RID: 3713
	public CampaignMilestone requiredMilestone;

	// Token: 0x04000E82 RID: 3714
	public string requiresNation;

	// Token: 0x04000E83 RID: 3715
	public bool oneTimeGlobally;

	// Token: 0x04000E84 RID: 3716
	public bool repeatable;

	// Token: 0x04000E85 RID: 3717
	public string orgGranted;

	// Token: 0x04000E86 RID: 3718
	public List<string> factionPrereq = new List<string>();

	// Token: 0x04000E87 RID: 3719
	public List<ResourceValue> resourcesGranted = new List<ResourceValue>();

	// Token: 0x04000E88 RID: 3720
	public ProjectRole AI_projectRole;

	// Token: 0x04000E89 RID: 3721
	private List<TIBilateralTemplate> _associatedBilatals;

	// Token: 0x04000E8A RID: 3722
	private List<TIBilateralTemplate> _associatedClaims;

	// Token: 0x04000E8B RID: 3723
	private List<TIHabModuleTemplate> _habModuleUnlocks;

	// Token: 0x04000E8C RID: 3724
	private List<TIShipPartTemplate> _shipPartUnlocks;

	// Token: 0x04000E8D RID: 3725
	private List<TIShipPartTemplate> _childShipPartUnlocks;
}
