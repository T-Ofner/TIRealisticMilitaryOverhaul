using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002EC RID: 748
public class TIOperationTargeting_Hab : TIOperationTargeting
{
	// Token: 0x06000B5E RID: 2910 RVA: 0x0003DCA8 File Offset: 0x0003BEA8
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIHabState) };
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x0003DCBF File Offset: 0x0003BEBF
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Dropdown;
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x0003DCC2 File Offset: 0x0003BEC2
	public override void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget = null)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		this.fleet = actorState as TISpaceFleetState;
		this.faction = this.fleet.faction;
		this.possibleTargets = operationType.GetPossibleTargets(actorState, defaultTarget);
	}

	// Token: 0x06000B61 RID: 2913 RVA: 0x0003DD00 File Offset: 0x0003BF00
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			base.SetDefaultTarget(forceTarget);
			GameControl.eventManager.TriggerEvent(new TargetHabs(this.fleet), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000B62 RID: 2914 RVA: 0x0003DD58 File Offset: 0x0003BF58
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetHabs(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
		}
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x0003DD94 File Offset: 0x0003BF94
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.AttemptSetTarget(e.hab);
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x0003DDA4 File Offset: 0x0003BFA4
	public override TIGameState GetDefaultTarget()
	{
		if (this.fleet.dockedAtHab)
		{
			TIHabState ref_hab = this.fleet.ref_hab;
			if (((ref_hab != null) ? ref_hab.ref_faction : null) != this.fleet.faction && this.possibleTargets.Contains(this.fleet.ref_hab))
			{
				return this.fleet.ref_hab;
			}
		}
		if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
		{
			return GeneralControlsController.UIOtherSelectedState;
		}
		return this.possibleTargets[0];
	}

	// Token: 0x04000E4B RID: 3659
	private TISpaceFleetState fleet;

	// Token: 0x04000E4C RID: 3660
	private TIFactionState faction;
}
