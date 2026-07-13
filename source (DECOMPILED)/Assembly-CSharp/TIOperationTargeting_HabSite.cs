using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002E8 RID: 744
public class TIOperationTargeting_HabSite : TIOperationTargeting
{
	// Token: 0x06000B32 RID: 2866 RVA: 0x0003D016 File Offset: 0x0003B216
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIHabSiteState) };
	}

	// Token: 0x06000B33 RID: 2867 RVA: 0x0003D02D File Offset: 0x0003B22D
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.TwoStage;
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x0003D030 File Offset: 0x0003B230
	public override void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget = null)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		this.faction = actorState.ref_faction;
		if (actorState.isSpaceFleetState)
		{
			this.fleet = actorState.ref_fleet;
			this.spaceBody = this.fleet.barycenter.ref_spaceBody;
		}
		else
		{
			this.spaceBody = defaultTarget.ref_spaceBody;
		}
		this.possibleTargets = operationType.GetPossibleTargets(actorState, defaultTarget);
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x0003D09D File Offset: 0x0003B29D
	private void HabSiteSelectedForTargeting(HabSiteSelectedEvent e)
	{
		base.AttemptSetTarget(e.habSite);
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x0003D0AC File Offset: 0x0003B2AC
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			base.SetDefaultTarget(forceTarget);
			GameControl.eventManager.TriggerEvent(new TargetHabSites(this.actorState, this.spaceBody), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<HabSiteSelectedEvent>(new EventManager.EventDelegate<HabSiteSelectedEvent>(this.HabSiteSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x0003D10C File Offset: 0x0003B30C
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetHabSites(this.faction), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<HabSiteSelectedEvent>(new EventManager.EventDelegate<HabSiteSelectedEvent>(this.HabSiteSelectedForTargeting), null);
		}
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x0003D159 File Offset: 0x0003B359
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

	// Token: 0x04000E40 RID: 3648
	private TISpaceBodyState spaceBody;

	// Token: 0x04000E41 RID: 3649
	private TIFactionState faction;

	// Token: 0x04000E42 RID: 3650
	private TISpaceFleetState fleet;
}
