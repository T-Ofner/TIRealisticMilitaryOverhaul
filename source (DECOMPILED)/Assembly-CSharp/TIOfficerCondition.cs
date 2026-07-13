using System;

// Token: 0x0200012C RID: 300
public abstract class TIOfficerCondition : TICondition
{
	// Token: 0x06000491 RID: 1169 RVA: 0x0001547B File Offset: 0x0001367B
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.officer;
	}
}
