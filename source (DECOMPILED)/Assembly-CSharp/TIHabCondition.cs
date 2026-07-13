using System;

// Token: 0x020000EB RID: 235
public abstract class TIHabCondition : TICondition
{
	// Token: 0x060003F8 RID: 1016 RVA: 0x00014032 File Offset: 0x00012232
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.hab;
	}
}
