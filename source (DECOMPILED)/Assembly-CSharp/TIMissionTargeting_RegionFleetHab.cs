using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200027E RID: 638
public class TIMissionTargeting_RegionFleetHab : TIMissionTargeting
{
	// Token: 0x0600088B RID: 2187 RVA: 0x00028157 File Offset: 0x00026357
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TIRegionState),
			typeof(TISpaceFleetState),
			typeof(TIHabState)
		};
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x00028190 File Offset: 0x00026390
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.TriggerEvent(new TargetRegions(this.councilor, base.missionTemplate), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null, null, true, false);
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		}
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x00028264 File Offset: 0x00026464
	private void RegionSelectedForTargeting(RegionStateSelected e)
	{
		base.SetTarget(e.region);
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x00028272 File Offset: 0x00026472
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.SetTarget(e.hab);
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x00028280 File Offset: 0x00026480
	private void FleetSelectedForTargeting(FleetSelectedEvent e)
	{
		base.SetTarget(e.fleet);
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x00028290 File Offset: 0x00026490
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
			if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
			{
				return GeneralControlsController.UIOtherSelectedState;
			}
			if (this.possibleTargets.Contains(this.councilor.location))
			{
				return this.councilor.location;
			}
			TIRegionState ref_region = this.councilor.location.ref_region;
			if (ref_region != null && this.possibleTargets.Contains(ref_region))
			{
				return ref_region;
			}
			TISpaceFleetState ref_fleet = this.councilor.location.ref_fleet;
			if (ref_fleet != null && this.possibleTargets.Contains(ref_fleet))
			{
				return ref_fleet;
			}
			TIHabState ref_hab = this.councilor.location.ref_hab;
			if (ref_hab != null && this.possibleTargets.Contains(ref_hab))
			{
				return ref_hab;
			}
			return base.GetDefaultTarget();
		}
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x00028398 File Offset: 0x00026598
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetRegions(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null);
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		}
	}
}
