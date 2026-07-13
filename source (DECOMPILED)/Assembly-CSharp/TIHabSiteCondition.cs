using System;

// Token: 0x02000114 RID: 276
public abstract class TIHabSiteCondition : TICondition
{
	// Token: 0x06000455 RID: 1109 RVA: 0x00014D57 File Offset: 0x00012F57
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.habSite;
	}
}
