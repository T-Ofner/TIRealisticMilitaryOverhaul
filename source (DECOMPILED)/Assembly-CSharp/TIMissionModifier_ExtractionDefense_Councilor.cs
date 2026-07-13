using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000214 RID: 532
public class TIMissionModifier_ExtractionDefense_Councilor : TIMissionModifier_StatBased
{
	// Token: 0x170000FC RID: 252
	// (get) Token: 0x06000720 RID: 1824 RVA: 0x00022839 File Offset: 0x00020A39
	public override string displayName
	{
		get
		{
			return string.Format(Loc.T(base.displayName), TIUtilities.GetAttributeString(this.defenderAttribute));
		}
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x00022858 File Offset: 0x00020A58
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState tifactionState;
		if (target == null)
		{
			tifactionState = null;
		}
		else
		{
			TICouncilorState ref_councilor = target.ref_councilor;
			tifactionState = ((ref_councilor != null) ? ref_councilor.detainingFaction : null);
		}
		TIFactionState tifactionState2 = tifactionState;
		float num = 0f;
		if (tifactionState2 != null)
		{
			foreach (TICouncilorState ticouncilorState in tifactionState2.activeCouncilors)
			{
				if (TIMissionPhaseState.CouncilorLastKnownLocation(attackingCouncilor.faction, ticouncilorState) == TIMissionPhaseState.CouncilorLastKnownLocation(attackingCouncilor.faction, target.ref_councilor))
				{
					num += (float)ticouncilorState.GetAttribute(this.defenderAttribute, true, true, true, false, false, false);
				}
			}
		}
		return num;
	}
}
