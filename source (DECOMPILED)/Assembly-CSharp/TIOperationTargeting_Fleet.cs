using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002DB RID: 731
public class TIOperationTargeting_Fleet : TIOperationTargeting
{
	// Token: 0x06000AE3 RID: 2787 RVA: 0x0003C5E8 File Offset: 0x0003A7E8
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TISpaceFleetState) };
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x0003C5FF File Offset: 0x0003A7FF
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Dropdown;
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x0003C604 File Offset: 0x0003A804
	public override void Activate(TIGameState forceTarget = null)
	{
		base.SetDefaultTarget(forceTarget);
		base.SetActivation(this);
		GameControl.eventManager.TriggerEvent(new TargetFleets(this.actorState), null, Array.Empty<object>());
		GameControl.eventManager.AddListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null, null, true, false);
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x0003C654 File Offset: 0x0003A854
	public override void Shutdown()
	{
		base.SetShutdown();
		GameControl.eventManager.TriggerEvent(new DeTargetFleets(), null, Array.Empty<object>());
		GameControl.eventManager.RemoveListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForTargeting), null);
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x0003C688 File Offset: 0x0003A888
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

	// Token: 0x06000AE8 RID: 2792 RVA: 0x0003C6BE File Offset: 0x0003A8BE
	public void FleetSelectedForTargeting(FleetSelectedEvent e)
	{
		base.AttemptSetTarget(e.fleet);
	}
}
