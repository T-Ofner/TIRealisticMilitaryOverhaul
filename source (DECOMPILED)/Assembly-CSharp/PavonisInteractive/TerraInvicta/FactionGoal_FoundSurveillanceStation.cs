using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000738 RID: 1848
	public class FactionGoal_FoundSurveillanceStation : FactionGoal_FoundStation
	{
		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06002F0E RID: 12046 RVA: 0x00101705 File Offset: 0x000FF905
		// (set) Token: 0x06002F0F RID: 12047 RVA: 0x0010170D File Offset: 0x000FF90D
		public int tier { get; protected set; }

		// Token: 0x06002F10 RID: 12048 RVA: 0x00101716 File Offset: 0x000FF916
		public FactionGoal_FoundSurveillanceStation()
		{
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x00101720 File Offset: 0x000FF920
		public FactionGoal_FoundSurveillanceStation(TIFactionState faction, int importance, TIOrbitState orbit, GoalType defendGoal, int tier)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.orbit = orbit;
			this.subsequentGoals = new List<GoalType>();
			if (defendGoal == GoalType.DefendWithFleet)
			{
				this.subsequentGoals.Add(defendGoal);
			}
			this.tier = tier;
			this.requiredModuleNames = new List<string> { TemplateManager.IterateByClass<TIHabModuleTemplate>(true).First<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.SpecialRules.Contains(HabModuleSpecialRule.AlienSurveillance) && x.specialRulesValue == (float)tier).dataName };
			base.setAsPrimaryHab = false;
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x001017B4 File Offset: 0x000FF9B4
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			if (!base.IsDuplicate(testGoal, testTarget))
			{
				return false;
			}
			FactionGoal_FoundSurveillanceStation factionGoal_FoundSurveillanceStation = testGoal as FactionGoal_FoundSurveillanceStation;
			int? num = ((factionGoal_FoundSurveillanceStation != null) ? new int?(factionGoal_FoundSurveillanceStation.tier) : null);
			int tier = this.tier;
			return (num.GetValueOrDefault() == tier) & (num != null);
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x00101806 File Offset: 0x000FFA06
		public override bool ShouldDiscardGoal()
		{
			return base.ShouldDiscardGoal();
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x00101813 File Offset: 0x000FFA13
		public static FactionGoal_FoundSurveillanceStation CreateGoal(FactionGoal_FoundSurveillanceStation p)
		{
			FactionGoal_FoundSurveillanceStation factionGoal_FoundSurveillanceStation = GameStateManager.CreateNewGameState<FactionGoal_FoundSurveillanceStation>();
			factionGoal_FoundSurveillanceStation.orbit = p.orbit;
			factionGoal_FoundSurveillanceStation.tier = p.tier;
			factionGoal_FoundSurveillanceStation.subsequentGoals = p.subsequentGoals;
			factionGoal_FoundSurveillanceStation.requiredModuleNames = new List<string>(p.requiredModuleNames);
			return factionGoal_FoundSurveillanceStation;
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x00101850 File Offset: 0x000FFA50
		public static List<TIOrbitState> candidateOrbits(int tier)
		{
			List<TIOrbitState> list = GameStateManager.Earth().OrbitsInSystem.ToList<TIOrbitState>();
			list.AddRange(from x in GameStateManager.Earth().lagrangePoints.Where<TILagrangePointState>((TILagrangePointState x) => x.template.lagrangeValue != LagrangeValue.L2).SelectMany<TILagrangePointState, TIOrbitState>((TILagrangePointState x) => x.orbits)
				where x.NewStationAllowed(tier, null)
				select x);
			return list;
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x001018E2 File Offset: 0x000FFAE2
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_FoundSurveillanceStation>(base.ID, false);
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x001018F1 File Offset: 0x000FFAF1
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06002F18 RID: 12056 RVA: 0x001018F4 File Offset: 0x000FFAF4
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_FoundSurveillanceStation.fleetOps;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06002F19 RID: 12057 RVA: 0x001018FB File Offset: 0x000FFAFB
		public override List<Type> spaceOperations
		{
			get
			{
				return FactionGoal_FoundSurveillanceStation.spaceOps;
			}
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x00101902 File Offset: 0x000FFB02
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.InnerSystemColonyShip;
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x00101905 File Offset: 0x000FFB05
		public override GoalType GetGoalType()
		{
			return GoalType.FoundSurveillanceStation;
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x0010190C File Offset: 0x000FFB0C
		public override float ComputeDesiredFleetCombatValue()
		{
			TISpaceFleetState assignedFleet = base.assignedFleet;
			float num;
			if (assignedFleet == null)
			{
				num = 1f;
			}
			else
			{
				num = assignedFleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.role == this.GetPrimaryShipRole()).Sum<TISpaceShipState>((TISpaceShipState x) => x.SpaceCombatValue(false, 0f));
			}
			return num + 1f + FactionGoal_Fleet.ComputeBaselineFleetCombatValue(this.faction, this.target()) * (0.25f + (0.25f + (float)this.tier));
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x00101990 File Offset: 0x000FFB90
		public override IEnumerable<TIOrbitState> GetAlternativeOrbits()
		{
			return FactionGoal_FoundSurveillanceStation.candidateOrbits(this.tier);
		}

		// Token: 0x040021C5 RID: 8645
		private static readonly List<Type> spaceOps = new List<Type>
		{
			typeof(FoundAlienSurveillancePlatform),
			typeof(FoundAlienSurveillanceOrbital),
			typeof(FoundAlienSurveillanceRing)
		};

		// Token: 0x040021C6 RID: 8646
		public new static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList)
		{
			typeof(FoundAlienSurveillancePlatform),
			typeof(FoundAlienSurveillanceOrbital),
			typeof(FoundAlienSurveillanceRing)
		};
	}
}
