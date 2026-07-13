using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000203 RID: 515
public class TIMissionModifier_AttackerUnrestIdeology : TIMissionModifier
{
	// Token: 0x060006FA RID: 1786 RVA: 0x00021D24 File Offset: 0x0001FF24
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		TIFactionState ref_faction = attackingCouncilor.ref_faction;
		if (tinationState != null)
		{
			int councilUnrestAttempts = tinationState.GetCouncilUnrestAttempts(ref_faction);
			if (councilUnrestAttempts > 0)
			{
				return (float)councilUnrestAttempts;
			}
		}
		return 0f;
	}
}
