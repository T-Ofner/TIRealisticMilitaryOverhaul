using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200018D RID: 397
public class TIMissionCondition_TargetNearby : TIMissionCondition
{
	// Token: 0x060005E8 RID: 1512 RVA: 0x0001B534 File Offset: 0x00019734
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!(TIUtilities.ObjectToSupraLocation(possibleTarget) == TIUtilities.ObjectToSupraLocation(councilor)))
		{
			return base.GetType().Name;
		}
		string text;
		if (councilor.ValidDestination(TIUtilities.ObjectToExactLocation(possibleTarget), out text))
		{
			return "_Pass";
		}
		return text;
	}
}
