using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000734 RID: 1844
	public abstract class FactionGoal_FoundHab : FactionGoal_Space
	{
		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002ED5 RID: 11989 RVA: 0x00100B0B File Offset: 0x000FED0B
		// (set) Token: 0x06002ED6 RID: 11990 RVA: 0x00100B13 File Offset: 0x000FED13
		public bool setAsPrimaryHab { get; protected set; }

		// Token: 0x06002ED7 RID: 11991 RVA: 0x00100B1C File Offset: 0x000FED1C
		public override bool RequiresFleet()
		{
			if (this.faction.habs.Any<TIHabState>((TIHabState x) => x.ref_system == this.target().ref_system))
			{
				return false;
			}
			if (!this.faction.IsAlienFaction)
			{
				if (FoundHabOperation.GetCostFromEarth(this.target(), this.faction, true).completionTime_days <= TemplateManager.global.maxHabBoostFromEarthDuration_days)
				{
					return false;
				}
			}
			else if (this.faction.habs.Any<TIHabState>((TIHabState x) => x.ref_system == this.target().ref_system))
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x00100B9C File Offset: 0x000FED9C
		public override TIGameState actor()
		{
			if (!(base.assignedFleet != null))
			{
				return this.faction.ref_gameState;
			}
			return base.assignedFleet.ref_gameState;
		}

		// Token: 0x06002ED9 RID: 11993 RVA: 0x00100BC3 File Offset: 0x000FEDC3
		public override bool InProgress()
		{
			return base.assignedFleet != null && base.assignedFleet.inTransfer;
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x00100BE0 File Offset: 0x000FEDE0
		public override bool FoundHabGoal()
		{
			return true;
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002EDB RID: 11995 RVA: 0x00100BE4 File Offset: 0x000FEDE4
		public override bool GrantMissionControlIndulgence
		{
			get
			{
				if (!base.objectiveGoal)
				{
					TIGameState tigameState = this.target();
					int? num;
					if (tigameState == null)
					{
						num = null;
					}
					else
					{
						TISpaceBodyState ref_system = tigameState.ref_system;
						num = ((ref_system != null) ? new int?(ref_system.habSitesInSystem.Count) : null);
					}
					int? num2 = num;
					return num2.GetValueOrDefault() > 4;
				}
				return true;
			}
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x00100C3E File Offset: 0x000FEE3E
		public List<TIHabModuleTemplate> RequiredModules()
		{
			return this.specialModules;
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06002EDD RID: 11997 RVA: 0x00100C48 File Offset: 0x000FEE48
		protected List<TIHabModuleTemplate> specialModules
		{
			get
			{
				List<TIHabModuleTemplate> list = new List<TIHabModuleTemplate>();
				foreach (string text in this.requiredModuleNames)
				{
					TIHabModuleTemplate tihabModuleTemplate = TemplateManager.Find<TIHabModuleTemplate>(text, false);
					if (tihabModuleTemplate != null)
					{
						list.Add(tihabModuleTemplate);
					}
				}
				return list;
			}
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x00100CAC File Offset: 0x000FEEAC
		public override bool NeedsShipsOrdered()
		{
			return this.RequiresFleet() && base.NeedsShipsOrdered();
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x00100CC0 File Offset: 0x000FEEC0
		public override ShipRole GetPrimaryShipRole()
		{
			if (!this.target().ref_spaceObject.isSun)
			{
				if (this.target().ref_spaceObject.GetSunOrbitingRelatedObject.semiMajorAxis_AU > 1.25)
				{
					return ShipRole.OuterSystemColonyShip;
				}
				return ShipRole.InnerSystemColonyShip;
			}
			else
			{
				if (this.target().ref_orbit.semiMajorAxis_AU > 1.25)
				{
					return ShipRole.OuterSystemColonyShip;
				}
				return ShipRole.InnerSystemColonyShip;
			}
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x00100D21 File Offset: 0x000FEF21
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return FactionGoal_FoundHab.preferredShipRoles;
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x00100D28 File Offset: 0x000FEF28
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x00100D2F File Offset: 0x000FEF2F
		public void SetHab(TIHabState hab)
		{
			this.hab = hab;
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x00100D38 File Offset: 0x000FEF38
		public override TIGameState goalProduct()
		{
			return this.hab;
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x00100D40 File Offset: 0x000FEF40
		public override bool GoalFulfilled()
		{
			return TIGameState.Valid(this.hab);
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x00100D50 File Offset: 0x000FEF50
		public override bool ShouldDiscardGoal()
		{
			if (this.target().ref_spaceBody == null || this.faction == null)
			{
				return true;
			}
			if (base.importance <= 0)
			{
				return true;
			}
			if (this.faction.IsAlienFaction)
			{
				if (this is FactionGoal_FoundSurveillanceStation)
				{
					return false;
				}
				if (base.Age_years > 3f)
				{
					return true;
				}
			}
			else
			{
				if (base.Age_years > 5f)
				{
					return true;
				}
				if (!this.target().ref_spaceBody.IsSafeForColonization(this.faction, HabType.Any))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x00100DDC File Offset: 0x000FEFDC
		public override bool ShouldPauseGoal()
		{
			return this.faction.IsAlienFaction && !this.LeaveMyFleetAlone() && !this.target().ref_spaceBody.IsSafeForColonization(this.faction, HabType.Any);
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x00100E10 File Offset: 0x000FF010
		public override bool LeaveMyFleetAlone()
		{
			if (base.LeaveMyFleetAlone())
			{
				return true;
			}
			TIGameState tigameState = this.target();
			TISpaceBodyState tispaceBodyState = ((tigameState != null) ? tigameState.ref_system : null);
			if (tispaceBodyState != null)
			{
				TISpaceFleetState assignedFleet = base.assignedFleet;
				if (((assignedFleet != null) ? assignedFleet.ref_system : null) == tispaceBodyState)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040021BB RID: 8635
		public List<string> requiredModuleNames;

		// Token: 0x040021BD RID: 8637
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

		// Token: 0x040021BE RID: 8638
		private TIHabState hab;
	}
}
