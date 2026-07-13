using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000192 RID: 402
public class TIMissionCondition_CanTransfer : TIMissionCondition
{
	// Token: 0x060005F2 RID: 1522 RVA: 0x0001B86C File Offset: 0x00019A6C
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		string text;
		if (!councilor.ValidDestination(TIUtilities.ObjectToExactLocation(possibleTarget), out text))
		{
			return text;
		}
		if (councilor.location != possibleTarget && (councilor.location.ref_habSite != null || councilor.location.ref_orbit != null))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
