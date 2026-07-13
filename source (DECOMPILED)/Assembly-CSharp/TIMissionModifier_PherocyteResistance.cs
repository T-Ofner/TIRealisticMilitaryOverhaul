using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000248 RID: 584
public class TIMissionModifier_PherocyteResistance : TIMissionModifier_HideInCodex
{
	// Token: 0x06000793 RID: 1939 RVA: 0x000242CD File Offset: 0x000224CD
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.completedProjects.Contains(TemplateManager.Find<TIProjectTemplate>("Project_PherocyteResistance", false));
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x000242E5 File Offset: 0x000224E5
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.ref_faction != null && attackingCouncilor.isAlien)
		{
			return TIEffectsState.SumEffectsModifiers(Context.PherocyteResistance, target.ref_faction, 0f, null);
		}
		return 0f;
	}
}
