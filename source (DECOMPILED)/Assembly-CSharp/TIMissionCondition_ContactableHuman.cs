using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001B2 RID: 434
public class TIMissionCondition_ContactableHuman : TIMissionCondition
{
	// Token: 0x06000637 RID: 1591 RVA: 0x0001C76C File Offset: 0x0001A96C
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isCouncilorState && possibleTarget.ref_councilor.isHuman && possibleTarget.ref_councilor.faction != null && councilor.faction.HasIntelOnCouncilorBasicData(possibleTarget.ref_councilor) && TIEffectsState.CheckForAnyEffectInContext(Context.AlienRelationsEstablished, possibleTarget.ref_faction))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
