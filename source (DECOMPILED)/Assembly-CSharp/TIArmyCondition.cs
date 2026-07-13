using System;

// Token: 0x02000135 RID: 309
public abstract class TIArmyCondition : TICondition
{
	// Token: 0x060004A8 RID: 1192 RVA: 0x0001569F File Offset: 0x0001389F
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.army;
	}
}
