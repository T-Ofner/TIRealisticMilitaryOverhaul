using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009D3 RID: 2515
	public class CombatSquadronController
	{
		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06005E44 RID: 24132 RVA: 0x002C2F2D File Offset: 0x002C112D
		public CombatShipController SquadLeader
		{
			get
			{
				return this.squadLeaderController;
			}
		}

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x06005E45 RID: 24133 RVA: 0x002C2F35 File Offset: 0x002C1135
		public AccelerationConstraints ManeuverConstraints
		{
			get
			{
				return this.maneuverabilityConstraints;
			}
		}

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x06005E46 RID: 24134 RVA: 0x002C2F3D File Offset: 0x002C113D
		public bool SquadronReadyToManeuver
		{
			get
			{
				return this.shipControllers.Count - 1 == this.trajectoryMatchedShips.Count;
			}
		}

		// Token: 0x06005E47 RID: 24135 RVA: 0x002C2F5C File Offset: 0x002C115C
		public CombatSquadronController(List<CombatShipController> ships)
		{
			this.shipControllers = ships;
			this.SortSquadronListLargestFirst();
			this.squadLeaderController = this.shipControllers[0];
			this.maneuverabilityConstraints = TIUtilities.GetAccelerationConstraintsForGroup(this.shipControllers, true);
			this.trajectoryMatchedShips = new List<CombatShipController>();
			GameControl.eventManager.AddListener<ShipDestroyed>(new EventManager.EventDelegate<ShipDestroyed>(this.OnShipDestroyed), null, null, true, false);
			GameControl.eventManager.AddListener<CombatShipPropulsionValuesUpdated>(new EventManager.EventDelegate<CombatShipPropulsionValuesUpdated>(this.OnPropulsionValuesUpdated), null, null, false, false);
		}

		// Token: 0x06005E48 RID: 24136 RVA: 0x002C2FE0 File Offset: 0x002C11E0
		~CombatSquadronController()
		{
			GameControl.eventManager.RemoveListener<ShipDestroyed>(new EventManager.EventDelegate<ShipDestroyed>(this.OnShipDestroyed), null);
			GameControl.eventManager.RemoveListener<CombatShipPropulsionValuesUpdated>(new EventManager.EventDelegate<CombatShipPropulsionValuesUpdated>(this.OnPropulsionValuesUpdated), null);
		}

		// Token: 0x06005E49 RID: 24137 RVA: 0x002C3034 File Offset: 0x002C1234
		private void SortSquadronListLargestFirst()
		{
			this.shipControllers = this.shipControllers.OrderByDescending<CombatShipController, float>((CombatShipController x) => x.ShipState.hull.length_m).ThenByDescending<CombatShipController, double>((CombatShipController y) => y.ShipState.wetMass_tons).ToList<CombatShipController>();
		}

		// Token: 0x06005E4A RID: 24138 RVA: 0x002C309A File Offset: 0x002C129A
		public bool ShipIsTrajectoryMatched(CombatShipController ship)
		{
			return this.trajectoryMatchedShips.Contains(ship);
		}

		// Token: 0x06005E4B RID: 24139 RVA: 0x002C30A8 File Offset: 0x002C12A8
		public void UpdateTrajectoryMatchedShips(CombatShipController ship, bool hasMatchedTrajectory)
		{
			bool flag = this.trajectoryMatchedShips.Contains(ship);
			if (hasMatchedTrajectory && !flag)
			{
				this.trajectoryMatchedShips.Add(ship);
				return;
			}
			if (!hasMatchedTrajectory && flag)
			{
				this.trajectoryMatchedShips.Remove(ship);
			}
		}

		// Token: 0x06005E4C RID: 24140 RVA: 0x002C30EC File Offset: 0x002C12EC
		public bool RemoveShipFromSquadron(TISpaceShipState removedShipState)
		{
			if (this.shipControllers.Exists((CombatShipController x) => x.ShipState == removedShipState))
			{
				CombatShipController combatShipController = this.shipControllers.Single<CombatShipController>((CombatShipController x) => x.ShipState == removedShipState);
				this.shipControllers.Remove(combatShipController);
				if (this.trajectoryMatchedShips.Contains(combatShipController))
				{
					this.trajectoryMatchedShips.Remove(combatShipController);
				}
				this.maneuverabilityConstraints = TIUtilities.GetAccelerationConstraintsForGroup(this.shipControllers, true);
				if (combatShipController == this.squadLeaderController)
				{
					if (this.shipControllers.Count > 0)
					{
						this.squadLeaderController = this.shipControllers[0];
						if (this.trajectoryMatchedShips.Contains(this.squadLeaderController))
						{
							this.trajectoryMatchedShips.Remove(this.squadLeaderController);
						}
					}
					else
					{
						this.squadLeaderController = null;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06005E4D RID: 24141 RVA: 0x002C31D3 File Offset: 0x002C13D3
		private void OnShipDestroyed(ShipDestroyed e)
		{
			this.RemoveShipFromSquadron(e.ship);
		}

		// Token: 0x06005E4E RID: 24142 RVA: 0x002C31E4 File Offset: 0x002C13E4
		private void OnPropulsionValuesUpdated(CombatShipPropulsionValuesUpdated e)
		{
			if (this.shipControllers.Exists((CombatShipController x) => x.ShipState == e.ship))
			{
				this.maneuverabilityConstraints = TIUtilities.GetAccelerationConstraintsForGroup(this.shipControllers, true);
			}
		}

		// Token: 0x040042FD RID: 17149
		private List<CombatShipController> shipControllers;

		// Token: 0x040042FE RID: 17150
		private CombatShipController squadLeaderController;

		// Token: 0x040042FF RID: 17151
		private AccelerationConstraints maneuverabilityConstraints;

		// Token: 0x04004300 RID: 17152
		private List<CombatShipController> trajectoryMatchedShips;
	}
}
