using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000733 RID: 1843
	public class FactionGoal_ProspectSites : FactionGoal_Space
	{
		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06002EB5 RID: 11957 RVA: 0x00100805 File Offset: 0x000FEA05
		// (set) Token: 0x06002EB6 RID: 11958 RVA: 0x0010080D File Offset: 0x000FEA0D
		public bool requireFleet { get; protected set; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x00100816 File Offset: 0x000FEA16
		// (set) Token: 0x06002EB8 RID: 11960 RVA: 0x0010081E File Offset: 0x000FEA1E
		public TISpaceBodyState targetSpaceBody { get; private set; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x00100827 File Offset: 0x000FEA27
		// (set) Token: 0x06002EBA RID: 11962 RVA: 0x0010082F File Offset: 0x000FEA2F
		public GoalType buildBaseGoal { get; private set; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06002EBB RID: 11963 RVA: 0x00100838 File Offset: 0x000FEA38
		// (set) Token: 0x06002EBC RID: 11964 RVA: 0x00100840 File Offset: 0x000FEA40
		public GoalType buildStationGoal { get; private set; }

		// Token: 0x06002EBD RID: 11965 RVA: 0x00100849 File Offset: 0x000FEA49
		public FactionGoal_ProspectSites()
		{
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x00100854 File Offset: 0x000FEA54
		public FactionGoal_ProspectSites(TIFactionState faction, int importance, TISpaceBodyState targetSpaceBody, bool requireFleet, GoalType foundBaseGoal, GoalType buildBaseGoal, GoalType buildStationGoal)
		{
			this.faction = faction;
			base.SetImportance(importance);
			this.targetSpaceBody = targetSpaceBody;
			this.subsequentGoals = new List<GoalType> { foundBaseGoal };
			this.buildBaseGoal = buildBaseGoal;
			this.buildStationGoal = buildStationGoal;
			this.requireFleet = requireFleet;
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x001008A7 File Offset: 0x000FEAA7
		public static FactionGoal_ProspectSites CreateGoal(FactionGoal_ProspectSites p)
		{
			FactionGoal_ProspectSites factionGoal_ProspectSites = GameStateManager.CreateNewGameState<FactionGoal_ProspectSites>();
			factionGoal_ProspectSites.targetSpaceBody = p.targetSpaceBody;
			factionGoal_ProspectSites.buildBaseGoal = p.buildBaseGoal;
			factionGoal_ProspectSites.buildStationGoal = p.buildStationGoal;
			factionGoal_ProspectSites.requireFleet = p.requireFleet;
			return factionGoal_ProspectSites;
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x001008DE File Offset: 0x000FEADE
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_ProspectSites>(base.ID, false);
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x001008ED File Offset: 0x000FEAED
		public override GoalType GetGoalType()
		{
			return GoalType.ProspectSites;
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x001008F0 File Offset: 0x000FEAF0
		public override TIGameState actor()
		{
			if (!(base.assignedFleet != null))
			{
				return this.faction.ref_gameState;
			}
			return base.assignedFleet.ref_gameState;
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x00100917 File Offset: 0x000FEB17
		public override TIGameState target()
		{
			return this.targetSpaceBody;
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x0010091F File Offset: 0x000FEB1F
		public override TIGameState location()
		{
			return this.targetSpaceBody;
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x00100927 File Offset: 0x000FEB27
		public override TIGameState goalProduct()
		{
			return this.targetSpaceBody;
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x0010092F File Offset: 0x000FEB2F
		public override bool RequiresFleet()
		{
			return this.requireFleet;
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x00100937 File Offset: 0x000FEB37
		public override bool ValidNewGoal()
		{
			return this.faction.CandidateForProspecting(this.targetSpaceBody);
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x0010094A File Offset: 0x000FEB4A
		public override bool InProgress()
		{
			return base.assignedFleet != null || this.faction.ProspectingSpaceBody(this.targetSpaceBody);
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x0010096D File Offset: 0x000FEB6D
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || this.targetSpaceBody == null || !this.faction.CandidateForProspecting(this.targetSpaceBody);
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x0010099C File Offset: 0x000FEB9C
		public override bool GoalFulfilled()
		{
			return !this.faction.CandidateForProspecting(this.targetSpaceBody);
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002ECB RID: 11979 RVA: 0x001009B2 File Offset: 0x000FEBB2
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_ProspectSites.fleetOps;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x001009B9 File Offset: 0x000FEBB9
		public override List<Type> spaceOperations
		{
			get
			{
				return FactionGoal_ProspectSites.spaceOps;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002ECD RID: 11981 RVA: 0x001009C0 File Offset: 0x000FEBC0
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x001009C3 File Offset: 0x000FEBC3
		public override void ChangeTarget(TIGameState newTarget)
		{
			if (newTarget != null && newTarget.isSpaceBodyState)
			{
				this.targetSpaceBody = newTarget.ref_spaceBody;
			}
			this.targetSpaceBody = null;
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x001009E4 File Offset: 0x000FEBE4
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			List<TIFactionGoalState> list = new List<TIFactionGoalState>();
			using (List<GoalType>.Enumerator enumerator = this.subsequentGoals.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == GoalType.FoundBase)
					{
						list.Add(new FactionGoal_FoundBase(this.faction, base.importance, this.targetSpaceBody.habSites.MaxBy<TIHabSiteState, float>((TIHabSiteState x) => AIEvaluators.EvaluateHabSite(this.faction, x, false, false, true)), this.buildBaseGoal, null, this.buildStationGoal, false, null));
					}
				}
			}
			return list;
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x00100A7C File Offset: 0x000FEC7C
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.Explorer;
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x00100A7F File Offset: 0x000FEC7F
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return FactionGoal_ProspectSites.preferredShipRoles;
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x00100A86 File Offset: 0x000FEC86
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x040021B8 RID: 8632
		private static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList) { typeof(SurveyPlanetFromFleetOperation) };

		// Token: 0x040021B9 RID: 8633
		private static readonly List<Type> spaceOps = new List<Type> { typeof(LaunchProbeOperation) };

		// Token: 0x040021BA RID: 8634
		private static readonly Dictionary<ShipRole, float> preferredShipRoles = new Dictionary<ShipRole, float>
		{
			{
				ShipRole.LM_Interdictor,
				1f
			},
			{
				ShipRole.LL_Intruder,
				1f
			}
		};
	}
}
