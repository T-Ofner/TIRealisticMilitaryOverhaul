using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200027F RID: 639
public class TIMissionTargeting_NationHab : TIMissionTargeting
{
	// Token: 0x06000893 RID: 2195 RVA: 0x00028433 File Offset: 0x00026633
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TINationState),
			typeof(TIHabState)
		};
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0002845C File Offset: 0x0002665C
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.TriggerEvent(new TargetGov(this.councilor, base.missionTemplate), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<NationStateSelected>(new EventManager.EventDelegate<NationStateSelected>(this.NationSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
			if (this.councilor.OnEarth)
			{
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
			}
		}
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x00028523 File Offset: 0x00026723
	private void NationSelectedForTargeting(NationStateSelected e)
	{
		base.SetTarget(e.nation);
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x00028531 File Offset: 0x00026731
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.SetTarget(e.hab);
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x00028540 File Offset: 0x00026740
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
			if (this.councilor.OnEarth)
			{
				ICollection<TIGameState> possibleTargets2 = this.possibleTargets;
				TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
				if (possibleTargets2.Contains((uiotherSelectedState != null) ? uiotherSelectedState.ref_nation : null))
				{
					return GeneralControlsController.UIOtherSelectedState.ref_nation;
				}
			}
			TINationState ref_nation = this.councilor.ref_nation;
			if (ref_nation != null && this.possibleTargets.Contains(ref_nation))
			{
				return ref_nation;
			}
			TIHabState ref_hab = this.councilor.ref_hab;
			if (ref_hab != null && this.possibleTargets.Contains(ref_hab))
			{
				return ref_hab;
			}
			return base.GetDefaultTarget();
		}
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x00028610 File Offset: 0x00026810
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetGov(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<NationStateSelected>(new EventManager.EventDelegate<NationStateSelected>(this.NationSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
			if (this.councilor.OnEarth)
			{
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
			}
		}
	}
}
