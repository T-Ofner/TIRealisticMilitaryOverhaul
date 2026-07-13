using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000701 RID: 1793
	public class CombatFleetController
	{
		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06002A73 RID: 10867 RVA: 0x000E66E1 File Offset: 0x000E48E1
		// (set) Token: 0x06002A74 RID: 10868 RVA: 0x000E66E9 File Offset: 0x000E48E9
		public TISpaceFleetState fleetState { get; private set; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06002A75 RID: 10869 RVA: 0x000E66F2 File Offset: 0x000E48F2
		// (set) Token: 0x06002A76 RID: 10870 RVA: 0x000E66FA File Offset: 0x000E48FA
		public GameObject strategyFleetObject { get; private set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06002A77 RID: 10871 RVA: 0x000E6703 File Offset: 0x000E4903
		public bool IsActivePlayerFleet
		{
			get
			{
				return this.fleetState.faction == GameControl.control.activePlayer;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06002A78 RID: 10872 RVA: 0x000E671F File Offset: 0x000E491F
		public bool IsFleetDestroyed
		{
			get
			{
				return this.fleetState.ships.Count == 0;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06002A79 RID: 10873 RVA: 0x000E6734 File Offset: 0x000E4934
		public string FleetID
		{
			get
			{
				return this.fleetState.ID.ToString();
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06002A7A RID: 10874 RVA: 0x000E675A File Offset: 0x000E495A
		public bool IsUnderAIControl
		{
			get
			{
				return this._isUnderAIControl;
			}
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x000E6762 File Offset: 0x000E4962
		private CombatFleetController()
		{
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x000E6778 File Offset: 0x000E4978
		public CombatFleetController(int fleetIndex, float velocity, TISpaceFleetState fleetState, TIFactionState faction, List<CombatShipController> shipControllers, List<TISpaceShipState> reinforcements, GameObject strategyFleetObject)
		{
			this.FleetIndex = fleetIndex;
			this.InitialVelocty = velocity;
			this.fleetState = fleetState;
			this.faction = faction;
			this.activeShipControllers = shipControllers;
			this.reinforcements = reinforcements;
			this.strategyFleetObject = strategyFleetObject;
			this.HasFleetFiredThisCombat = false;
			this.UpdateCombatRating();
			this.UpdateAvgFleetManeuverabilityRatingPerCombatScore();
			this.AddFleetListeners();
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x000E67E4 File Offset: 0x000E49E4
		public void EndCombatCleanUp()
		{
			this.RemoveFleetListeners();
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x000E67EC File Offset: 0x000E49EC
		public void UpdateCombatRating()
		{
			float num = 0f;
			foreach (TISpaceShipState tispaceShipState in this.fleetState.ships)
			{
				if (!tispaceShipState.ShipDestroyed() && tispaceShipState.AnyOffensiveWeaponCanFire())
				{
					num += tispaceShipState.SpaceCombatValue(true, 0f);
				}
			}
			this.CombatRating = num;
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x000E686C File Offset: 0x000E4A6C
		public void UpdateAvgFleetManeuverabilityRatingPerCombatScore()
		{
			float num = 0f;
			foreach (TISpaceShipState tispaceShipState in this.fleetState.ships)
			{
				num += tispaceShipState.angularAcceleration_degs2 * 60f * tispaceShipState.combatAcceleration_gs * tispaceShipState.SpaceCombatValue(true, 0f);
			}
			this.AvgFleetManeuverabilityRatingPerCombatScore = num / this.CombatRating;
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x000E68F4 File Offset: 0x000E4AF4
		public Vector3 GetCenterOfMass()
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			foreach (CombatShipController combatShipController in this.activeShipControllers)
			{
				float num5 = Mathf.Max((float)combatShipController.ShipState.dryMass_kg * combatShipController.ShipState.SpaceCombatValue(true, 0f), 1f);
				num4 += num5;
				num += combatShipController.position.x * num5;
				num2 += combatShipController.position.y * num5;
				num3 += combatShipController.position.z * num5;
			}
			float num6 = 1f / num4 * num;
			float num7 = 1f / num4 * num2;
			float num8 = 1f / num4 * num3;
			return new Vector3(num6, num7, num8);
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x000E69E8 File Offset: 0x000E4BE8
		public Vector3 GetAveragePosition()
		{
			Vector3 vector = Vector3.zero;
			foreach (CombatShipController combatShipController in this.activeShipControllers)
			{
				vector += combatShipController.position;
			}
			vector /= (float)this.activeShipControllers.Count<CombatShipController>();
			return vector;
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x000E6A58 File Offset: 0x000E4C58
		public Vector3 GetFleetVelocityVector()
		{
			Vector3 vector = default(Vector3);
			foreach (CombatShipController combatShipController in this.activeShipControllers)
			{
				vector += combatShipController.velocityVector;
			}
			return vector;
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000E6AB4 File Offset: 0x000E4CB4
		public bool AllActiveShipsDestroyed()
		{
			return this.activeShipControllers.Where<CombatShipController>((CombatShipController x) => x.isDestroyed).ToList<CombatShipController>().Count == this.activeShipControllers.Count;
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x000E6B04 File Offset: 0x000E4D04
		public void AddFleetListeners()
		{
			GameControl.eventManager.AddListener<ShipWeaponFired>(new EventManager.EventDelegate<ShipWeaponFired>(this.OnShipWeaponFired), null, this.faction, true, true);
			GameControl.eventManager.AddListener<ShipDestroyed>(new EventManager.EventDelegate<ShipDestroyed>(this.OnShipRemoved), null, null, false, false);
			GameControl.eventManager.AddListener<FleetAIControlChanged>(new EventManager.EventDelegate<FleetAIControlChanged>(this.OnFleetAIControlChanged), null, null, true, false);
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x000E6B64 File Offset: 0x000E4D64
		public void RemoveFleetListeners()
		{
			GameControl.eventManager.RemoveListener<ShipWeaponFired>(new EventManager.EventDelegate<ShipWeaponFired>(this.OnShipWeaponFired), null);
			GameControl.eventManager.RemoveListener<ShipDestroyed>(new EventManager.EventDelegate<ShipDestroyed>(this.OnShipRemoved), null);
			GameControl.eventManager.RemoveListener<FleetAIControlChanged>(new EventManager.EventDelegate<FleetAIControlChanged>(this.OnFleetAIControlChanged), null);
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x000E6BB8 File Offset: 0x000E4DB8
		private void OnShipRemoved(ShipDestroyed e)
		{
			CombatShipController combatShipController = this.activeShipControllers.Where<CombatShipController>((CombatShipController o) => o.ShipState == e.ship).FirstOrDefault<CombatShipController>();
			if (combatShipController != null)
			{
				this.activeShipControllers.Remove(combatShipController);
			}
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x000E6C05 File Offset: 0x000E4E05
		private void OnShipWeaponFired(ShipWeaponFired e)
		{
			if (!this.HasFleetFiredThisCombat && this.faction == e.ship.faction)
			{
				this.HasFleetFiredThisCombat = true;
			}
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x000E6C2E File Offset: 0x000E4E2E
		private void OnFleetAIControlChanged(FleetAIControlChanged e)
		{
			if (e.fleet == this.fleetState)
			{
				this._isUnderAIControl = e.isAIControlEnabled;
			}
		}

		// Token: 0x0400203D RID: 8253
		public IList<CombatShipController> activeShipControllers;

		// Token: 0x0400203E RID: 8254
		public IList<TISpaceShipState> reinforcements;

		// Token: 0x0400203F RID: 8255
		public IList<CombatShipController> disengagedShips = new List<CombatShipController>();

		// Token: 0x04002040 RID: 8256
		public int FleetIndex;

		// Token: 0x04002041 RID: 8257
		public float InitialVelocty;

		// Token: 0x04002042 RID: 8258
		public float CombatRating;

		// Token: 0x04002043 RID: 8259
		public float AvgFleetManeuverabilityRatingPerCombatScore;

		// Token: 0x04002044 RID: 8260
		public TIFactionState faction;

		// Token: 0x04002047 RID: 8263
		public bool HasFleetFiredThisCombat;

		// Token: 0x04002048 RID: 8264
		private bool _isUnderAIControl;
	}
}
