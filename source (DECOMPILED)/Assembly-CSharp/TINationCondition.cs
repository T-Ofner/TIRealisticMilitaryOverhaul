using System;

// Token: 0x02000035 RID: 53
public abstract class TINationCondition : TICondition
{
	// Token: 0x06000204 RID: 516 RVA: 0x0000FECA File Offset: 0x0000E0CA
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.nation;
	}
}
