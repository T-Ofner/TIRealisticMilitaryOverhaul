using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200020F RID: 527
public class TIMissionModifier_numDefendedControlPoints : TIMissionModifier
{
	// Token: 0x06000715 RID: 1813 RVA: 0x000225A0 File Offset: 0x000207A0
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState;
		if (target.isCouncilorState)
		{
			tinationState = TIMissionPhaseState.CouncilorLastKnownLocation(attackingCouncilor.faction, target.ref_councilor).ref_nation;
		}
		else
		{
			tinationState = target.ref_nation;
		}
		return (float)tinationState.controlPoints.Where<TIControlPoint>((TIControlPoint x) => x.defended).Count<TIControlPoint>();
	}
}
