using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000277 RID: 631
public class TIMissionTargeting_ControlPoint : TIMissionTargeting
{
	// Token: 0x0600085E RID: 2142 RVA: 0x000272AC File Offset: 0x000254AC
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIControlPoint) };
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x000272C4 File Offset: 0x000254C4
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.TriggerEvent(new TargetControlPoints(this.councilor, base.missionTemplate, this.possibleTargets), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<ControlPointTargetSelected>(new EventManager.EventDelegate<ControlPointTargetSelected>(this.ControlPointSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<NationStateSelected>(new EventManager.EventDelegate<NationStateSelected>(this.ControlPointNationSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x00027368 File Offset: 0x00025568
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetControlPoints(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<ControlPointTargetSelected>(new EventManager.EventDelegate<ControlPointTargetSelected>(this.ControlPointSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<NationStateSelected>(new EventManager.EventDelegate<NationStateSelected>(this.ControlPointNationSelectedForTargeting), null);
		}
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x000273C6 File Offset: 0x000255C6
	private void ControlPointSelectedForTargeting(ControlPointTargetSelected e)
	{
		base.SetTarget(e.controlPoint);
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x000273D4 File Offset: 0x000255D4
	private void ControlPointNationSelectedForTargeting(NationStateSelected e)
	{
		TIGameState currentTarget = this.currentTarget;
		if (((currentTarget != null) ? currentTarget.ref_nation : null) != e.nation)
		{
			TIControlPoint ticontrolPoint = e.nation.LowestOtherFactionControlPoint(this.councilor.faction);
			if (ticontrolPoint != null && this.possibleTargets.Contains(ticontrolPoint))
			{
				base.SetTarget(ticontrolPoint);
			}
		}
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00027438 File Offset: 0x00025638
	public override TIGameState GetDefaultTarget()
	{
		TIMissionState activeMission = this.councilor.activeMission;
		if (activeMission != null && activeMission.missionTemplate.targetingMethodType == typeof(TIMissionTargeting_ControlPoint))
		{
			TIGameState target = activeMission.target;
			if (target != null && target.isControlPointState)
			{
				return activeMission.target;
			}
		}
		TINationState currentNation = this.councilor.currentNation;
		TIGameState tigameState = ((currentNation != null) ? currentNation.LowestOtherFactionControlPoint(this.councilor.faction) : null);
		if (tigameState != null && this.possibleTargets.Contains(tigameState))
		{
			return tigameState;
		}
		tigameState = GeneralControlsController.UIOtherSelectedState;
		if (tigameState != null && tigameState.ref_nation != null)
		{
			tigameState = tigameState.ref_nation.LowestOtherFactionControlPoint(this.councilor.faction);
			if (tigameState != null && this.possibleTargets.Contains(tigameState))
			{
				return tigameState;
			}
		}
		return base.GetDefaultTarget();
	}
}
