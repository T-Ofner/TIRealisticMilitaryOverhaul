using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002E5 RID: 741
public abstract class TIOperationTargeting_Orbit : TIOperationTargeting
{
	// Token: 0x06000B27 RID: 2855 RVA: 0x0003CE8F File Offset: 0x0003B08F
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIOrbitState) };
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x0003CEA6 File Offset: 0x0003B0A6
	public override void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		this.barycenter = ((defaultTarget != null) ? defaultTarget.ref_naturalSpaceObject : null) ?? actorState.ref_naturalSpaceObject;
		this.possibleTargets = operationType.GetPossibleTargets(actorState, defaultTarget);
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x0003CEE0 File Offset: 0x0003B0E0
	public void OrbitSelectedForTargeting(OrbitSelectedEvent e)
	{
		if (this.possibleTargets.Contains(e.orbit))
		{
			this.currentTarget = e.orbit;
			GameControl.eventManager.TriggerEvent(new OperationTargettedEvent(this.currentTarget, this.actorState), null, Array.Empty<object>());
		}
	}

	// Token: 0x06000B2A RID: 2858 RVA: 0x0003CF30 File Offset: 0x0003B130
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			base.SetDefaultTarget(forceTarget ?? this.GetDefaultTarget());
			GameControl.eventManager.TriggerEvent(new TargetOrbits(this.actorState, this.barycenter), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<OrbitSelectedEvent>(new EventManager.EventDelegate<OrbitSelectedEvent>(this.OrbitSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000B2B RID: 2859 RVA: 0x0003CF98 File Offset: 0x0003B198
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetOrbits(this.actorState.ref_faction), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<OrbitSelectedEvent>(new EventManager.EventDelegate<OrbitSelectedEvent>(this.OrbitSelectedForTargeting), null);
		}
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x0003CFEA File Offset: 0x0003B1EA
	public override TIGameState GetDefaultTarget()
	{
		return this.possibleTargets[0];
	}

	// Token: 0x04000E3F RID: 3647
	private TISpaceObjectState barycenter;
}
