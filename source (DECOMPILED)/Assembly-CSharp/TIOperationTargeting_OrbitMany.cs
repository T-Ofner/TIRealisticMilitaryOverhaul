using System;

// Token: 0x020002E7 RID: 743
public class TIOperationTargeting_OrbitMany : TIOperationTargeting_Orbit
{
	// Token: 0x06000B30 RID: 2864 RVA: 0x0003D00B File Offset: 0x0003B20B
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.TwoStage;
	}
}
