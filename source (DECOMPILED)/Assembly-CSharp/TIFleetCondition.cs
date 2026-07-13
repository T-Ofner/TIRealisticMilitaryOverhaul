using System;

// Token: 0x0200011A RID: 282
public abstract class TIFleetCondition : TICondition
{
	// Token: 0x06000463 RID: 1123 RVA: 0x00014F38 File Offset: 0x00013138
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.fleet;
	}
}
