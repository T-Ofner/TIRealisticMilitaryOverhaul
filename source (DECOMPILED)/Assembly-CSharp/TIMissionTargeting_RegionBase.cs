using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000285 RID: 645
public class TIMissionTargeting_RegionBase : TIMissionTargeting
{
	// Token: 0x060008BD RID: 2237 RVA: 0x00029294 File Offset: 0x00027494
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TIRegionState),
			typeof(TIHabState)
		};
	}

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x060008BE RID: 2238 RVA: 0x000292BB File Offset: 0x000274BB
	public override bool forceMap
	{
		get
		{
			return this.councilor.OnOrAroundEarth;
		}
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x000292C8 File Offset: 0x000274C8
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
			if (this.councilor.OnOrAroundEarth && GameControl.control.viewMgr.currentView != ViewType.PoliticalMap)
			{
				GameControl.control.viewMgr.GotoView(ViewType.PoliticalMap);
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
			}
		}
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x000293B1 File Offset: 0x000275B1
	private void RegionSelectedForTargeting(RegionStateSelected e)
	{
		base.SetTarget(e.region);
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x000293BF File Offset: 0x000275BF
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.SetTarget(e.hab);
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x000293D0 File Offset: 0x000275D0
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
			TIRegionState tiregionState = this.councilor.location as TIRegionState;
			if (tiregionState != null && this.possibleTargets.Contains(tiregionState))
			{
				return tiregionState;
			}
			TIHabState tihabState = this.councilor.location as TIHabState;
			if (tihabState != null && this.possibleTargets.Contains(tihabState))
			{
				return tihabState;
			}
			return base.GetDefaultTarget();
		}
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x0002948C File Offset: 0x0002768C
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetRegions(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
			if (this.councilor.ref_naturalSpaceObject.isEarth)
			{
				GameControl.control.viewMgr.GotoView(ViewType.PoliticalMap);
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
			}
		}
	}
}
