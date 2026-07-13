using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000183 RID: 387
public class TIMissionCondition_AlienOrProxy : TIMissionCondition
{
	// Token: 0x060005D1 RID: 1489 RVA: 0x0001B1D4 File Offset: 0x000193D4
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!councilor.isAlien)
		{
			TIFactionState ref_faction = councilor.ref_faction;
			if (ref_faction == null || !ref_faction.IsAlienProxy)
			{
				return base.GetType().Name;
			}
		}
		return "_Pass";
	}
}
