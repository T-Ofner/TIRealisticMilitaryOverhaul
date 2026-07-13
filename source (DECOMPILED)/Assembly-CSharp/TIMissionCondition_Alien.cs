using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000182 RID: 386
public class TIMissionCondition_Alien : TIMissionCondition
{
	// Token: 0x060005CF RID: 1487 RVA: 0x0001B1B1 File Offset: 0x000193B1
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (councilor.isAlien)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
