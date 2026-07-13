using System;
using System.Collections.Generic;
using System.Linq;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Actions;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000774 RID: 1908
	public class TIGlobalResearchState : TIGameState, IGameStateVisualizer
	{
		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06003B3C RID: 15164 RVA: 0x0016461F File Offset: 0x0016281F
		// (set) Token: 0x06003B3D RID: 15165 RVA: 0x00164627 File Offset: 0x00162827
		public List<string> finishedTechsNames { get; private set; }

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06003B3E RID: 15166 RVA: 0x00164630 File Offset: 0x00162830
		// (set) Token: 0x06003B3F RID: 15167 RVA: 0x00164638 File Offset: 0x00162838
		public List<string> finishedOneTimeOnlyProjectNames { get; private set; }

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06003B40 RID: 15168 RVA: 0x00164641 File Offset: 0x00162841
		public static bool UseHarshTechTree
		{
			get
			{
				return GameStateManager.GlobalResearch().useHarshTree;
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06003B41 RID: 15169 RVA: 0x0016464D File Offset: 0x0016284D
		public static TIGlobalResearchState globalResearch
		{
			get
			{
				return GameStateManager.GlobalResearch();
			}
		}

		// Token: 0x06003B42 RID: 15170 RVA: 0x00164654 File Offset: 0x00162854
		public override bool Initialize()
		{
			this.finishedTechsNames = new List<string>();
			this.displayName = "Global Research";
			return true;
		}

		// Token: 0x06003B43 RID: 15171 RVA: 0x00164670 File Offset: 0x00162870
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			if (!this.gameStateSubjectCreated)
			{
				this.campaignStartYear = GameStateManager.Time().template.year;
				this.techProgress = new TechProgress[3];
				this.techProgress[0] = new TechProgress(GameStateManager.Time().template.startingTechs[0]);
				this.techProgress[1] = new TechProgress(GameStateManager.Time().template.startingTechs[1]);
				this.techProgress[2] = new TechProgress(GameStateManager.Time().template.startingTechs[2]);
				base.PostGameStateCreateInit_OnCreationOnly_1();
			}
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x0016470C File Offset: 0x0016290C
		public override void PostGlobalGameStateCreateInit_2()
		{
			this._allTechs = new List<TITechTemplate>();
			this._allProjects = new List<TIProjectTemplate>();
			if (this.finishedOneTimeOnlyProjectNames == null)
			{
				this.finishedOneTimeOnlyProjectNames = new List<string>();
			}
			if (this.endGameTechsCompletedByCategory == null)
			{
				this.endGameTechsCompletedByCategory = Enums.TechCategories.ToDictionary<TechCategory, TechCategory, int>((TechCategory x) => x, (TechCategory y) => 0);
			}
			foreach (TITechTemplate titechTemplate in TemplateManager.IterateByClass<TITechTemplate>(true))
			{
				this._allTechs.Add(titechTemplate);
			}
			foreach (TIProjectTemplate tiprojectTemplate in TemplateManager.IterateByClass<TIProjectTemplate>(true))
			{
				this._allProjects.Add(tiprojectTemplate);
			}
			int k;
			Action<TIFactionState> <>9__2;
			int i;
			for (k = 0; k <= 2; k = i + 1)
			{
				if (float.IsNaN(this.techProgress[k].accumulatedResearch) || float.IsInfinity(this.techProgress[k].accumulatedResearch))
				{
					this.techProgress[k].accumulatedResearch = 0f;
					List<TIFactionState> list = this.techProgress[k].factionContributions.Keys.ToList<TIFactionState>();
					Action<TIFactionState> action;
					if ((action = <>9__2) == null)
					{
						action = (<>9__2 = delegate(TIFactionState x)
						{
							this.techProgress[k].factionContributions[x] = 0f;
						});
					}
					list.ForEach(action);
				}
				i = k;
			}
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x001648EC File Offset: 0x00162AEC
		public override void PostInitializationInit_4()
		{
			this.finishedTechs = new List<TITechTemplate>();
			this.finishedOneTimeOnlyProjects = new List<TIProjectTemplate>();
			if (!this.gameStateSubjectCreated)
			{
				foreach (TITechTemplate titechTemplate in TemplateManager.IterateByClass<TITechTemplate>(true))
				{
					if (titechTemplate.FinishedBeforeCampaignStart(this.campaignStartYear))
					{
						this.GrantTech(titechTemplate.dataName, false, true);
					}
				}
				foreach (string text in GameStateManager.Time().template.globalTechsCompleted.Where<string>((string x) => !string.IsNullOrEmpty(x)))
				{
					this.GrantTech(text, false, true);
				}
				this.gameStateSubjectCreated = true;
			}
			else
			{
				foreach (string text2 in this.finishedTechsNames)
				{
					this.AddFinishedTech(text2, true);
				}
				foreach (string text3 in this.finishedOneTimeOnlyProjectNames)
				{
					TIProjectTemplate tiprojectTemplate = TemplateManager.Find<TIProjectTemplate>(text3, false);
					if (tiprojectTemplate != null)
					{
						this.finishedOneTimeOnlyProjects.AddUnique(tiprojectTemplate);
					}
				}
			}
			foreach (TITechTemplate titechTemplate2 in this.finishedTechs.ToList<TITechTemplate>())
			{
				if (!titechTemplate2.TechPrereqsSatisfied(this.finishedTechs))
				{
					foreach (TIGenericTechTemplate tigenericTechTemplate in titechTemplate2.TechPrereqs)
					{
						if (!this.finishedTechs.Contains(tigenericTechTemplate))
						{
							this.GrantTech(tigenericTechTemplate.dataName, false, true);
							Log.Error("Save repair: granting " + tigenericTechTemplate.dataName + " as prereq for already finished tech " + titechTemplate2.dataName, Array.Empty<object>());
						}
					}
				}
			}
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x00164B5C File Offset: 0x00162D5C
		public static List<TITechTemplate> GetAllTechs()
		{
			return GameStateManager.GlobalResearch()._allTechs;
		}

		// Token: 0x06003B47 RID: 15175 RVA: 0x00164B68 File Offset: 0x00162D68
		public static List<TIProjectTemplate> GetAllProjects()
		{
			return GameStateManager.GlobalResearch()._allProjects;
		}

		// Token: 0x06003B48 RID: 15176 RVA: 0x00164B74 File Offset: 0x00162D74
		private void AddFinishedTech(string templateName, bool duringInit = false)
		{
			TITechTemplate titechTemplate = TemplateManager.Find<TITechTemplate>(templateName, false);
			if (titechTemplate != null)
			{
				this.AddFinishedTech(titechTemplate, duringInit);
				return;
			}
			Log.Error("Bad or finished templateName " + templateName + " passed to Set Finished Techs", Array.Empty<object>());
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x00164BB0 File Offset: 0x00162DB0
		private void AddFinishedTech(TITechTemplate finishedTech, bool duringInit = false)
		{
			if (finishedTech != null)
			{
				if (!this.finishedTechsNames.Contains(finishedTech.dataName))
				{
					this.finishedTechsNames.Add(finishedTech.dataName);
				}
				if (!this.finishedTechs.Contains(finishedTech))
				{
					this.finishedTechs.Add(finishedTech);
				}
				if (finishedTech.endGameTech && !duringInit)
				{
					Dictionary<TechCategory, int> dictionary = this.endGameTechsCompletedByCategory;
					TechCategory techCategory = finishedTech.techCategory;
					dictionary[techCategory]++;
				}
				if (this.AllTechsFinished())
				{
					GameControl.control.activePlayer.UnlockAchievement("researchAllTechs");
				}
			}
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x00164C46 File Offset: 0x00162E46
		public void AddFinishedOneTimeOnlyProject(TIProjectTemplate finishedProject)
		{
			if (finishedProject != null)
			{
				this.finishedOneTimeOnlyProjectNames.AddUnique(finishedProject.dataName);
				this.finishedOneTimeOnlyProjects.AddUnique(finishedProject);
			}
		}

		// Token: 0x06003B4B RID: 15179 RVA: 0x00164C6C File Offset: 0x00162E6C
		private bool AllTechsFinished()
		{
			List<TITechTemplate> list = (from x in TIGlobalResearchState.GetAllTechs()
				where !x.endGameTech
				select x).ToList<TITechTemplate>();
			List<TITechTemplate> list2 = this.finishedTechs.Where<TITechTemplate>((TITechTemplate x) => !x.endGameTech).ToList<TITechTemplate>();
			return list.Count == list2.Count;
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x00164CE8 File Offset: 0x00162EE8
		public string TechCompletionDate(int slot)
		{
			TIDateTime tidateTime = TITimeState.Now();
			TechProgress techProgress = this.GetTechProgress(slot);
			float num = techProgress.techTemplate.GetResearchCost(null) - techProgress.accumulatedResearch;
			if (num > 0f)
			{
				float num2 = 0f;
				foreach (TIFactionState tifactionState in GameStateManager.AllHumanFactions())
				{
					num2 += tifactionState.PointsToSlot(slot, tifactionState.GetDailyIncome(FactionResource.Research, false, false), (float)tifactionState.TotalResearchWeights(tifactionState.OrgProjectAllowed(), tifactionState.HabProjectAllowed()));
				}
				if (num2 <= 0f)
				{
					return string.Empty;
				}
				float num3 = num / num2;
				if (!tidateTime.TryAddDays(num3))
				{
					return string.Empty;
				}
			}
			return tidateTime.ToCustomDateString();
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x00164D9C File Offset: 0x00162F9C
		public void AddResearchToTech(int slot, float contribution, TIFactionState factionState)
		{
			TIHistoricalData.Record_Sum(factionState, "Effective research per day", contribution / 60f, 60f, true);
			TIHistoricalData.Record_Sum(factionState, "Effective global research per day", contribution / 60f, 60f, true);
			this.techProgress[slot].accumulatedResearch += contribution;
			if (!this.techProgress[slot].factionContributions.Keys.Contains(factionState))
			{
				this.techProgress[slot].factionContributions.Add(factionState, contribution);
				return;
			}
			Dictionary<TIFactionState, float> factionContributions = this.techProgress[slot].factionContributions;
			factionContributions[factionState] += contribution;
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x00164E3D File Offset: 0x0016303D
		public static List<TITechTemplate> FinishedTechs()
		{
			return GameStateManager.GlobalResearch().finishedTechs;
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x00164E49 File Offset: 0x00163049
		public static bool TechFinished(TITechTemplate tech)
		{
			return GameStateManager.GlobalResearch().finishedTechs.Contains(tech);
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x00164E5B File Offset: 0x0016305B
		public bool IsTechFinished(TITechTemplate tech)
		{
			return this.finishedTechs.Contains(tech);
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06003B51 RID: 15185 RVA: 0x00164E6C File Offset: 0x0016306C
		public static List<TITechTemplate> UnlockedTechs
		{
			get
			{
				TIGlobalResearchState tiglobalResearchState = GameStateManager.GlobalResearch();
				List<TITechTemplate> list = new List<TITechTemplate>();
				List<TITechTemplate> list2 = new List<TITechTemplate>();
				foreach (TITechTemplate titechTemplate in TIGlobalResearchState.GetAllTechs())
				{
					if (titechTemplate.endGameTech)
					{
						list.Add(titechTemplate);
					}
					else if (!tiglobalResearchState.finishedTechs.Contains(titechTemplate) && titechTemplate.TechPrereqsSatisfied(tiglobalResearchState.finishedTechs))
					{
						list2.Add(titechTemplate);
					}
				}
				if (list2.Count == 0)
				{
					list2.AddRange(list);
				}
				return list2;
			}
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x00164F14 File Offset: 0x00163114
		public static List<TITechTemplate> AvailableTechs()
		{
			TIGlobalResearchState tiglobalResearchState = GameStateManager.GlobalResearch();
			List<TITechTemplate> list = new List<TITechTemplate>();
			List<TITechTemplate> inProgress = TIGlobalResearchState.CurrentResearchingTechs;
			List<TITechTemplate> list2 = new List<TITechTemplate>();
			foreach (TITechTemplate titechTemplate in TIGlobalResearchState.GetAllTechs())
			{
				if (titechTemplate.endGameTech)
				{
					list2.Add(titechTemplate);
				}
				else if (!tiglobalResearchState.finishedTechs.Contains(titechTemplate) && !inProgress.Contains(titechTemplate) && titechTemplate.TechPrereqsSatisfied(tiglobalResearchState.finishedTechs))
				{
					list.Add(titechTemplate);
				}
			}
			if (list.Count == 0)
			{
				list.AddRange(list2.Where<TITechTemplate>((TITechTemplate x) => !inProgress.Contains(x)));
			}
			return list;
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x00164FF0 File Offset: 0x001631F0
		public int GetSlotForFactionCompletedTechs(TIFactionState faction)
		{
			foreach (FinishedTechData finishedTechData in this.finishedTechData)
			{
				if (finishedTechData.winningCouncil == faction)
				{
					return finishedTechData.slot;
				}
			}
			return -1;
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x00165058 File Offset: 0x00163258
		public void AssignNewTechToSlot(TITechTemplate template, int slot)
		{
			TITechTemplate techTemplate = this.techProgress[slot].techTemplate;
			this.techProgress[slot].techTemplateName = template.dataName;
			FinishedTechData finishedTechData = default(FinishedTechData);
			foreach (FinishedTechData finishedTechData2 in this.finishedTechData)
			{
				if (finishedTechData2.slot == slot)
				{
					finishedTechData = finishedTechData2;
					break;
				}
			}
			this.finishedTechData.Remove(finishedTechData);
			if (finishedTechData.winningCouncil == null || techTemplate == null || template == null)
			{
				Log.Error("Nullage in AssignnewTechToSlot", Array.Empty<object>());
				return;
			}
			this.techProgress[slot].selector = finishedTechData.winningCouncil;
			TINotificationQueueState.LogTechCompleteAndNewTechSelected(finishedTechData.winningCouncil, techTemplate, template);
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x0016512C File Offset: 0x0016332C
		public TechProgress GetTechProgress(int slot)
		{
			return this.techProgress[slot];
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06003B56 RID: 15190 RVA: 0x00165138 File Offset: 0x00163338
		public static List<TITechTemplate> CurrentResearchingTechs
		{
			get
			{
				TIGlobalResearchState tiglobalResearchState = GameStateManager.GlobalResearch();
				return new List<TITechTemplate>
				{
					tiglobalResearchState.techProgress[0].techTemplate,
					tiglobalResearchState.techProgress[1].techTemplate,
					tiglobalResearchState.techProgress[2].techTemplate
				};
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06003B57 RID: 15191 RVA: 0x00165189 File Offset: 0x00163389
		// (set) Token: 0x06003B58 RID: 15192 RVA: 0x00165191 File Offset: 0x00163391
		public List<string> FinishedTechDataNames
		{
			get
			{
				return this.finishedTechsNames;
			}
			set
			{
				this.finishedTechsNames = value;
			}
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x0016519C File Offset: 0x0016339C
		public static float GetAccumulatedResearchByTech(TITechTemplate tech)
		{
			TIGlobalResearchState tiglobalResearchState = GameStateManager.GlobalResearch();
			for (int i = 0; i <= 2; i++)
			{
				if (tiglobalResearchState.techProgress[i].techTemplate == tech)
				{
					return tiglobalResearchState.techProgress[i].accumulatedResearch;
				}
			}
			return 0f;
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x001651E0 File Offset: 0x001633E0
		public TIFactionState Leader(int slot)
		{
			if (this.techProgress[slot].factionContributions.Count > 0)
			{
				return this.techProgress[slot].factionContributions.Aggregate<KeyValuePair<TIFactionState, float>>(delegate(KeyValuePair<TIFactionState, float> l, KeyValuePair<TIFactionState, float> r)
				{
					if (l.Value <= r.Value)
					{
						return r;
					}
					return l;
				}).Key;
			}
			return null;
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x00165240 File Offset: 0x00163440
		public int GetSlotForTech(TITechTemplate tech)
		{
			foreach (TechProgress techProgress in this.techProgress)
			{
				if (techProgress.techTemplate == tech)
				{
					return this.techProgress.IndexOf(techProgress);
				}
			}
			return -1;
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x00165280 File Offset: 0x00163480
		public void GrantTech(string techName, bool logit = false, bool startup = false)
		{
			TITechTemplate titechTemplate = TemplateManager.Find<TITechTemplate>(techName, false);
			if (titechTemplate != null)
			{
				this.AddFinishedTech(techName, false);
				int num = (TIGlobalResearchState.CurrentResearchingTechs.Contains(titechTemplate) ? this.GetSlotForTech(titechTemplate) : (-1));
				this.finishedTechData.Add(new FinishedTechData
				{
					winningCouncil = null,
					slot = num
				});
				foreach (TIFactionState tifactionState in GameStateManager.AllHumanFactions().ToList<TIFactionState>().Shuffle<TIFactionState>())
				{
					tifactionState.OnPublicTechCompleted(titechTemplate, 0f);
					GameControl.eventManager.TriggerEvent(new ResearchUpdated(tifactionState), null, new object[] { tifactionState });
				}
				if (logit)
				{
					TINotificationQueueState.LogTechComplete(GameControl.control.activePlayer, titechTemplate, num, true, "", "");
				}
				foreach (TIEffectTemplate tieffectTemplate in titechTemplate.Effects)
				{
					TIEffectsState.AddEffect(tieffectTemplate, null, null, null, techName);
				}
				foreach (TIFactionState tifactionState2 in GameStateManager.AllHumanFactions().ToList<TIFactionState>().Shuffle<TIFactionState>())
				{
					tifactionState2.OnPublicTechCompleted_PostEffectsApplied(titechTemplate, startup);
				}
			}
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x00165400 File Offset: 0x00163600
		public void OnTechFinished(int slot)
		{
			TIFactionState tifactionState = this.Leader(slot);
			FinishedTechData finishedTechData = new FinishedTechData(slot, tifactionState);
			this.finishedTechData.Add(finishedTechData);
			this.AddFinishedTech(this.techProgress[slot].techTemplate, false);
			string longtermTechTarget = tifactionState.longtermTechTarget;
			this.CheckForAutoPickTech(tifactionState);
			TIGenericTechTemplate tigenericTechTemplate = null;
			if (!string.IsNullOrEmpty(longtermTechTarget))
			{
				tigenericTechTemplate = (TITechTemplate)TIGlobalResearchState.globalResearch.nextPrereqTechToTarget(longtermTechTarget, tifactionState, true);
			}
			TIFactionState tifactionState2 = tifactionState;
			TITechTemplate techTemplate = this.techProgress[slot].techTemplate;
			bool flag = false;
			string text = (tifactionState.isActivePlayer ? ((tigenericTechTemplate != null) ? tigenericTechTemplate.displayName : null) : "");
			TIGenericTechTemplate tigenericTechTemplate2 = TemplateManager.Find<TIGenericTechTemplate>(longtermTechTarget, true);
			TINotificationQueueState.LogTechComplete(tifactionState2, techTemplate, slot, flag, text, (tigenericTechTemplate2 != null) ? tigenericTechTemplate2.displayName : null);
			foreach (TIFactionState tifactionState3 in GameStateManager.AllHumanFactions().ToList<TIFactionState>().Shuffle<TIFactionState>())
			{
				tifactionState3.OnPublicTechCompleted(this.techProgress[slot].techTemplate, this.techProgress[slot].factionContributions.ContainsKey(tifactionState3) ? (this.techProgress[slot].factionContributions[tifactionState3] / this.techProgress[slot].accumulatedResearch) : 0f);
				GameControl.eventManager.TriggerEvent(new ResearchUpdated(tifactionState3), null, new object[] { tifactionState3 });
			}
			foreach (TIEffectTemplate tieffectTemplate in this.techProgress[slot].techTemplate.Effects)
			{
				TIEffectsState.AddEffect(tieffectTemplate, tifactionState, null, null, this.techProgress[slot].techTemplate.dataName);
			}
			foreach (TIFactionState tifactionState4 in GameStateManager.AllHumanFactions().ToList<TIFactionState>().Shuffle<TIFactionState>())
			{
				tifactionState4.OnPublicTechCompleted_PostEffectsApplied(this.techProgress[slot].techTemplate, false);
			}
			this.techProgress[slot].accumulatedResearch = 0f;
			foreach (TIFactionState tifactionState5 in GameStateManager.AllHumanFactions())
			{
				this.techProgress[slot].factionContributions[tifactionState5] = 0f;
				tifactionState5.EndTechRace();
				tifactionState5.ClearPassiveTechSlot();
			}
			float num = this.finishedTechs.Sum<TITechTemplate>((TITechTemplate x) => x.GetResearchCost(null));
			float num2 = GameStateManager.AllHumanFactions().Sum<TIFactionState>((TIFactionState x) => x.completedProjects.Sum<TIProjectTemplate>((TIProjectTemplate y) => y.GetResearchCost(x)));
			TIHistoricalData.Record(this, "Total tech investment", num, 0f, true);
			TIHistoricalData.Record(this, "Total project investment", num2, 0f, true);
			TIHistoricalData.Record(this, "Total tech investment ratio", num / (num + num2), 0f, true);
			if (tigenericTechTemplate != null)
			{
				PlayerAction playerAction = new SelectTechAction(tifactionState, slot, (TITechTemplate)tigenericTechTemplate);
				tifactionState.playerControl.StartAction(playerAction);
			}
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x00165734 File Offset: 0x00163934
		public bool CheckForAutoPickTech(TIFactionState faction)
		{
			if (string.IsNullOrEmpty(faction.longtermTechTarget))
			{
				return false;
			}
			string targetTechName = faction.longtermTechTarget;
			if (!this.FinishedTechDataNames.Contains(targetTechName) && faction.completedProjectsDistinct.Where<TIProjectTemplate>((TIProjectTemplate x) => x.dataName == targetTechName).ToList<TIProjectTemplate>().Count == 0)
			{
				return true;
			}
			faction.SetLongTermTechTarget("");
			return false;
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x001657A8 File Offset: 0x001639A8
		public TIGenericTechTemplate nextPrereqTechToTarget(string targetTechName, TIFactionState faction, bool needTechReturned = false)
		{
			TIGenericTechTemplate targetTechTemplate = TemplateManager.Find<TIGenericTechTemplate>(targetTechName, true);
			targetTechTemplate.AllPrereqFor(faction, true);
			if (targetTechTemplate.isProject())
			{
				if (faction.availableProjects.Contains(targetTechTemplate) && !faction.CurrentlyActiveProjects().Contains(targetTechTemplate) && ((!needTechReturned && targetTechTemplate.isProject()) || (needTechReturned && targetTechTemplate.isGlobalTech())))
				{
					return targetTechTemplate;
				}
				TIGenericTechTemplate tigenericTechTemplate;
				if (needTechReturned)
				{
					tigenericTechTemplate = (from x in TIGlobalResearchState.AvailableTechs()
						where this.GetDescendentTechs(new TITechTemplate[] { x }, faction, 99).Contains(targetTechTemplate) && !TIGlobalResearchState.CurrentResearchingTechs.Contains(x)
						select x).FirstOrDefault<TITechTemplate>();
				}
				else
				{
					tigenericTechTemplate = faction.availableProjects.Where<TIProjectTemplate>((TIProjectTemplate x) => this.GetDescendentTechs(new TIProjectTemplate[] { x }, faction, 99).Contains(targetTechTemplate) && x.ref_project != null && !faction.CurrentlyActiveProjects().Contains(x)).FirstOrDefault<TIProjectTemplate>();
				}
				return tigenericTechTemplate;
			}
			else
			{
				if (TIGlobalResearchState.AvailableTechs().Contains(targetTechTemplate) && !TIGlobalResearchState.CurrentResearchingTechs.Contains(targetTechTemplate))
				{
					return targetTechTemplate;
				}
				return (from x in TIGlobalResearchState.AvailableTechs()
					where this.GetDescendentTechs(new TITechTemplate[] { x }, faction, 99).Contains(targetTechTemplate) && !TIGlobalResearchState.CurrentResearchingTechs.Contains(x)
					select x).FirstOrDefault<TITechTemplate>();
			}
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x001658E0 File Offset: 0x00163AE0
		public IEnumerable<TIGenericTechTemplate> GetDescendentTechs(IEnumerable<TIGenericTechTemplate> ancestors, TIFactionState faction, int generationCount)
		{
			if (generationCount == 0)
			{
				return Enumerable.Empty<TIGenericTechTemplate>();
			}
			IEnumerable<TIGenericTechTemplate> enumerable = ancestors.SelectMany<TIGenericTechTemplate, TIGenericTechTemplate>((TIGenericTechTemplate x) => x.AllPrereqFor(faction, false));
			if (generationCount == 1)
			{
				return enumerable;
			}
			return enumerable.Union<TIGenericTechTemplate>(this.GetDescendentTechs(enumerable, faction, generationCount - 1));
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x00165934 File Offset: 0x00163B34
		public void CheckForCompletedTechs()
		{
			int num = 0;
			foreach (TechProgress techProgress in this.techProgress)
			{
				if (techProgress.accumulatedResearch >= techProgress.techTemplate.GetResearchCost(null))
				{
					this.OnTechFinished(num);
				}
				num++;
			}
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x0016597B File Offset: 0x00163B7B
		public void DailyResearchUpdate(TimeEventStart e)
		{
			GameControl.StartSimulationAction(this.dailyResearchCmd);
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x00165988 File Offset: 0x00163B88
		public void CreateVisualizer(TIDataTemplate myTemplate)
		{
			this.dailyResearchCmd.researchState = this;
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.DailyResearchUpdate), "DailyUpdate", null, true, false);
		}

		// Token: 0x04002557 RID: 9559
		[SerializeField]
		private TechProgress[] techProgress;

		// Token: 0x04002558 RID: 9560
		[SerializeField]
		private int campaignStartYear;

		// Token: 0x0400255B RID: 9563
		private List<FinishedTechData> finishedTechData = new List<FinishedTechData>();

		// Token: 0x0400255C RID: 9564
		[SerializeField]
		private bool gameStateSubjectCreated;

		// Token: 0x0400255D RID: 9565
		private List<TITechTemplate> finishedTechs;

		// Token: 0x0400255E RID: 9566
		[fsIgnore]
		public List<TIProjectTemplate> finishedOneTimeOnlyProjects;

		// Token: 0x0400255F RID: 9567
		private List<TITechTemplate> _allTechs;

		// Token: 0x04002560 RID: 9568
		private List<TIProjectTemplate> _allProjects;

		// Token: 0x04002561 RID: 9569
		[SerializeField]
		private bool useHarshTree;

		// Token: 0x04002562 RID: 9570
		public Dictionary<TechCategory, int> endGameTechsCompletedByCategory;

		// Token: 0x04002563 RID: 9571
		[fsIgnore]
		protected JointResearchDailyUpdate dailyResearchCmd = new JointResearchDailyUpdate();
	}
}
