using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200020D RID: 525
public class TIMissionModifier_DisabledControlPoint : TIMissionModifier
{
	// Token: 0x06000711 RID: 1809 RVA: 0x0002245C File Offset: 0x0002065C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		if (target.isControlPointState && target.ref_controlPoint.benefitsDisabled)
		{
			num = TemplateManager.global.TIMissionModifier_DisabledControlPoint;
			foreach (TIControlPoint ticontrolPoint in target.ref_nation.controlPoints)
			{
				if (ticontrolPoint != target && ticontrolPoint.ref_faction == target.ref_faction && ticontrolPoint.benefitsDisabled)
				{
					num += TemplateManager.global.TIMissionModifier_AdditionalDisabledControlPoints;
				}
			}
		}
		return num;
	}
}
