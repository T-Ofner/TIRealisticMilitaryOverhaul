using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002EA RID: 746
public class TIOperationTargeting_BaseHabSite : TIOperationTargeting
{
	// Token: 0x06000B47 RID: 2887 RVA: 0x0003D7C3 File Offset: 0x0003B9C3
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.TwoStage;
	}

	// Token: 0x06000B48 RID: 2888 RVA: 0x0003D7C6 File Offset: 0x0003B9C6
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TIHabSiteState),
			typeof(TIHabState)
		};
	}

	// Token: 0x06000B49 RID: 2889 RVA: 0x0003D7F0 File Offset: 0x0003B9F0
	public override void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget = null)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		this.fleet = actorState as TISpaceFleetState;
		this.faction = this.fleet.faction;
		this.spaceBody = this.fleet.barycenter as TISpaceBodyState;
		this.possibleTargets = operationType.GetPossibleTargets(actorState, defaultTarget);
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x0003D84C File Offset: 0x0003BA4C
	private void HabSiteSelectedForTargeting(HabSiteSelectedEvent e)
	{
		base.AttemptSetTarget(e.habSite);
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x0003D85A File Offset: 0x0003BA5A
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.AttemptSetTarget(e.hab);
	}

	// Token: 0x06000B4C RID: 2892 RVA: 0x0003D868 File Offset: 0x0003BA68
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			base.SetDefaultTarget(forceTarget);
			GameControl.eventManager.TriggerEvent(new TargetHabSites(this.actorState, this.spaceBody), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<HabSiteSelectedEvent>(new EventManager.EventDelegate<HabSiteSelectedEvent>(this.HabSiteSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000B4D RID: 2893 RVA: 0x0003D8E0 File Offset: 0x0003BAE0
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetHabSites(this.faction), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<HabSiteSelectedEvent>(new EventManager.EventDelegate<HabSiteSelectedEvent>(this.HabSiteSelectedForTargeting), null);
		}
	}

	// Token: 0x06000B4E RID: 2894 RVA: 0x0003D944 File Offset: 0x0003BB44
	public override TIGameState GetDefaultTarget()
	{
		if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
		{
			return GeneralControlsController.UIOtherSelectedState;
		}
		return this.possibleTargets[0];
	}

	// Token: 0x04000E45 RID: 3653
	private TISpaceBodyState spaceBody;

	// Token: 0x04000E46 RID: 3654
	private TIFactionState faction;

	// Token: 0x04000E47 RID: 3655
	private TISpaceFleetState fleet;
}
