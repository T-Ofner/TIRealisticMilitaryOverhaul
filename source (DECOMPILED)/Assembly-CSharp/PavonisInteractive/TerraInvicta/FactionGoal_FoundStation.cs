using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000735 RID: 1845
	public class FactionGoal_FoundStation : FactionGoal_FoundHab
	{
		// Token: 0x06002EEC RID: 12012 RVA: 0x00100EBE File Offset: 0x000FF0BE
		public FactionGoal_FoundStation()
		{
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x00100EC8 File Offset: 0x000FF0C8
		public FactionGoal_FoundStation(TIFactionState faction, int importance, TIOrbitState orbit, GoalType buildStationGoal, List<TIHabModuleTemplate> requiredModules, GoalType defendGoal)
		{
			this.faction = faction;
			base.SetImportance(importance);
			this.orbit = orbit;
			List<string> list;
			if (requiredModules == null)
			{
				list = null;
			}
			else
			{
				list = requiredModules.Select<TIHabModuleTemplate, string>((TIHabModuleTemplate x) => x.dataName).ToList<string>();
			}
			this.requiredModuleNames = list ?? new List<string>();
			this.subsequentGoals = new List<GoalType> { buildStationGoal, defendGoal };
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x00100F4C File Offset: 0x000FF14C
		public static FactionGoal_FoundStation CreateGoal(FactionGoal_FoundStation p)
		{
			FactionGoal_FoundStation factionGoal_FoundStation = GameStateManager.CreateNewGameState<FactionGoal_FoundStation>();
			factionGoal_FoundStation.orbit = p.orbit;
			factionGoal_FoundStation.requiredModuleNames = new List<string>(p.requiredModuleNames);
			return factionGoal_FoundStation;
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06002EEF RID: 12015 RVA: 0x00100F70 File Offset: 0x000FF170
		// (set) Token: 0x06002EF0 RID: 12016 RVA: 0x00100F78 File Offset: 0x000FF178
		public TIOrbitState orbit { get; protected set; }

		// Token: 0x06002EF1 RID: 12017 RVA: 0x00100F81 File Offset: 0x000FF181
		public override TIGameState target()
		{
			return this.orbit;
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x00100F89 File Offset: 0x000FF189
		public override TIGameState location()
		{
			return this.orbit;
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x00100F91 File Offset: 0x000FF191
		public override bool ValidNewGoal()
		{
			return this.faction.EligibleforColonization(this.orbit);
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x00100FA4 File Offset: 0x000FF1A4
		public override bool GoalFulfilled()
		{
			return this.goalProduct() != null;
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x00100FB2 File Offset: 0x000FF1B2
		public override bool ShouldDiscardGoal()
		{
			return base.ShouldDiscardGoal() || !this.faction.EligibleforColonization(this.orbit);
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06002EF6 RID: 12022 RVA: 0x00100FD2 File Offset: 0x000FF1D2
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_FoundStation.fleetOps;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002EF7 RID: 12023 RVA: 0x00100FD9 File Offset: 0x000FF1D9
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x00100FDC File Offset: 0x000FF1DC
		public override void ChangeTarget(TIGameState newTarget)
		{
			this.orbit = ((newTarget != null) ? newTarget.ref_orbit : null);
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x00100FF0 File Offset: 0x000FF1F0
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			int num = Mathf.Min(base.importance, 18);
			List<TIFactionGoalState> list = new List<TIFactionGoalState>();
			foreach (GoalType goalType in this.subsequentGoals)
			{
				TIGameState tigameState = this.goalProduct();
				if (((tigameState != null) ? tigameState.ref_hab : null) != null)
				{
					switch (goalType)
					{
					case GoalType.BuildFullStation:
						list.Add(new FactionGoal_BuildFullStation(this.faction, num, this.goalProduct().ref_hab));
						break;
					case GoalType.BuildFullBase:
					case GoalType.BuildMiningBase:
						break;
					case GoalType.BuildRefuellingStation:
						list.Add(new FactionGoal_BuildRefuellingStation(this.faction, num, this.goalProduct().ref_hab));
						break;
					case GoalType.BuildSpecialtyStation:
						list.Add(new FactionGoal_BuildSpecialtyStation(this.faction, num, this.goalProduct().ref_hab, base.specialModules, base.setAsPrimaryHab, this.objective));
						break;
					default:
						if (goalType == GoalType.DefendWithFleet)
						{
							list.Add(new FactionGoal_DefendWithFleet(this.faction, num, this.goalProduct().ref_hab, ""));
						}
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x0010112C File Offset: 0x000FF32C
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_FoundStation>(base.ID, false);
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x0010113B File Offset: 0x000FF33B
		public override GoalType GetGoalType()
		{
			return GoalType.FoundStation;
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002EFC RID: 12028 RVA: 0x0010113F File Offset: 0x000FF33F
		public override List<Type> spaceOperations
		{
			get
			{
				return FactionGoal_FoundStation.spaceOps;
			}
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x00101148 File Offset: 0x000FF348
		public virtual IEnumerable<TIOrbitState> GetAlternativeOrbits()
		{
			TIOrbitState orbit = this.orbit;
			if (((orbit != null) ? orbit.ref_system : null) == null || this.orbit.ref_system == GameStateManager.Sol())
			{
				return Enumerable.Empty<TIOrbitState>();
			}
			return this.orbit.ref_system.OrbitsInSystem;
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x0010119C File Offset: 0x000FF39C
		public override void DailyGoalMaintenance()
		{
			FactionGoal_FoundStation.<>c__DisplayClass25_0 CS$<>8__locals1 = new FactionGoal_FoundStation.<>c__DisplayClass25_0();
			CS$<>8__locals1.<>4__this = this;
			base.DailyGoalMaintenance();
			List<TIHabModuleTemplate> list = base.RequiredModules();
			FactionGoal_FoundStation.<>c__DisplayClass25_0 CS$<>8__locals2 = CS$<>8__locals1;
			int num;
			if (list.Count <= 0)
			{
				num = 0;
			}
			else
			{
				num = list.Max<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.tier);
			}
			CS$<>8__locals2.maxTier = num;
			if (!this.orbit.NewStationAllowed(CS$<>8__locals1.maxTier, null))
			{
				IEnumerable<TIOrbitState> enumerable = from x in this.GetAlternativeOrbits()
					where x.NewStationAllowed(CS$<>8__locals1.maxTier, null)
					select x;
				if (this.faction.IsActiveHumanFaction)
				{
					if (this.orbit.isEarthLEO)
					{
						enumerable = enumerable.Where<TIOrbitState>((TIOrbitState x) => x.isEarthLEO);
					}
					else if (!this.orbit.irradiated)
					{
						enumerable = enumerable.Where<TIOrbitState>((TIOrbitState x) => !x.IsIrradiated());
					}
				}
				if (enumerable.Any<TIOrbitState>())
				{
					this.ChangeTarget(enumerable.MinBy<TIOrbitState, double>((TIOrbitState x) => Mathd.Abs(CS$<>8__locals1.<>4__this.orbit.semiMajorAxis_km - x.semiMajorAxis_km)));
					return;
				}
				if (this.orbit.stationsInOrbit.Any<TIHabState>((TIHabState x) => CS$<>8__locals1.<>4__this.faction.AI_AtWarWithFaction(x.faction)))
				{
					IEnumerable<TIHabState> enumerable2 = this.orbit.stationsInOrbit.Where<TIHabState>((TIHabState x) => CS$<>8__locals1.<>4__this.faction.AI_AtWarWithFaction(x.faction) && CS$<>8__locals1.<>4__this.faction.GoalsWithTarget(x, new List<GoalType>
					{
						GoalType.AttackWithFleet,
						GoalType.CaptureHab
					}, true).Count == 0);
					if (enumerable2.Any<TIHabState>())
					{
						if (this.faction.IsActiveHumanFaction)
						{
							if (this.faction.fleets.Any<TISpaceFleetState>((TISpaceFleetState x) => x.AssaultCombatValue(false) > 0f))
							{
								TIHabState tihabState = enumerable2.MinBy<TIHabState, float>((TIHabState x) => x.AssaultCombatValue(true));
								GoalType goalType = GoalType.None;
								if (this.subsequentGoals.Count > 0)
								{
									if (this.subsequentGoals.Any<GoalType>((GoalType x) => TIFactionGoalState.BuildHabGoals.Contains(x)))
									{
										goalType = this.subsequentGoals.First<GoalType>((GoalType x) => TIFactionGoalState.BuildHabGoals.Contains(x));
									}
								}
								this.faction.AddGoal(new FactionGoal_CaptureHab(this.faction, base.importance, tihabState, goalType), HandleDuplicateGoalRule.ResetImportanceIfHigher, null);
								base.SetImportance(0);
								return;
							}
						}
						TIHabState tihabState2 = enumerable2.MinBy<TIHabState, float>((TIHabState x) => x.SpaceCombatValue());
						int num2 = Mathf.Min(base.importance, 18);
						this.faction.AddGoal(new FactionGoal_AttackWithFleet(this.faction, num2, tihabState2, true, null, false), HandleDuplicateGoalRule.ResetImportanceIfHigher, null);
						return;
					}
				}
				else
				{
					base.SetImportance(0);
				}
			}
		}

		// Token: 0x040021C0 RID: 8640
		public static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList)
		{
			typeof(FoundFusionPlatformOperation),
			typeof(FoundFissionPlatformOperation),
			typeof(FoundSolarPlatformOperation)
		};

		// Token: 0x040021C1 RID: 8641
		private static readonly List<Type> spaceOps = new List<Type>
		{
			typeof(FoundPlatformOperation),
			typeof(FoundOrbitalOperation),
			typeof(FoundRingOperation)
		};
	}
}
