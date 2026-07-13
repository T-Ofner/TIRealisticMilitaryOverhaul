using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200018F RID: 399
public class TIMissionCondition_CouncilorOnEarth : TIMissionCondition
{
	// Token: 0x060005EC RID: 1516 RVA: 0x0001B710 File Offset: 0x00019910
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (councilor.OnEarth)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
