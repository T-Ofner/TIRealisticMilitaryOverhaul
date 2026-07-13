using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000254 RID: 596
public class TIMissionModifier_ConditionalEnthrallDefendedPoint : TIMissionModifier_HideInCodex
{
	// Token: 0x060007B0 RID: 1968 RVA: 0x0002464B File Offset: 0x0002284B
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.completedProjects.Contains(TemplateManager.Find<TIProjectTemplate>("Project_TheirMethods", false));
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x00024664 File Offset: 0x00022864
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		if (target.isControlPointState && target.ref_controlPoint.defended)
		{
			num = TemplateManager.global.TIMissionModifier_DefendedAssetConditionalAliens;
		}
		else if (target.isHabState && target.ref_hab.coreDefended)
		{
			num = TemplateManager.global.TIMissionModifier_DefendedAssetConditionalAliens;
		}
		return num;
	}
}
