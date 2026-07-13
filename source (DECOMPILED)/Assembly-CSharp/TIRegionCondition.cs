using System;

// Token: 0x02000068 RID: 104
public abstract class TIRegionCondition : TICondition
{
	// Token: 0x06000289 RID: 649 RVA: 0x00010EED File Offset: 0x0000F0ED
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.region;
	}
}
