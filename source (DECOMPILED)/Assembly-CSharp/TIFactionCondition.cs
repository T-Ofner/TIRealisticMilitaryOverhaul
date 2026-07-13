using System;

// Token: 0x0200008B RID: 139
public abstract class TIFactionCondition : TICondition
{
	// Token: 0x060002E3 RID: 739 RVA: 0x00011914 File Offset: 0x0000FB14
	public override ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.faction;
	}
}
