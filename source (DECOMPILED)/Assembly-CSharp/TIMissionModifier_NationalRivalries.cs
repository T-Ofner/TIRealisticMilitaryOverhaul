using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200024E RID: 590
public class TIMissionModifier_NationalRivalries : TIMissionModifier
{
	// Token: 0x060007A3 RID: 1955 RVA: 0x000244B0 File Offset: 0x000226B0
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState targetNation;
		if (target.isCouncilorState)
		{
			targetNation = TIMissionPhaseState.CouncilorLastKnownLocation(attackingCouncilor.faction, target.ref_councilor).ref_nation;
		}
		else
		{
			targetNation = target.ref_nation;
		}
		if (targetNation != null && targetNation.CountFactionControlPoints(attackingCouncilor.faction, false, true, true) == 0)
		{
			return (float)attackingCouncilor.faction.controlPoints.Count<TIControlPoint>((TIControlPoint x) => x.nation.enemies.Contains(targetNation)) * TemplateManager.global.TIMissionModifier_NationalRivalries_Multiplier;
		}
		return 0f;
	}
}
