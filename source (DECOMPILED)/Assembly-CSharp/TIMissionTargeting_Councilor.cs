using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000278 RID: 632
public class TIMissionTargeting_Councilor : TIMissionTargeting
{
	// Token: 0x06000865 RID: 2149 RVA: 0x00027528 File Offset: 0x00025728
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TICouncilorState) };
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x00027540 File Offset: 0x00025740
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.actingCouncilor = this.councilor;
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.TriggerEvent(new TargetCouncilors(this.councilor, base.missionTemplate), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.CouncilorSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x000275CB File Offset: 0x000257CB
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetCouncilors(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.CouncilorSelectedForTargeting), null);
		}
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x00027608 File Offset: 0x00025808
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
			foreach (TIGameState tigameState in this.possibleTargets)
			{
				TICouncilorState ticouncilorState = tigameState as TICouncilorState;
				if (ticouncilorState != null && this.councilor.location == ticouncilorState.location)
				{
					return tigameState;
				}
			}
			return base.GetDefaultTarget();
		}
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x000276D8 File Offset: 0x000258D8
	private void CouncilorSelectedForTargeting(CouncilorMapItemSelected e)
	{
		if (this.actingCouncilor.faction == e.councilor.faction)
		{
			GameControl.eventManager.ClearPendingEvents(e, null, Array.Empty<object>());
		}
		base.SetTarget(e.councilor);
	}

	// Token: 0x04000621 RID: 1569
	private TICouncilorState actingCouncilor;
}
