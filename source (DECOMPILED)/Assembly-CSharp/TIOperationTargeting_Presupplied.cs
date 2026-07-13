using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002E4 RID: 740
public class TIOperationTargeting_Presupplied : TIOperationTargeting
{
	// Token: 0x06000B20 RID: 2848 RVA: 0x0003CE15 File Offset: 0x0003B015
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIGameState) };
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x0003CE2C File Offset: 0x0003B02C
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Standard;
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x0003CE2F File Offset: 0x0003B02F
	public override void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget = null)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		this.possibleTargets = new List<TIGameState> { defaultTarget };
		base.AttemptSetTarget(defaultTarget);
	}

	// Token: 0x06000B23 RID: 2851 RVA: 0x0003CE58 File Offset: 0x0003B058
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
		}
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x0003CE69 File Offset: 0x0003B069
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
		}
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x0003CE79 File Offset: 0x0003B079
	public override TIGameState GetDefaultTarget()
	{
		return this.possibleTargets[0];
	}
}
