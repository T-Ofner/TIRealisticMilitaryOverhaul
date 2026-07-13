using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000227 RID: 551
public class TIMissionModifier_AliensRemoved : TIMissionModifier_HideInCodex
{
	// Token: 0x06000748 RID: 1864 RVA: 0x00022F91 File Offset: 0x00021191
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.aliensRemoved > 0;
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x00022F9C File Offset: 0x0002119C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.ref_faction.IsAlienFaction)
		{
			return (float)attackingCouncilor.faction.aliensRemoved * TemplateManager.global.TIMissionModifier_AliensRemoved_Scaling;
		}
		return 0f;
	}
}
