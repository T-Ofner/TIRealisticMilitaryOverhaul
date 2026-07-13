using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000716 RID: 1814
	public struct FactionView
	{
		// Token: 0x06002BE9 RID: 11241 RVA: 0x000F0149 File Offset: 0x000EE349
		public FactionView(TIFactionState faction, TIFactionState playerFaction)
		{
			this.faction = faction;
			this.playerFaction = playerFaction;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x000F0159 File Offset: 0x000EE359
		public bool showLeader
		{
			get
			{
				return this.playerFaction.GetHighestIntel(this.faction) >= TemplateManager.global.intelToSeeFactionBasicData;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06002BEB RID: 11243 RVA: 0x000F017B File Offset: 0x000EE37B
		public string leader
		{
			get
			{
				if (!this.showLeader)
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return this.faction.leaderName;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06002BEC RID: 11244 RVA: 0x000F019B File Offset: 0x000EE39B
		public string fullLeader
		{
			get
			{
				if (!this.showLeader)
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return this.faction.leaderNameWithAddress;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06002BED RID: 11245 RVA: 0x000F01BB File Offset: 0x000EE3BB
		public string goal
		{
			get
			{
				if (this.playerFaction.GetHighestIntel(this.faction) < TemplateManager.global.intelToSeeFactionBasicData)
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				return Utilities.Capitalize(this.faction.goal);
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06002BEE RID: 11246 RVA: 0x000F01F8 File Offset: 0x000EE3F8
		public List<TIOrgState> knownUnassignedOrgsPool
		{
			get
			{
				TIFactionState pf = this.playerFaction;
				if (pf.GetIntel(this.faction) >= TemplateManager.global.intelToSeeFactionUnassignedOrgs || this.faction.councilors.Any<TICouncilorState>((TICouncilorState x) => pf.GetIntel(x) >= TemplateManager.global.intelToSeeCouncilorDetails))
				{
					return new List<TIOrgState>(this.faction.unassignedOrgs);
				}
				return new List<TIOrgState>();
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06002BEF RID: 11247 RVA: 0x000F0268 File Offset: 0x000EE468
		public string victory
		{
			get
			{
				if (this.playerFaction.GetHighestIntel(this.faction) < TemplateManager.global.intelToSeeFactionObjectives)
				{
					return Loc.T("UI.CouncilorView.Unknown");
				}
				if (this.faction.GetObjectivesByTypeAndStatus(ObjectiveType.Victory, ObjectiveStatus.Unlocked).Count > 0)
				{
					return Loc.T(new StringBuilder("TIObjectiveTemplate.VictorySummary.").Append(this.faction.templateName).ToString());
				}
				return Loc.T("UI.CouncilView.UndefinedVictoryCondition");
			}
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000F02E1 File Offset: 0x000EE4E1
		public List<TIObjectiveTemplate> GetObjectives(ObjectiveType objectiveType, ObjectiveStatus status)
		{
			if (this.playerFaction.GetIntel(this.faction) >= TemplateManager.global.intelToSeeFactionObjectives)
			{
				return this.faction.GetObjectivesByTypeAndStatus(objectiveType, status);
			}
			return new List<TIObjectiveTemplate>();
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000F0313 File Offset: 0x000EE513
		public string GetResourceString(FactionResource resource)
		{
			if (this.playerFaction.GetIntel(this.faction) >= TemplateManager.global.intelToSeeFactionResources)
			{
				return GeneralControlsController.ResourceReportString(this.faction, resource);
			}
			return Loc.T("UI.CouncilorView.UnknownSymbol");
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06002BF2 RID: 11250 RVA: 0x000F0349 File Offset: 0x000EE549
		public List<ProjectProgress> currentProjectProgress
		{
			get
			{
				if (this.playerFaction.GetHighestIntel(this.faction) < TemplateManager.global.intelToSeeFactionProjects)
				{
					return new List<ProjectProgress>();
				}
				return this.faction.currentProjectProgress;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x000F0379 File Offset: 0x000EE579
		public List<TIProjectTemplate> completedProjectsDistinct
		{
			get
			{
				if (this.playerFaction.GetHighestIntel(this.faction) < TemplateManager.global.intelToSeeFactionProjects)
				{
					return new List<TIProjectTemplate>();
				}
				return this.faction.completedProjectsDistinct;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06002BF4 RID: 11252 RVA: 0x000F03A9 File Offset: 0x000EE5A9
		public List<TIProjectTemplate> availableProjects
		{
			get
			{
				if (this.playerFaction.GetHighestIntel(this.faction) < TemplateManager.global.intelToSeeFactionProjects)
				{
					return new List<TIProjectTemplate>();
				}
				return this.faction.availableProjects;
			}
		}

		// Token: 0x040020FB RID: 8443
		private readonly TIFactionState playerFaction;

		// Token: 0x040020FC RID: 8444
		private readonly TIFactionState faction;
	}
}
