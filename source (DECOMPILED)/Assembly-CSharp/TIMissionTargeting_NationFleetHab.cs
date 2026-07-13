using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200027D RID: 637
public class TIMissionTargeting_NationFleetHab : TIMissionTargeting
{
	// Token: 0x06000883 RID: 2179 RVA: 0x00027E54 File Offset: 0x00026054
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TINationState),
			typeof(TISpaceFleetState),
			typeof(TIHabState)
		};
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x00027E8C File Offset: 0x0002608C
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
			GameControl.eventManager.AddListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null, null, true, false);
			if (this.councilor.OnEarth)
			{
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
			}
		}
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x00027F6D File Offset: 0x0002616D
	private void NationSelectedForTargeting(NationStateSelected e)
	{
		base.SetTarget(e.nation);
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x00027F7B File Offset: 0x0002617B
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.SetTarget(e.hab);
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x00027F89 File Offset: 0x00026189
	private void FleetSelectedForTargeting(FleetSelectedEvent e)
	{
		base.SetTarget(e.fleet);
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x00027F98 File Offset: 0x00026198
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
			ICollection<TIGameState> possibleTargets2 = this.possibleTargets;
			TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
			if (possibleTargets2.Contains((uiotherSelectedState != null) ? uiotherSelectedState.ref_nation : null))
			{
				return GeneralControlsController.UIOtherSelectedState.ref_nation;
			}
			TINationState currentNation = this.councilor.currentNation;
			if (currentNation != null && this.possibleTargets.Contains(currentNation))
			{
				return currentNation;
			}
			TISpaceShipState tispaceShipState = this.councilor.location as TISpaceShipState;
			TISpaceFleetState tispaceFleetState = ((tispaceShipState != null) ? tispaceShipState.fleet : null);
			if (tispaceFleetState != null && this.possibleTargets.Contains(tispaceFleetState))
			{
				return tispaceFleetState;
			}
			TIHabState tihabState = this.councilor.location as TIHabState;
			if (tihabState != null && this.possibleTargets.Contains(tihabState))
			{
				return tihabState;
			}
			return base.GetDefaultTarget();
		}
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x000280AC File Offset: 0x000262AC
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetGov(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<NationStateSelected>(new EventManager.EventDelegate<NationStateSelected>(this.NationSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null);
			if (this.councilor.OnEarth)
			{
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
			}
		}
	}
}
