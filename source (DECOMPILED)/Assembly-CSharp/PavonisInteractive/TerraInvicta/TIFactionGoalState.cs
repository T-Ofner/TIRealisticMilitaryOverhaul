using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Tasks;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200071F RID: 1823
	public abstract class TIFactionGoalState : TIGameState
	{
		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06002D07 RID: 11527 RVA: 0x000F81B0 File Offset: 0x000F63B0
		public float Age_days
		{
			get
			{
				return (float)(TITimeState.Now() - this.assignedDate).TotalDays;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06002D08 RID: 11528 RVA: 0x000F81D6 File Offset: 0x000F63D6
		public float Age_months
		{
			get
			{
				return this.Age_days / 30.436874f;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x000F81E4 File Offset: 0x000F63E4
		public float Age_years
		{
			get
			{
				return this.Age_days / 365.2422f;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002D0A RID: 11530 RVA: 0x000F81F2 File Offset: 0x000F63F2
		// (set) Token: 0x06002D0B RID: 11531 RVA: 0x000F8214 File Offset: 0x000F6414
		public virtual TIObjectiveTemplate objective
		{
			get
			{
				if (this._objective == null)
				{
					this._objective = TemplateManager.Find<TIObjectiveTemplate>(this.objectiveTemplateName, false);
				}
				return this._objective;
			}
			set
			{
				this._objective = value;
				if (this._objective != null)
				{
					this.objectiveTemplateName = this._objective.dataName;
				}
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002D0C RID: 11532 RVA: 0x000F8236 File Offset: 0x000F6436
		public bool objectiveGoal
		{
			get
			{
				return this.objective != null;
			}
		}

		// Token: 0x06002D0D RID: 11533
		public abstract GoalType GetGoalType();

		// Token: 0x06002D0E RID: 11534
		public abstract void RemoveState();

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06002D0F RID: 11535 RVA: 0x000F8241 File Offset: 0x000F6441
		// (set) Token: 0x06002D10 RID: 11536 RVA: 0x000F8249 File Offset: 0x000F6449
		public int importance { get; private set; }

		// Token: 0x06002D11 RID: 11537
		public abstract TIGameState actor();

		// Token: 0x06002D12 RID: 11538
		public abstract TIGameState target();

		// Token: 0x06002D13 RID: 11539
		public abstract TIGameState location();

		// Token: 0x06002D14 RID: 11540
		public abstract bool ValidNewGoal();

		// Token: 0x06002D15 RID: 11541 RVA: 0x000F8252 File Offset: 0x000F6452
		public virtual bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget = null)
		{
			if (testGoal.GetType() != base.GetType())
			{
				return false;
			}
			if (testTarget == null)
			{
				testTarget = testGoal.target();
			}
			return this.target() == testTarget;
		}

		// Token: 0x06002D16 RID: 11542
		public abstract bool InProgress();

		// Token: 0x06002D17 RID: 11543
		public abstract bool ShouldDiscardGoal();

		// Token: 0x06002D18 RID: 11544 RVA: 0x000F8286 File Offset: 0x000F6486
		public virtual bool ShouldPauseGoal()
		{
			return false;
		}

		// Token: 0x06002D19 RID: 11545
		public abstract bool GoalFulfilled();

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002D1A RID: 11546 RVA: 0x000F8289 File Offset: 0x000F6489
		public bool skipGoal
		{
			get
			{
				return this.ShouldDiscardGoal() || this.GoalFulfilled();
			}
		}

		// Token: 0x06002D1B RID: 11547
		public abstract TIGameState goalProduct();

		// Token: 0x06002D1C RID: 11548
		public abstract List<TIFactionGoalState> BuildSubsequentGoals();

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002D1D RID: 11549
		public abstract List<GoalType> incompatibleGoals { get; }

		// Token: 0x06002D1E RID: 11550
		public abstract void ChangeTarget(TIGameState newTarget);

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002D1F RID: 11551 RVA: 0x000F829B File Offset: 0x000F649B
		public virtual bool PoliciesAsFactionActor
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06002D20 RID: 11552 RVA: 0x000F829E File Offset: 0x000F649E
		public virtual List<PolicyType> policiesAsNation { get; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06002D21 RID: 11553 RVA: 0x000F82A6 File Offset: 0x000F64A6
		public virtual List<PolicyType> factionLevelPoliciesAsNation { get; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002D22 RID: 11554 RVA: 0x000F82AE File Offset: 0x000F64AE
		public virtual List<PolicyType> policiesAtTarget { get; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002D23 RID: 11555 RVA: 0x000F82B6 File Offset: 0x000F64B6
		public virtual List<PolicyType> factionLevelPoliciesAtTarget { get; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x000F82BE File Offset: 0x000F64BE
		public virtual Dictionary<string, float> missionPayoffMultipliersAgainstTarget { get; }

		// Token: 0x06002D25 RID: 11557 RVA: 0x000F82C6 File Offset: 0x000F64C6
		public virtual TIDataTemplate SavingForTemplate(TIFactionState faction, out bool alreadyOrdered, out TIHabModuleState shipyard)
		{
			alreadyOrdered = false;
			shipyard = null;
			return null;
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06002D26 RID: 11558 RVA: 0x000F82CF File Offset: 0x000F64CF
		public virtual bool isFleetGoal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x000F82D2 File Offset: 0x000F64D2
		public virtual FactionGoal_Fleet ref_fleetGoal
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x000F82D5 File Offset: 0x000F64D5
		public virtual bool GrantMissionControlIndulgence
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x000F82D8 File Offset: 0x000F64D8
		public TIFactionGoalState()
		{
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x000F82E0 File Offset: 0x000F64E0
		public virtual void OnGoalAssigned()
		{
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x000F82E2 File Offset: 0x000F64E2
		public virtual void DailyGoalMaintenance()
		{
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000F82E4 File Offset: 0x000F64E4
		public virtual void OnGoalRemoved()
		{
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x000F82E6 File Offset: 0x000F64E6
		public virtual void OnGoalDiscarded()
		{
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000F82E8 File Offset: 0x000F64E8
		public virtual void OnGoalComplete()
		{
			this.faction.RemoveGoal(this);
			List<GoalType> list = this.subsequentGoals;
			if (list != null && list.Count > 0)
			{
				IEnumerable<TIFactionGoalState> enumerable = this.BuildSubsequentGoals();
				foreach (TIFactionGoalState tifactionGoalState in (enumerable ?? Enumerable.Empty<TIFactionGoalState>()))
				{
					if (tifactionGoalState != null)
					{
						this.faction.AddGoal(tifactionGoalState, HandleDuplicateGoalRule.ResetImportance, null);
					}
				}
			}
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000F8374 File Offset: 0x000F6574
		public void SetImportance(int importance_)
		{
			int importance = this.importance;
			this.importance = Mathf.Clamp(importance_, 0, 20);
			if (importance != this.importance)
			{
				this.faction.factionGoals[this.GetGoalType()] = (from x in this.faction.factionGoals[this.GetGoalType()]
					orderby x.importance descending, x.assignedDate
					select x).ToList<TIFactionGoalState>();
				if (this.isFleetGoal)
				{
					List<ShipConstructionQueueItem> list = new List<ShipConstructionQueueItem>();
					foreach (List<ShipConstructionQueueItem> list2 in this.faction.nShipyardQueues.Values)
					{
						foreach (ShipConstructionQueueItem shipConstructionQueueItem in list2)
						{
							if (shipConstructionQueueItem.AIFactionGoal == this)
							{
								list.Add(shipConstructionQueueItem);
							}
						}
					}
					foreach (ShipConstructionQueueItem shipConstructionQueueItem2 in list)
					{
						AIDailyFactionPlanner.AdjustShipyardQueue(this.faction, shipConstructionQueueItem2);
					}
				}
			}
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000F8504 File Offset: 0x000F6704
		public void ChangeImportance(int delta, int min = 1, int max = 20)
		{
			if (this.importance + delta < min)
			{
				this.SetImportance(min);
				return;
			}
			if (this.importance + delta > max)
			{
				this.SetImportance(max);
				return;
			}
			this.SetImportance(this.importance + delta);
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000F853A File Offset: 0x000F673A
		public float FractionalImportance(float minValue = 0f)
		{
			return Mathf.Clamp((float)this.importance / 20f, minValue, 1f);
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x000F8554 File Offset: 0x000F6754
		public override void SetDisplayName(string name)
		{
			this.displayName = this.GetGoalType().ToString();
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002D33 RID: 11571 RVA: 0x000F857C File Offset: 0x000F677C
		public string description
		{
			get
			{
				string[] array = new string[10];
				array[0] = this.GetGoalType().ToString();
				array[1] = " Imp: ";
				array[2] = this.importance.ToString();
				array[3] = " Act: ";
				int num = 4;
				TIGameState tigameState = this.actor();
				array[num] = ((tigameState != null) ? tigameState.GetDisplayName(GameControl.control.activePlayer) : null) ?? "none";
				array[5] = " Tar: ";
				int num2 = 6;
				TIGameState tigameState2 = this.target();
				array[num2] = ((tigameState2 != null) ? tigameState2.GetDisplayName(GameControl.control.activePlayer) : null) ?? "none";
				array[7] = ((this.target() != null && this.target().isHabSiteState) ? (", " + this.target().ref_habSite.ref_naturalSpaceObject.displayName) : "");
				array[8] = " InProgress: ";
				array[9] = this.InProgress().ToString();
				return string.Concat(array);
			}
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000F8683 File Offset: 0x000F6883
		public float GetMissionPayoffMultiplier(TIMissionTemplate mission, float defaultMultiplier = 1f)
		{
			if (this.missionPayoffMultipliersAgainstTarget.ContainsKey(mission.dataName))
			{
				return this.missionPayoffMultipliersAgainstTarget[mission.dataName] * (float)this.importance;
			}
			return defaultMultiplier;
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x000F86B3 File Offset: 0x000F68B3
		public virtual bool FoundHabGoal()
		{
			return false;
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x000F86B6 File Offset: 0x000F68B6
		public virtual bool BuildHabGoal()
		{
			return false;
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x000F86B9 File Offset: 0x000F68B9
		public virtual bool NationMissionModifyingGoal()
		{
			return false;
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000F86BC File Offset: 0x000F68BC
		public virtual bool FactionMissionModifyingGoal()
		{
			return false;
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000F86BF File Offset: 0x000F68BF
		public virtual bool PoliciesAsNationGoal()
		{
			return false;
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000F86C2 File Offset: 0x000F68C2
		public virtual bool PoliciesAtTargetNationGoal()
		{
			return false;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000F86C5 File Offset: 0x000F68C5
		public virtual bool NationPrioritiesGoal()
		{
			return false;
		}

		// Token: 0x0400215C RID: 8540
		public const int forceDiscardGoalImportance = 0;

		// Token: 0x0400215D RID: 8541
		public const int minimalGoalImportance = 1;

		// Token: 0x0400215E RID: 8542
		public const int lowGoalImportance = 5;

		// Token: 0x0400215F RID: 8543
		public const int regularGoalImportance = 10;

		// Token: 0x04002160 RID: 8544
		public const int highGoalImportance = 15;

		// Token: 0x04002161 RID: 8545
		public const int maxGoalImportance = 20;

		// Token: 0x04002162 RID: 8546
		public const float IdealFleetSuperiorityFactor = 1.4f;

		// Token: 0x04002163 RID: 8547
		public TIFactionState faction;

		// Token: 0x04002164 RID: 8548
		public TIDateTime assignedDate;

		// Token: 0x04002165 RID: 8549
		[SerializeField]
		private string objectiveTemplateName;

		// Token: 0x04002166 RID: 8550
		private TIObjectiveTemplate _objective;

		// Token: 0x04002168 RID: 8552
		public List<GoalType> subsequentGoals;

		// Token: 0x0400216E RID: 8558
		public static readonly List<GoalType> FoundStationGoals = new List<GoalType>
		{
			GoalType.FoundStation,
			GoalType.FoundPlatform,
			GoalType.FoundMaxStation,
			GoalType.FoundSurveillanceStation
		};

		// Token: 0x0400216F RID: 8559
		public static readonly List<GoalType> FoundHabGoals = new List<GoalType>
		{
			GoalType.FoundPlatform,
			GoalType.FoundBase,
			GoalType.FoundMaxStation,
			GoalType.FoundSurveillanceStation
		};

		// Token: 0x04002170 RID: 8560
		public static readonly List<GoalType> BuildHabGoals = new List<GoalType>
		{
			GoalType.BuildFullStation,
			GoalType.BuildFullBase,
			GoalType.BuildMiningBase,
			GoalType.BuildRefuellingStation,
			GoalType.BuildSpecialtyBase,
			GoalType.BuildSpecialtyStation
		};

		// Token: 0x04002171 RID: 8561
		public static readonly List<GoalType> CaptureNationGoals = new List<GoalType>
		{
			GoalType.CaptureNationClean,
			GoalType.CaptureNationDirty
		};

		// Token: 0x04002172 RID: 8562
		public static readonly List<GoalType> NationMissionModifyingGoals = new List<GoalType>
		{
			GoalType.CaptureNationClean,
			GoalType.CaptureNationDirty,
			GoalType.ExpandNation,
			GoalType.DevelopNation,
			GoalType.NeutralizeNation,
			GoalType.PillageNation,
			GoalType.WarOnFaction,
			GoalType.TruceWithFaction,
			GoalType.NonAggressionPact,
			GoalType.SpaceifyNation,
			GoalType.MilitarizeNation
		};

		// Token: 0x04002173 RID: 8563
		public static readonly List<GoalType> FactionMissionModifyingGoals = new List<GoalType>
		{
			GoalType.WarOnFaction,
			GoalType.TruceWithFaction,
			GoalType.NonAggressionPact,
			GoalType.CaptureHab
		};

		// Token: 0x04002174 RID: 8564
		public static readonly List<GoalType> FactionOnFactionGoals = new List<GoalType>
		{
			GoalType.WarOnFaction,
			GoalType.TruceWithFaction,
			GoalType.NonAggressionPact
		};

		// Token: 0x04002175 RID: 8565
		public static readonly List<GoalType> NationPriorityModifyingGoals = new List<GoalType>
		{
			GoalType.CaptureNationClean,
			GoalType.CaptureNationDirty,
			GoalType.NeutralizeNation,
			GoalType.PillageNation,
			GoalType.DevelopNation,
			GoalType.ExpandNation,
			GoalType.SpaceifyNation,
			GoalType.MilitarizeNation
		};

		// Token: 0x04002176 RID: 8566
		public static readonly List<GoalType> NationManagementGoals = new List<GoalType>
		{
			GoalType.PillageNation,
			GoalType.DevelopNation,
			GoalType.ExpandNation,
			GoalType.SpaceifyNation,
			GoalType.MilitarizeNation
		};

		// Token: 0x04002177 RID: 8567
		public static readonly List<GoalType> BenevolentNationManagementGoals = new List<GoalType>
		{
			GoalType.DevelopNation,
			GoalType.ExpandNation,
			GoalType.SpaceifyNation,
			GoalType.MilitarizeNation
		};

		// Token: 0x04002178 RID: 8568
		public static readonly List<GoalType> UnificationAllowedManagementGoals = new List<GoalType>
		{
			GoalType.DevelopNation,
			GoalType.ExpandNation,
			GoalType.SpaceifyNation,
			GoalType.MilitarizeNation
		};

		// Token: 0x04002179 RID: 8569
		public static readonly List<GoalType> OffensiveFleetGoals = new List<GoalType>
		{
			GoalType.AttackWithFleet,
			GoalType.CaptureHab
		};
	}
}
