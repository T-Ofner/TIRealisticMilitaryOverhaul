using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200027C RID: 636
public class TIMissionTargeting_AlienActivity : TIMissionTargeting
{
	// Token: 0x0600087D RID: 2173 RVA: 0x00027C80 File Offset: 0x00025E80
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIRegionAlienActivityState) };
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x00027C98 File Offset: 0x00025E98
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.TriggerEvent(new CouncilorTargetAlienActivity(this.councilor, base.missionTemplate), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<AlienRegionMapEntitySelected>(new EventManager.EventDelegate<AlienRegionMapEntitySelected>(this.AlienActivitySelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x00027D17 File Offset: 0x00025F17
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetAlienActivity(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<AlienRegionMapEntitySelected>(new EventManager.EventDelegate<AlienRegionMapEntitySelected>(this.AlienActivitySelectedForTargeting), null);
		}
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x00027D53 File Offset: 0x00025F53
	private void AlienActivitySelectedForTargeting(AlienRegionMapEntitySelected e)
	{
		base.SetTarget(e.alienEntity);
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x00027D64 File Offset: 0x00025F64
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
				TIRegionState ref_region = this.councilor.ref_region;
				if (ref_region.alienCrashdown.VisibleToFaction(this.councilor.faction) && this.possibleTargets.Contains(ref_region.alienCrashdown))
				{
					return ref_region.alienCrashdown;
				}
				if (ref_region.alienActivity.VisibleToFaction(this.councilor.faction) && this.possibleTargets.Contains(ref_region.alienActivity))
				{
					return ref_region.alienActivity;
				}
			}
			return base.GetDefaultTarget();
		}
	}
}
