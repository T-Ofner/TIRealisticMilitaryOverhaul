using System;

// Token: 0x02000117 RID: 279
public abstract class TISpaceBodyCondition : TICondition
{
	// Token: 0x0600045D RID: 1117 RVA: 0x00014E7E File Offset: 0x0001307E
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.spaceBody;
	}
}
