using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000743 RID: 1859
	public class FactionGoal_DefendWithFleet : FactionGoal_Fleet
	{
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06002F94 RID: 12180 RVA: 0x00103077 File Offset: 0x00101277
		// (set) Token: 0x06002F95 RID: 12181 RVA: 0x0010307F File Offset: 0x0010127F
		public TIGameState defendTarget { get; protected set; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06002F96 RID: 12182 RVA: 0x00103088 File Offset: 0x00101288
		// (set) Token: 0x06002F97 RID: 12183 RVA: 0x00103090 File Offset: 0x00101290
		public string forceHullTemplateName { get; protected set; }

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06002F98 RID: 12184 RVA: 0x00103099 File Offset: 0x00101299
		// (set) Token: 0x06002F99 RID: 12185 RVA: 0x001030A1 File Offset: 0x001012A1
		public int EarmarkedFleetMC { get; set; }

		// Token: 0x06002F9A RID: 12186 RVA: 0x001030AA File Offset: 0x001012AA
		public FactionGoal_DefendWithFleet()
		{
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x001030B2 File Offset: 0x001012B2
		public FactionGoal_DefendWithFleet(TIFactionState faction, int importance, TIGameState defendTarget, string forceHullTemplateName = "")
		{
			this.faction = faction;
			base.SetImportance(importance);
			this.defendTarget = defendTarget;
			this.forceHullTemplateName = forceHullTemplateName;
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x001030D7 File Offset: 0x001012D7
		public static FactionGoal_DefendWithFleet CreateGoal(FactionGoal_DefendWithFleet p)
		{
			FactionGoal_DefendWithFleet factionGoal_DefendWithFleet = GameStateManager.CreateNewGameState<FactionGoal_DefendWithFleet>();
			factionGoal_DefendWithFleet.defendTarget = p.defendTarget;
			factionGoal_DefendWithFleet.forceHullTemplateName = p.forceHullTemplateName;
			return factionGoal_DefendWithFleet;
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x001030F6 File Offset: 0x001012F6
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_DefendWithFleet>(base.ID, false);
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x00103105 File Offset: 0x00101305
		public override GoalType GetGoalType()
		{
			return GoalType.DefendWithFleet;
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x00103109 File Offset: 0x00101309
		public override TIGameState actor()
		{
			return base.assignedFleet;
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x00103111 File Offset: 0x00101311
		public override TIGameState target()
		{
			return this.defendTarget;
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x00103119 File Offset: 0x00101319
		public override TIGameState location()
		{
			return this.defendTarget;
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x00103121 File Offset: 0x00101321
		public override TIGameState goalProduct()
		{
			return base.assignedFleet;
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x00103129 File Offset: 0x00101329
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x0010312C File Offset: 0x0010132C
		public override bool ValidNewGoal()
		{
			return TIGameState.Valid(this.defendTarget) && this.faction.CanExplore(this.defendTarget.ref_spaceObject);
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x00103153 File Offset: 0x00101353
		public override bool InProgress()
		{
			return base.assignedFleet != null;
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x00103164 File Offset: 0x00101364
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || !TIGameState.Valid(this.defendTarget) || this.defendTarget.archived || (this.defendTarget.ref_faction != null && this.defendTarget.ref_faction != this.faction && !this.faction.permanentAlly(this.defendTarget.ref_faction)) || (this.defendTarget.isSpaceBodyState && this.defendTarget.ref_spaceBody.habSites.None<TIHabSiteState>((TIHabSiteState x) => x.hasPlannedOrOperatingBase && x.hab.faction == this.faction));
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x0010320F File Offset: 0x0010140F
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x00103212 File Offset: 0x00101412
		public override bool SpaceCombatGoal()
		{
			return true;
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x00103215 File Offset: 0x00101415
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_DefendWithFleet.fleetOps;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x0010321C File Offset: 0x0010141C
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_DefendWithFleet.incompatibleFleetGoals;
			}
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x00103223 File Offset: 0x00101423
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.NoRole;
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x00103226 File Offset: 0x00101426
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return FactionGoal_DefendWithFleet.preferredRoles;
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x00103230 File Offset: 0x00101430
		public bool IsPrimarySystemDefender
		{
			get
			{
				TIHabState primaryHab = this.faction.primaryHab;
				if (((primaryHab != null) ? primaryHab.ref_system : null) != null)
				{
					TIGameState tigameState = this.target();
					return ((tigameState != null) ? tigameState.ref_system : null) == this.faction.primaryHab.ref_system;
				}
				return false;
			}
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x00103285 File Offset: 0x00101485
		public override void ChangeTarget(TIGameState newTarget)
		{
			this.defendTarget = newTarget;
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x0010328E File Offset: 0x0010148E
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x00103294 File Offset: 0x00101494
		public override float ComputeDesiredFleetCombatValue()
		{
			FactionGoal_DefendWithFleet.<>c__DisplayClass41_0 CS$<>8__locals1 = new FactionGoal_DefendWithFleet.<>c__DisplayClass41_0();
			CS$<>8__locals1.<>4__this = this;
			float num = base.ComputeDesiredFleetCombatValue();
			TIGameState tigameState = this.target();
			TISpaceObjectState getSunOrbitingRelatedObject = tigameState.ref_spaceObject.GetSunOrbitingRelatedObject;
			TIHabState ref_hab = tigameState.ref_hab;
			CS$<>8__locals1.systemFleetStrengths = AIEvaluators.SystemFleetStrengths;
			CS$<>8__locals1.GetPerceivedSystemFleetStrength = delegate(TISpaceObjectState system, TIFactionState otherFaction)
			{
				Dictionary<TIFactionState, float> dictionary;
				float num16;
				if (CS$<>8__locals1.systemFleetStrengths.TryGetValue(system, out dictionary) && dictionary.TryGetValue(otherFaction, out num16))
				{
					return num16 * CS$<>8__locals1.<>4__this.faction.GetPerceivedEnemyFleetStrengthFactor(otherFaction);
				}
				return 0f;
			};
			float num2 = AIEvaluators.GetAttackableFactions(this.faction).Max<TIFactionState>(delegate(TIFactionState enemy)
			{
				FactionGoal_DefendWithFleet.<>c__DisplayClass41_1 CS$<>8__locals3 = new FactionGoal_DefendWithFleet.<>c__DisplayClass41_1();
				CS$<>8__locals3.CS$<>8__locals1 = CS$<>8__locals1;
				CS$<>8__locals3.enemy = enemy;
				float num17 = 0f;
				if (CS$<>8__locals1.systemFleetStrengths.Count > 0)
				{
					num17 = CS$<>8__locals1.systemFleetStrengths.Keys.Max<TISpaceObjectState>(new Func<TISpaceObjectState, float>(CS$<>8__locals3.<ComputeDesiredFleetCombatValue>g__selector|4)) * CS$<>8__locals1.<>4__this.faction.AI_ModifiedRiskAversion();
				}
				return AIEvaluators.GetRequiredDefenseStrength(CS$<>8__locals1.<>4__this.faction, CS$<>8__locals3.enemy, num17, null);
			});
			float num3 = this.faction.fleets.Sum<TISpaceFleetState>((TISpaceFleetState x) => x.SpaceCombatValue());
			float num4 = 0.15f / (float)(this.faction.stations.Count + (from x in this.faction.bases
				group x by x.ref_spaceBody).Count<IGrouping<TISpaceBodyState, TIHabState>>());
			float num5 = 0f;
			float num6 = 1f;
			if (this.faction.IsAlienFaction)
			{
				IEnumerable<TIFactionState> enumerable = from x in AIEvaluators.GetAttackableFactions(this.faction)
					where !x.isAlienAppeaser
					select x;
				TIFactionState strongestHumanFaction = AIEvaluators.GetStrongestHumanFaction((TIFactionState x) => !CS$<>8__locals1.<>4__this.faction.permanentAlly(x) && !x.isAlienAppeaser);
				TIHabState mainBaseInSystem = this.faction.GetMainBaseInSystem(this.faction.GetInnermostColonizedPlanet());
				float encroachingAU = (float)GameStateManager.Jupiter().semiMajorAxis_AU;
				if (mainBaseInSystem != null)
				{
					encroachingAU = (float)mainBaseInSystem.ref_system.semiMajorAxis_AU;
				}
				Func<TIHabState, bool> <>9__12;
				List<TIFactionState> list = enumerable.Where<TIFactionState>(delegate(TIFactionState x)
				{
					IEnumerable<TIHabState> habs = x.habs;
					Func<TIHabState, bool> func;
					if ((func = <>9__12) == null)
					{
						func = (<>9__12 = (TIHabState y) => y.ref_system.semiMajorAxis_AU >= (double)encroachingAU);
					}
					return habs.Any<TIHabState>(func);
				}).ToList<TIFactionState>();
				float num7 = ((list.Count > 0) ? 0.5f : 0f);
				if (list.Contains(strongestHumanFaction))
				{
					num7 = 1f;
				}
				float num8 = AIEvaluators.FactionsGoToWarProgress(this.faction, strongestHumanFaction);
				if (this.faction.enemyWarFactions.Count >= 3)
				{
					num8 = 1f;
				}
				float num9 = (float)(this.faction.enemyTotalWarFactions.Contains(strongestHumanFaction) ? 1 : 0);
				if (this.faction.enemyTotalWarFactions.Count >= 3)
				{
					num9 = 1f;
				}
				float num10 = Mathf.Clamp(strongestHumanFaction.fleets.Sum<TISpaceFleetState>((TISpaceFleetState x) => x.SpaceCombatValue()) * this.faction.GetPerceivedEnemyFleetStrengthFactor(strongestHumanFaction) / num3, 0f, 1.5f);
				List<TIFactionState> list2 = (from x in enumerable
					where CS$<>8__locals1.<>4__this.faction.GetHighestIntel(x) >= TemplateManager.global.intelToSeeFactionObjectives
					where x.GetObjectivesByTypeAndStatus(ObjectiveType.Victory, ObjectiveStatus.Unlocked).Count > 0
					select x).ToList<TIFactionState>();
				float num11 = ((list2.Count > 0) ? 0.25f : 0f);
				if (list2.Where<TIFactionState>((TIFactionState x) => x.antiAlien).Count<TIFactionState>() > 0)
				{
					num11 = 0.5f;
				}
				if (strongestHumanFaction.antiAlien && list2.Contains(strongestHumanFaction))
				{
					num11 = 1f;
				}
				if (tigameState == this.faction.primaryHab.ref_spaceBody)
				{
					num4 = (0.09f + Mathf.Max(num10 * 0.15f, num7 * 0.05f + num8 * 0.05f + num9 * 0.05f)) * (1f + num11 * 0.5f);
					num5 = 0.2f + Mathf.Max(num8 * 0.05f + num9 * 0.05f, num11 * 0.2f);
					num6 = Mathf.Clamp(0.5f + num7 * 0.25f + num8 * 0.25f + num11 * 0.5f + num10 * 0.5f, 0f, 1f);
				}
				else if (getSunOrbitingRelatedObject == ((mainBaseInSystem != null) ? mainBaseInSystem.ref_system : null))
				{
					num4 = (0.17f + Mathf.Max(num10 * 0.08f, num7 * 0.025f + num8 * 0.025f + num9 * 0.03f)) * (1f - num11 * 0.15f);
					num5 = 0.4f;
				}
				else
				{
					num4 *= 1f - num11 * 0.6f;
					if (ref_hab != null && ref_hab.IsStation)
					{
						num4 *= (float)ref_hab.tier / 3f / 2f;
					}
				}
			}
			else if (ref_hab != null && ref_hab == this.faction.primaryHab)
			{
				num4 = 0.3f;
				num5 = 0.2f;
			}
			num2 *= num6;
			float num12 = num3 * num4;
			if (num2 > num12)
			{
				num2 = Mathf.Lerp(num12, num2, num5);
			}
			num = Mathf.Max(num, num2);
			foreach (TIFactionState tifactionState in AIEvaluators.GetAttackableFactions(this.faction))
			{
				float num13 = 0f;
				if (CS$<>8__locals1.systemFleetStrengths.ContainsKey(getSunOrbitingRelatedObject) && CS$<>8__locals1.systemFleetStrengths[getSunOrbitingRelatedObject].ContainsKey(tifactionState))
				{
					num13 = CS$<>8__locals1.systemFleetStrengths[getSunOrbitingRelatedObject][tifactionState] * this.faction.GetPerceivedEnemyFleetStrengthFactor(tifactionState);
				}
				if (AIEvaluators.IsDefenseFeasible(this.faction, tigameState, num13))
				{
					float requiredDefenseStrength = AIEvaluators.GetRequiredDefenseStrength(this.faction, tifactionState, num13, ref_hab);
					num = Mathf.Max(num, requiredDefenseStrength);
				}
			}
			if (AIEvaluators.ShouldSystemBeInDefenseMode(this.faction, this.target().ref_system))
			{
				if (this.IsPrimarySystemDefender)
				{
					num *= 1.5f;
				}
				else if (this.target() is TISpaceBodyState)
				{
					num *= 1.25f;
				}
			}
			if (ref_hab != null)
			{
				num -= ref_hab.SpaceCombatValue();
			}
			if (!this.faction.IsAlienFaction)
			{
				num *= 0.6f;
			}
			float num14 = this.faction.GetTypicalShipSpaceCombatValue() / this.faction.GetTypicalShipMissionControlConsumption();
			float num15 = (float)this.EarmarkedFleetMC * num14;
			this.desiredFleetCombatValue_sansEarmarked = Mathf.Max(TemplateManager.global.minimumFleetStrength, num);
			float strengthNeededToDealWithCampers = this.GetStrengthNeededToDealWithCampers();
			return Mathf.Max(new float[] { this.desiredFleetCombatValue_sansEarmarked, num15, strengthNeededToDealWithCampers });
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x00103908 File Offset: 0x00101B08
		public IEnumerable<TISpaceFleetState> GetCampers()
		{
			TIGameState tigameState = this.target();
			TIHabState tihabState = ((tigameState != null) ? tigameState.ref_hab : null);
			if (tihabState == null)
			{
				return Enumerable.Empty<TISpaceFleetState>();
			}
			return from x in tihabState.dockedFleets
				where x.faction != null
				where !this.faction.permanentAlly(x.faction)
				select x;
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x00103974 File Offset: 0x00101B74
		public float GetStrengthNeededToDealWithCampers()
		{
			TIGameState tigameState = this.target();
			if (((tigameState != null) ? tigameState.ref_hab : null) == null)
			{
				return 0f;
			}
			return this.GetCampers().Sum<TISpaceFleetState>((TISpaceFleetState x) => this.faction.GetPerceivedEnemyFleetStrength(x)) * AIEvaluators.GetAdjustedFleetSuperiorityFactor(this.faction);
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x001039C4 File Offset: 0x00101BC4
		public override float GetForcePursueFleetCombatValue(TISpaceFleetState enemyFleet, TIHabState hab)
		{
			if (hab != null)
			{
				TIGameState tigameState = this.target();
				if (hab == ((tigameState != null) ? tigameState.ref_hab : null))
				{
					return this.GetStrengthNeededToDealWithCampers();
				}
			}
			return base.GetForcePursueFleetCombatValue(enemyFleet, hab);
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x001039F8 File Offset: 0x00101BF8
		public override float GetMaximumFleetCombatValueRatio()
		{
			TIGameState tigameState = this.target();
			bool? flag;
			if (tigameState == null)
			{
				flag = null;
			}
			else
			{
				TISpaceBodyState ref_system = tigameState.ref_system;
				flag = ((ref_system != null) ? new bool?(ref_system.isEarth) : null);
			}
			bool? flag2 = flag;
			if (flag2.GetValueOrDefault())
			{
				return 1f;
			}
			if (this.faction.ShouldIncreaseStaticFleetFraction())
			{
				return float.PositiveInfinity;
			}
			if (!AIEvaluators.ShouldSystemBeInDefenseMode(this.faction, this.target().ref_system))
			{
				return 1f;
			}
			if (this.IsPrimarySystemDefender)
			{
				return 4f;
			}
			return 2f;
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x00103A8C File Offset: 0x00101C8C
		public override bool ReadyForTransferToTarget(TISpaceFleetState fleet)
		{
			if (base.ReadyForTransferToTarget(fleet))
			{
				return true;
			}
			if (fleet.ref_system != null)
			{
				TIGameState ref_system = fleet.ref_system;
				TIGameState tigameState = this.target();
				if (ref_system == ((tigameState != null) ? tigameState.ref_system : null))
				{
					return fleet.SpaceCombatValue() >= this.GetStrengthNeededToDealWithCampers();
				}
			}
			float num = base.desiredFleetCombatValue;
			if (this.desiredFleetCombatValue_sansEarmarked > 0f)
			{
				num = Mathf.Min(num, this.desiredFleetCombatValue_sansEarmarked);
			}
			return fleet.SpaceCombatValue() >= num;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x00103B10 File Offset: 0x00101D10
		public override bool LeaveMyFleetAlone()
		{
			return this.EarmarkedFleetMC > 0;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x00103B1B File Offset: 0x00101D1B
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x00103B22 File Offset: 0x00101D22
		public override TIShipHullTemplate desiredFlagshipHull
		{
			get
			{
				return TemplateManager.Find<TIShipHullTemplate>(this.forceHullTemplateName, false);
			}
		}

		// Token: 0x040021D7 RID: 8663
		private static readonly List<GoalType> incompatibleFleetGoals = new List<GoalType>
		{
			GoalType.AttackWithFleet,
			GoalType.CaptureHab,
			GoalType.TransportCouncilorsViaFleet
		};

		// Token: 0x040021D8 RID: 8664
		public static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList)
		{
			typeof(BombardOperation_High),
			typeof(BombardOperation_Med),
			typeof(BombardOperation_Low),
			typeof(DestroyHabOperation),
			typeof(AssaultHabOperation)
		};

		// Token: 0x040021D9 RID: 8665
		private static readonly Dictionary<ShipRole, float> preferredRoles = new Dictionary<ShipRole, float>
		{
			{
				ShipRole.ML_Standoff,
				0.5f
			},
			{
				ShipRole.MM_SpaceSuperiority,
				0.5f
			},
			{
				ShipRole.MS_Strike,
				0.5f
			},
			{
				ShipRole.SL_Defender,
				1f
			},
			{
				ShipRole.SM_Patrol,
				1f
			},
			{
				ShipRole.SS_Interceptor,
				1f
			},
			{
				ShipRole.LM_Protector,
				0.75f
			}
		};

		// Token: 0x040021DA RID: 8666
		private float desiredFleetCombatValue_sansEarmarked;
	}
}
