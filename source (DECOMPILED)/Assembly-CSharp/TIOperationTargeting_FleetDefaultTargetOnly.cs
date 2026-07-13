using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002E3 RID: 739
public class TIOperationTargeting_FleetDefaultTargetOnly : TIOperationTargeting
{
	// Token: 0x06000B19 RID: 2841 RVA: 0x0003CD7F File Offset: 0x0003AF7F
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIGameState) };
	}

	// Token: 0x06000B1A RID: 2842 RVA: 0x0003CD96 File Offset: 0x0003AF96
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Standard;
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x0003CD9C File Offset: 0x0003AF9C
	public override void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget = null)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		TISpaceFleetState tispaceFleetState = actorState as TISpaceFleetState;
		this.possibleTargets = operationType.GetPossibleTargets(tispaceFleetState, null);
		base.AttemptSetTarget(this.possibleTargets[0]);
	}

	// Token: 0x06000B1C RID: 2844 RVA: 0x0003CDDE File Offset: 0x0003AFDE
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
		}
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x0003CDEF File Offset: 0x0003AFEF
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
		}
	}

	// Token: 0x06000B1E RID: 2846 RVA: 0x0003CDFF File Offset: 0x0003AFFF
	public override TIGameState GetDefaultTarget()
	{
		return this.possibleTargets[0];
	}
}
