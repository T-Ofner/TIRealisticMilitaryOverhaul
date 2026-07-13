using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001B3 RID: 435
public class TIMissionCondition_AlienFacilityInNation : TIMissionCondition
{
	// Token: 0x06000639 RID: 1593 RVA: 0x0001C7DB File Offset: 0x0001A9DB
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TINationState ref_nation = possibleTarget.ref_nation;
		if (ref_nation != null && ref_nation.hasAlienFacility)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
