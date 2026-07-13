using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000112 RID: 274
public class TINaturalSpaceObjectCondition_fSemiMajorAxis_AU : TINaturalSpaceObjectCondition
{
	// Token: 0x06000451 RID: 1105 RVA: 0x00014CD7 File Offset: 0x00012ED7
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_naturalSpaceObject != null && TICondition.PassesComparison(this.sign, state.ref_naturalSpaceObject.semiMajorAxis_AU, (double)TIUtilities.GetFloatValue(this.strValue));
	}
}
