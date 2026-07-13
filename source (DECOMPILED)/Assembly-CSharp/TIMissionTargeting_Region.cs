using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000279 RID: 633
public class TIMissionTargeting_Region : TIMissionTargeting
{
	// Token: 0x0600086B RID: 2155 RVA: 0x0002771C File Offset: 0x0002591C
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIRegionState) };
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x00027734 File Offset: 0x00025934
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.TriggerEvent(new TargetRegions(this.councilor, base.missionTemplate), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null, null, true, false);
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		}
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x000277D4 File Offset: 0x000259D4
	public override void Shutdown()
	{
		if (base.activated)
		{
			GameControl.eventManager.RemoveListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null);
			GameControl.eventManager.TriggerEvent(new DeTargetRegions(), null, Array.Empty<object>());
			base.SetShutdown();
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		}
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x00027839 File Offset: 0x00025A39
	private void RegionSelectedForTargeting(RegionStateSelected e)
	{
		base.SetTarget(e.region);
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x00027848 File Offset: 0x00025A48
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
			if (this.councilor.location.isRegionState && this.possibleTargets.Contains(this.councilor.location))
			{
				return this.councilor.location;
			}
			return base.GetDefaultTarget();
		}
	}
}
