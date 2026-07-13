using System;

// Token: 0x020000BA RID: 186
public abstract class TIGlobalCondition : TICondition
{
	// Token: 0x06000379 RID: 889 RVA: 0x00012D1A File Offset: 0x00010F1A
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.global;
	}
}
