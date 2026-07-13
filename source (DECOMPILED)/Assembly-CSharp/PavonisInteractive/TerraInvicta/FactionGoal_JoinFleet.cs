using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000748 RID: 1864
	public class FactionGoal_JoinFleet : FactionGoal_Fleet
	{
		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x00105D54 File Offset: 0x00103F54
		// (set) Token: 0x0600303C RID: 12348 RVA: 0x00105D5C File Offset: 0x00103F5C
		public TISpaceFleetState targetFleet { get; protected set; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x00105D65 File Offset: 0x00103F65
		// (set) Token: 0x0600303E RID: 12350 RVA: 0x00105D6D File Offset: 0x00103F6D
		public FactionGoal_Fleet targetFleetGoal { get; protected set; }

		// Token: 0x0600303F RID: 12351 RVA: 0x00105D76 File Offset: 0x00103F76
		public FactionGoal_JoinFleet()
		{
		}

		// Token: 0x06003040 RID: 12352 RVA: 0x00105D80 File Offset: 0x00103F80
		public FactionGoal_JoinFleet(TIFactionState faction, TISpaceFleetState targetFleet)
		{
			this.faction = faction;
			this.targetFleetGoal = targetFleet.AssignedGoal();
			this.targetFleet = targetFleet;
			if (this.targetFleetGoal != null)
			{
				base.SetImportance(Mathf.Clamp(this.targetFleetGoal.importance - 1, 1, 19));
				return;
			}
			base.SetImportance(5);
		}

		// Token: 0x06003041 RID: 12353 RVA: 0x00105DDE File Offset: 0x00103FDE
		public static FactionGoal_JoinFleet CreateGoal(FactionGoal_JoinFleet p)
		{
			FactionGoal_JoinFleet factionGoal_JoinFleet = GameStateManager.CreateNewGameState<FactionGoal_JoinFleet>();
			factionGoal_JoinFleet.targetFleet = p.targetFleet;
			return factionGoal_JoinFleet;
		}

		// Token: 0x06003042 RID: 12354 RVA: 0x00105DF1 File Offset: 0x00103FF1
		public override void AssignFleet(TISpaceFleetState fleet)
		{
			TISpaceFleetState targetFleet = this.targetFleet;
			if (targetFleet != null)
			{
				FactionGoal_Fleet factionGoal_Fleet = targetFleet.AssignedGoal();
				if (factionGoal_Fleet != null)
				{
					factionGoal_Fleet.AddPendingFleet(fleet);
				}
			}
			base.AssignFleet(fleet);
		}

		// Token: 0x06003043 RID: 12355 RVA: 0x00105E18 File Offset: 0x00104018
		public override void UnassignFleet()
		{
			TISpaceFleetState targetFleet = this.targetFleet;
			if (targetFleet != null)
			{
				FactionGoal_Fleet factionGoal_Fleet = targetFleet.AssignedGoal();
				if (factionGoal_Fleet != null)
				{
					factionGoal_Fleet.RemovePendingFleet(base.assignedFleet);
				}
			}
			base.UnassignFleet();
		}

		// Token: 0x06003044 RID: 12356 RVA: 0x00105E43 File Offset: 0x00104043
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_JoinFleet>(base.ID, false);
		}

		// Token: 0x06003045 RID: 12357 RVA: 0x00105E52 File Offset: 0x00104052
		public override GoalType GetGoalType()
		{
			return GoalType.JoinFleet;
		}

		// Token: 0x06003046 RID: 12358 RVA: 0x00105E56 File Offset: 0x00104056
		public override TIGameState actor()
		{
			return base.assignedFleet;
		}

		// Token: 0x06003047 RID: 12359 RVA: 0x00105E5E File Offset: 0x0010405E
		public override TIGameState target()
		{
			return this.targetFleet;
		}

		// Token: 0x06003048 RID: 12360 RVA: 0x00105E66 File Offset: 0x00104066
		public override TIGameState location()
		{
			return this.targetFleet.location;
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x00105E73 File Offset: 0x00104073
		public override TIGameState goalProduct()
		{
			return this.targetFleet;
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x00105E7B File Offset: 0x0010407B
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x00105E7E File Offset: 0x0010407E
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x00105E81 File Offset: 0x00104081
		public override float ComputeDesiredFleetCombatValue()
		{
			return AIEvaluators.GetThreatLevelAtLocation(this.faction, this.target(), true);
		}

		// Token: 0x0600304D RID: 12365 RVA: 0x00105E95 File Offset: 0x00104095
		public override bool ReadyForTransferToTarget(TISpaceFleetState fleet)
		{
			return (fleet.ref_system != null && fleet.ref_system == this.targetFleet.ref_system) || base.ReadyForTransferToTarget(fleet);
		}

		// Token: 0x0600304E RID: 12366 RVA: 0x00105EC6 File Offset: 0x001040C6
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x0600304F RID: 12367 RVA: 0x00105ECD File Offset: 0x001040CD
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.NoRole;
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x00105ED0 File Offset: 0x001040D0
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return Enums.ShipRoles.ToDictionary<ShipRole, ShipRole, float>((ShipRole x) => x, (ShipRole x) => 1f);
		}

		// Token: 0x06003051 RID: 12369 RVA: 0x00105F28 File Offset: 0x00104128
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			FactionGoal_JoinFleet factionGoal_JoinFleet = testGoal as FactionGoal_JoinFleet;
			return factionGoal_JoinFleet != null && base.assignedFleet != null && base.assignedFleet == factionGoal_JoinFleet.assignedFleet;
		}

		// Token: 0x06003052 RID: 12370 RVA: 0x00105F62 File Offset: 0x00104162
		public override bool ValidNewGoal()
		{
			return this.targetFleet != null && this.targetFleet.faction == this.faction;
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x00105F8A File Offset: 0x0010418A
		public override bool GoalFulfilled()
		{
			return base.assignedFleet == null || base.assignedFleet == this.targetFleet;
		}

		// Token: 0x06003054 RID: 12372 RVA: 0x00105FAD File Offset: 0x001041AD
		public override bool ShouldDiscardGoal()
		{
			return base.assignedFleet == null || this.targetFleet == null || base.importance <= 0 || this.targetFleet.faction != this.faction;
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x00105FEC File Offset: 0x001041EC
		public override bool InProgress()
		{
			return base.assignedFleet != null && this.targetFleet != null && base.assignedFleet.transferAssigned;
		}

		// Token: 0x06003056 RID: 12374 RVA: 0x00106018 File Offset: 0x00104218
		public override void ChangeTarget(TIGameState newTarget)
		{
			FactionGoal_Fleet factionGoal_Fleet = this.targetFleet.AssignedGoal();
			if (factionGoal_Fleet != null)
			{
				factionGoal_Fleet.RemovePendingFleet(base.assignedFleet);
			}
			this.targetFleet = ((newTarget != null) ? newTarget.ref_fleet : null);
			if (this.targetFleet != null)
			{
				this.targetFleetGoal = this.targetFleet.AssignedGoal();
				FactionGoal_Fleet targetFleetGoal = this.targetFleetGoal;
				if (targetFleetGoal == null)
				{
					return;
				}
				targetFleetGoal.AddPendingFleet(base.assignedFleet);
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x0010608A File Offset: 0x0010428A
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_JoinFleet.incompatibleFleetGoals;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x00106091 File Offset: 0x00104291
		public override List<Type> fleetOperations
		{
			get
			{
				return new List<Type>(FactionGoal_Fleet.coreFleetOpsList) { typeof(MergeFleetOperation) };
			}
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x001060AD File Offset: 0x001042AD
		public override bool NeedsShipsOrdered()
		{
			return false;
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x001060B0 File Offset: 0x001042B0
		public override void OnGoalDiscarded()
		{
			if (TIGameState.Valid(this.targetFleetGoal) && !this.targetFleetGoal.ShouldDiscardGoal() && this.targetFleetGoal.CanUseFleet() && base.assignedFleet != null)
			{
				if (this.targetFleetGoal.LookingForFleet() && base.assignedFleet.CanFulfillGoal(this, false))
				{
					this.targetFleetGoal.AssignFleet(base.assignedFleet);
					return;
				}
				if (this.targetFleetGoal.assignedFleet != null && this.targetFleetGoal.NeedsShipsOrdered())
				{
					this.faction.AddGoal(new FactionGoal_JoinFleet(this.faction, this.targetFleetGoal.assignedFleet), HandleDuplicateGoalRule.Ignore, base.assignedFleet);
				}
			}
		}

		// Token: 0x040021F1 RID: 8689
		private static readonly List<GoalType> incompatibleFleetGoals = new List<GoalType>();
	}
}
