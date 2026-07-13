using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002DC RID: 732
public class TIOperationTargeting_FleetHab : TIOperationTargeting
{
	// Token: 0x06000AEA RID: 2794 RVA: 0x0003C6D4 File Offset: 0x0003A8D4
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TISpaceFleetState),
			typeof(TIHabState)
		};
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x0003C6FB File Offset: 0x0003A8FB
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Dropdown;
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x0003C700 File Offset: 0x0003A900
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetDefaultTarget(forceTarget);
			base.SetActivation(this);
			GameControl.eventManager.TriggerEvent(new TargetFleets(this.actorState), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000AED RID: 2797 RVA: 0x0003C774 File Offset: 0x0003A974
	public override void Shutdown()
	{
		base.SetShutdown();
		GameControl.eventManager.TriggerEvent(new DeTargetFleets(), null, Array.Empty<object>());
		GameControl.eventManager.RemoveListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null);
		GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x0003C7CA File Offset: 0x0003A9CA
	public override TIGameState GetDefaultTarget()
	{
		if (this.possibleTargets.Count <= 0)
		{
			return null;
		}
		if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
		{
			return GeneralControlsController.UIOtherSelectedState;
		}
		return this.possibleTargets[0];
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x0003C800 File Offset: 0x0003AA00
	public void FleetSelectedForTargeting(FleetSelectedEvent e)
	{
		base.AttemptSetTarget(e.fleet);
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x0003C80E File Offset: 0x0003AA0E
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.AttemptSetTarget(e.hab);
	}
}
