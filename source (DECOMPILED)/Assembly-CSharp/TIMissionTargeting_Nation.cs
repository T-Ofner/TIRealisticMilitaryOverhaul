using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000275 RID: 629
public class TIMissionTargeting_Nation : TIMissionTargeting
{
	// Token: 0x06000857 RID: 2135 RVA: 0x00026FE7 File Offset: 0x000251E7
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TINationState) };
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x00027000 File Offset: 0x00025200
	public override void Activate()
	{
		if (!base.activated)
		{
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetActivation(this);
			base.SetDefaultTarget();
			GameControl.eventManager.AddListener<NationStateSelected>(new EventManager.EventDelegate<NationStateSelected>(this.NationSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.TriggerEvent(new TargetGov(this.councilor, base.missionTemplate), null, Array.Empty<object>());
			if (base.missionTemplate.targetEffects.Any<TIMissionEffect>((TIMissionEffect x) => x.GetType() == typeof(TIMissionEffect_GainOpenControlPoint)))
			{
				GameControl.eventManager.TriggerEvent(new TargetOpenControlPoint(this.councilor, base.missionTemplate, this.possibleTargets), null, Array.Empty<object>());
			}
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		}
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x000270F8 File Offset: 0x000252F8
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.RemoveListener<NationStateSelected>(new EventManager.EventDelegate<NationStateSelected>(this.NationSelectedForTargeting), null);
			GameControl.eventManager.TriggerEvent(new DeTargetGov(), null, Array.Empty<object>());
			if (base.missionTemplate.targetEffects.Any<TIMissionEffect>((TIMissionEffect x) => x.GetType() == typeof(TIMissionEffect_GainOpenControlPoint)))
			{
				GameControl.eventManager.TriggerEvent(new DeTargetOpenControlPoint(), null, Array.Empty<object>());
			}
		}
		GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x000271A3 File Offset: 0x000253A3
	private void NationSelectedForTargeting(NationStateSelected e)
	{
		base.SetTarget(e.nation);
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x000271B4 File Offset: 0x000253B4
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
			TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
			if (uiotherSelectedState != null && uiotherSelectedState.isRegionState && this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState.ref_nation))
			{
				return GeneralControlsController.UIOtherSelectedState.ref_nation;
			}
			if (this.possibleTargets.Contains(this.councilor.currentNation))
			{
				return this.councilor.currentNation;
			}
			ICollection<TIGameState> possibleTargets2 = this.possibleTargets;
			TIGameState uiotherSelectedState2 = GeneralControlsController.UIOtherSelectedState;
			if (possibleTargets2.Contains((uiotherSelectedState2 != null) ? uiotherSelectedState2.ref_nation : null))
			{
				return GeneralControlsController.UIOtherSelectedState.ref_nation;
			}
			return base.GetDefaultTarget();
		}
	}
}
