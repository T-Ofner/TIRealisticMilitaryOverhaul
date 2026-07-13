using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002DA RID: 730
public class TIOperationTargeting_Self : TIOperationTargeting
{
	// Token: 0x06000ADD RID: 2781 RVA: 0x0003C5A1 File Offset: 0x0003A7A1
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Self;
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x0003C5A4 File Offset: 0x0003A7A4
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIGameState) };
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x0003C5BB File Offset: 0x0003A7BB
	public override void Activate(TIGameState forceTarget = null)
	{
		base.SetActivation(this);
		base.AttemptSetTarget(this.GetDefaultTarget());
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x0003C5D0 File Offset: 0x0003A7D0
	public override TIGameState GetDefaultTarget()
	{
		return this.actorState;
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x0003C5D8 File Offset: 0x0003A7D8
	public override void Shutdown()
	{
		base.SetShutdown();
	}
}
