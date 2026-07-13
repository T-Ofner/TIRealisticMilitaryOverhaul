using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000181 RID: 385
public class TIMissionCondition_Human : TIMissionCondition
{
	// Token: 0x060005CD RID: 1485 RVA: 0x0001B18E File Offset: 0x0001938E
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (councilor.isHuman)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
