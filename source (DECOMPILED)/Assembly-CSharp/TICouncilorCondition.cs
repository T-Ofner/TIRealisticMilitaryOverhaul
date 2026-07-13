using System;

// Token: 0x020000D0 RID: 208
public abstract class TICouncilorCondition : TICondition
{
	// Token: 0x060003A8 RID: 936 RVA: 0x000132F9 File Offset: 0x000114F9
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.councilor;
	}
}
