using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000116 RID: 278
public class TIHabSiteCondition_bIcequakes : TIHabSiteCondition
{
	// Token: 0x0600045B RID: 1115 RVA: 0x00014DD0 File Offset: 0x00012FD0
	public override bool PassesCondition(TIGameState state)
	{
		bool flag = state.ref_habSite.miningProfile == TIUtilities.GetTemplateValue<TIMiningProfileTemplate>("IcyPlanetoidMine") || state.ref_habSite.miningProfile == TIUtilities.GetTemplateValue<TIMiningProfileTemplate>("GanymedeanMine");
		TISpaceObjectState getSunOrbitingRelatedObject = state.ref_naturalSpaceObject.GetSunOrbitingRelatedObject;
		bool flag2 = false;
		if (getSunOrbitingRelatedObject != null)
		{
			TISpaceBodyTemplate tispaceBodyTemplate = TemplateManager.Find<TISpaceBodyTemplate>(getSunOrbitingRelatedObject.templateName, false);
			if (tispaceBodyTemplate != null && tispaceBodyTemplate.atmosphereSurfaceDensity_kgpm3 > 0.0)
			{
				flag2 = true;
			}
		}
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, flag && flag2, TIUtilities.GetBoolValue(this.strValue));
	}
}
