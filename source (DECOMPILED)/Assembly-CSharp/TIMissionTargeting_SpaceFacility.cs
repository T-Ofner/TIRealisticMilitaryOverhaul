using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200027A RID: 634
public class TIMissionTargeting_SpaceFacility : TIMissionTargeting
{
	// Token: 0x06000871 RID: 2161 RVA: 0x000278EC File Offset: 0x00025AEC
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIRegionSpaceFacilityState) };
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x00027904 File Offset: 0x00025B04
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.TriggerEvent(new CouncilorTargetSpaceFacilities(this.councilor, base.missionTemplate), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<SpaceFacilityMapObjectSelected>(new EventManager.EventDelegate<SpaceFacilityMapObjectSelected>(this.SpaceFacilitySelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x00027983 File Offset: 0x00025B83
	public override void Shutdown()
	{
		if (base.activated)
		{
			GameControl.eventManager.TriggerEvent(new DeTargetSpaceFacilities(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<SpaceFacilityMapObjectSelected>(new EventManager.EventDelegate<SpaceFacilityMapObjectSelected>(this.SpaceFacilitySelectedForTargeting), null);
			base.SetShutdown();
		}
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x000279BF File Offset: 0x00025BBF
	private void SpaceFacilitySelectedForTargeting(SpaceFacilityMapObjectSelected e)
	{
		base.SetTarget(e.regionSpaceFacility);
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x000279D0 File Offset: 0x00025BD0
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
			if (this.councilor.location.isRegionState)
			{
				TIRegionState ref_region = this.councilor.location.ref_region;
				if (ref_region.canLaunch && this.possibleTargets.Contains(ref_region.GetRegionSpaceFacility(SpaceFacilityType.launchFacility)))
				{
					return ref_region.GetRegionSpaceFacility(SpaceFacilityType.launchFacility);
				}
				if (ref_region.missionControl > 0 && this.possibleTargets.Contains(ref_region.GetRegionSpaceFacility(SpaceFacilityType.missionControlFacility)))
				{
					return ref_region.GetRegionSpaceFacility(SpaceFacilityType.missionControlFacility);
				}
				if (ref_region.antiSpaceDefenses && this.possibleTargets.Contains(ref_region.GetRegionSpaceFacility(SpaceFacilityType.spaceDefenseFacility)))
				{
					return ref_region.GetRegionSpaceFacility(SpaceFacilityType.spaceDefenseFacility);
				}
			}
			return base.GetDefaultTarget();
		}
	}
}
