using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000045 RID: 69
public class TINationCondition_eHasControlPointOfType : TINationCondition
{
	// Token: 0x06000230 RID: 560 RVA: 0x00010324 File Offset: 0x0000E524
	public override bool PassesCondition(TIGameState state)
	{
		ControlPointType controlPointType;
		Enum.TryParse<ControlPointType>(this.strValue, out controlPointType);
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.GetControlPointOfType(controlPointType) != null, TIUtilities.GetBoolValue(this.strValue));
	}
}
