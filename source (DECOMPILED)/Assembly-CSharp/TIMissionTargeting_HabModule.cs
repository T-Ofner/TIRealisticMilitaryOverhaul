using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000286 RID: 646
public class TIMissionTargeting_HabModule : TIMissionTargeting
{
	// Token: 0x060008C5 RID: 2245 RVA: 0x00029535 File Offset: 0x00027735
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIHabModuleState) };
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0002954C File Offset: 0x0002774C
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.AddListener<HabModuleSelected>(new EventManager.EventDelegate<HabModuleSelected>(this.HabModuleSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x000295AA File Offset: 0x000277AA
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.RemoveListener<HabModuleSelected>(new EventManager.EventDelegate<HabModuleSelected>(this.HabModuleSelectedForTargeting), null);
		}
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x000295D4 File Offset: 0x000277D4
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
			if (this.councilor.ref_hab != null)
			{
				return this.possibleTargets[0];
			}
			return base.GetDefaultTarget();
		}
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x00029642 File Offset: 0x00027842
	public void HabModuleSelectedForTargeting(HabModuleSelected e)
	{
		base.SetTarget(e.module);
	}
}
