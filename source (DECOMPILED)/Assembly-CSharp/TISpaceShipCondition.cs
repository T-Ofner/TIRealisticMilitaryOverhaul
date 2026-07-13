using System;

// Token: 0x0200011F RID: 287
public abstract class TISpaceShipCondition : TICondition
{
	// Token: 0x0600046D RID: 1133 RVA: 0x00015013 File Offset: 0x00013213
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.ship;
	}
}
