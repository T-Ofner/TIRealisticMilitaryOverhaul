using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000284 RID: 644
public class TIMissionTargeting_ShipHab : TIMissionTargeting
{
	// Token: 0x060008B4 RID: 2228 RVA: 0x00028F68 File Offset: 0x00027168
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TISpaceShipState),
			typeof(TIHabState)
		};
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x00028F90 File Offset: 0x00027190
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<ShipSelectedEvent>(new EventManager.EventDelegate<ShipSelectedEvent>(this.ShipSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x00029022 File Offset: 0x00027222
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.SetTarget(e.hab);
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x00029030 File Offset: 0x00027230
	public static TISpaceShipState GetBestShipForCouncilor(TISpaceFleetState fleet)
	{
		IEnumerable<TISpaceShipState> enumerable = fleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.role == ShipRole.CouncilorTransport);
		if (enumerable.Any<TISpaceShipState>())
		{
			return enumerable.MaxBy<TISpaceShipState, float>((TISpaceShipState x) => x.noseArmorValue);
		}
		IEnumerable<TISpaceShipState> enumerable2 = fleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.role == ShipRole.TroopCarrier);
		if (enumerable2.Any<TISpaceShipState>())
		{
			return enumerable2.MaxBy<TISpaceShipState, float>((TISpaceShipState x) => x.noseArmorValue);
		}
		return fleet.ships.MaxBy<TISpaceShipState, float>((TISpaceShipState x) => x.noseArmorValue);
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x00029119 File Offset: 0x00027319
	private void FleetSelectedForTargeting(FleetSelectedEvent e)
	{
		base.SetTarget(TIMissionTargeting_ShipHab.GetBestShipForCouncilor(e.fleet));
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x0002912C File Offset: 0x0002732C
	private void ShipSelectedForTargeting(ShipSelectedEvent e)
	{
		base.SetTarget(e.ship);
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x0002913C File Offset: 0x0002733C
	public override TIGameState GetDefaultTarget()
	{
		ICollection<TIGameState> possibleTargets = this.possibleTargets;
		TIMissionState activeMission = this.councilor.activeMission;
		if (possibleTargets.Contains((activeMission != null) ? activeMission.target : null))
		{
			TIMissionState activeMission2 = this.councilor.activeMission;
			if (activeMission2 == null)
			{
				return null;
			}
			return activeMission2.target;
		}
		else
		{
			TISpaceShipState tispaceShipState = this.councilor.location as TISpaceShipState;
			if (tispaceShipState != null && this.possibleTargets.Contains(tispaceShipState))
			{
				return tispaceShipState;
			}
			TISpaceFleetState ref_fleet = this.councilor.location.ref_fleet;
			if (ref_fleet != null && (this.possibleTargets.Contains(ref_fleet) || this.possibleTargets.Contains(ref_fleet.ships[0])))
			{
				return ref_fleet.ships[0];
			}
			TIHabState ref_hab = this.councilor.location.ref_hab;
			if (ref_hab != null && this.possibleTargets.Contains(ref_hab))
			{
				return ref_hab;
			}
			return base.GetDefaultTarget();
		}
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x0002922C File Offset: 0x0002742C
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<ShipSelectedEvent>(new EventManager.EventDelegate<ShipSelectedEvent>(this.ShipSelectedForTargeting), null);
		}
	}
}
