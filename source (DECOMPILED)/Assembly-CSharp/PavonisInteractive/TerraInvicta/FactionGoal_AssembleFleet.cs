using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000747 RID: 1863
	public class FactionGoal_AssembleFleet : FactionGoal_Fleet
	{
		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x0600301A RID: 12314 RVA: 0x00105AB0 File Offset: 0x00103CB0
		// (set) Token: 0x0600301B RID: 12315 RVA: 0x00105AB8 File Offset: 0x00103CB8
		public TISpaceGameState assemblyLocation { get; private set; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x00105AC1 File Offset: 0x00103CC1
		// (set) Token: 0x0600301D RID: 12317 RVA: 0x00105AC9 File Offset: 0x00103CC9
		public TISpaceGameState assemblyPermaLocation { get; private set; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x00105AD2 File Offset: 0x00103CD2
		// (set) Token: 0x0600301F RID: 12319 RVA: 0x00105ADA File Offset: 0x00103CDA
		public float maxStrength { get; private set; }

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06003020 RID: 12320 RVA: 0x00105AE3 File Offset: 0x00103CE3
		// (set) Token: 0x06003021 RID: 12321 RVA: 0x00105AEB File Offset: 0x00103CEB
		public bool constructionOnly { get; private set; }

		// Token: 0x06003022 RID: 12322 RVA: 0x00105AF4 File Offset: 0x00103CF4
		public FactionGoal_AssembleFleet()
		{
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x00105AFC File Offset: 0x00103CFC
		public FactionGoal_AssembleFleet(TIFactionState faction, int importance, TISpaceGameState assemblyLocation, float maxStrength = float.PositiveInfinity, bool constructionOnly = false)
		{
			this.faction = faction;
			this.assemblyLocation = assemblyLocation;
			this.SetPermaLocation();
			this.maxStrength = maxStrength;
			this.constructionOnly = constructionOnly;
			base.SetImportance(importance);
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x00105B2F File Offset: 0x00103D2F
		public static FactionGoal_AssembleFleet CreateGoal(FactionGoal_AssembleFleet p)
		{
			FactionGoal_AssembleFleet factionGoal_AssembleFleet = GameStateManager.CreateNewGameState<FactionGoal_AssembleFleet>();
			factionGoal_AssembleFleet.assemblyLocation = p.assemblyLocation;
			factionGoal_AssembleFleet.SetPermaLocation();
			factionGoal_AssembleFleet.maxStrength = p.maxStrength;
			factionGoal_AssembleFleet.constructionOnly = p.constructionOnly;
			return factionGoal_AssembleFleet;
		}

		// Token: 0x06003025 RID: 12325 RVA: 0x00105B60 File Offset: 0x00103D60
		private void SetPermaLocation()
		{
			this.assemblyPermaLocation = this.assemblyLocation.ref_naturalSpaceObject.ref_orbit ?? this.assemblyLocation.ref_naturalSpaceObject.orbits[0];
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x00105B92 File Offset: 0x00103D92
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_AssembleFleet>(base.ID, false);
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x00105BA1 File Offset: 0x00103DA1
		public override GoalType GetGoalType()
		{
			return GoalType.AssembleFleet;
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x00105BA5 File Offset: 0x00103DA5
		public override TIGameState actor()
		{
			return base.assignedFleet;
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x00105BAD File Offset: 0x00103DAD
		public override TIGameState target()
		{
			return this.assemblyLocation;
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x00105BB5 File Offset: 0x00103DB5
		public override TIGameState location()
		{
			return this.assemblyLocation;
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x00105BBD File Offset: 0x00103DBD
		public override TIGameState goalProduct()
		{
			return base.assignedFleet;
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x00105BC5 File Offset: 0x00103DC5
		public override bool ValidNewGoal()
		{
			return this.assemblyLocation != null;
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x00105BD3 File Offset: 0x00103DD3
		public override bool InProgress()
		{
			return TIGameState.Valid(base.assignedFleet);
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x00105BE0 File Offset: 0x00103DE0
		public override bool ShouldDiscardGoal()
		{
			return base.importance == 0 || (!TIGameState.Valid(this.assemblyLocation) && !TIGameState.Valid(this.assemblyPermaLocation));
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x00105C09 File Offset: 0x00103E09
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x00105C0C File Offset: 0x00103E0C
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_AssembleFleet.fleetOps;
			}
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x00105C13 File Offset: 0x00103E13
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x00105C16 File Offset: 0x00103E16
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.NoRole;
		}

		// Token: 0x06003033 RID: 12339 RVA: 0x00105C19 File Offset: 0x00103E19
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x06003034 RID: 12340 RVA: 0x00105C20 File Offset: 0x00103E20
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06003035 RID: 12341 RVA: 0x00105C23 File Offset: 0x00103E23
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return new List<GoalType>();
			}
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x00105C2A File Offset: 0x00103E2A
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return FactionGoal_AssembleFleet.preferredShipRoles;
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x00105C31 File Offset: 0x00103E31
		public override void ChangeTarget(TIGameState newTarget)
		{
			if (newTarget != null)
			{
				this.AssignFleet(newTarget.ref_fleet);
				return;
			}
			this.AssignFleet(null);
		}

		// Token: 0x06003038 RID: 12344 RVA: 0x00105C50 File Offset: 0x00103E50
		public override float ComputeDesiredFleetCombatValue()
		{
			float num = Mathf.Max(base.ComputeDesiredFleetCombatValue(), this.faction.fleets.Sum<TISpaceFleetState>((TISpaceFleetState x) => x.SpaceCombatValue()) * 0.33f);
			if (this.maxStrength > 0f)
			{
				num = Mathf.Min(num, this.maxStrength);
			}
			return num;
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x00105CB9 File Offset: 0x00103EB9
		public override void DailyGoalMaintenance()
		{
			if (!TIGameState.Valid(this.assemblyLocation))
			{
				this.assemblyLocation = this.assemblyPermaLocation;
			}
		}

		// Token: 0x040021ED RID: 8685
		public static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList);

		// Token: 0x040021EE RID: 8686
		private static readonly Dictionary<ShipRole, float> preferredShipRoles = new Dictionary<ShipRole, float>
		{
			{
				ShipRole.LS_Penetrator,
				1f
			},
			{
				ShipRole.LM_Interdictor,
				1f
			},
			{
				ShipRole.LL_Intruder,
				1f
			},
			{
				ShipRole.LM_Protector,
				1f
			},
			{
				ShipRole.MS_Strike,
				1f
			},
			{
				ShipRole.MM_SpaceSuperiority,
				1f
			},
			{
				ShipRole.ML_Standoff,
				1f
			}
		};
	}
}
