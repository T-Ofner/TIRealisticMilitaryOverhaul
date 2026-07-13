using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000119 RID: 281
public class TISpaceBodyCondition_tbSunOrbitingObject : TISpaceBodyCondition
{
	// Token: 0x06000461 RID: 1121 RVA: 0x00014EE0 File Offset: 0x000130E0
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_spaceBody != null && TICondition.PassesComparison(this.sign, state.ref_spaceBody.GetSunOrbitingRelatedObject.template == TIUtilities.GetTemplateValue<TINaturalSpaceObjectTemplate>(this.strIdx), TIUtilities.GetBoolValue(this.strValue));
	}
}
