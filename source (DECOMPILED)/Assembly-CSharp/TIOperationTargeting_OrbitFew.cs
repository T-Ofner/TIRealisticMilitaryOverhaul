using System;

// Token: 0x020002E6 RID: 742
public class TIOperationTargeting_OrbitFew : TIOperationTargeting_Orbit
{
	// Token: 0x06000B2E RID: 2862 RVA: 0x0003D000 File Offset: 0x0003B200
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Dropdown;
	}
}
