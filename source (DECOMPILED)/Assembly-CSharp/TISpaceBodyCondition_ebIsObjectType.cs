using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000118 RID: 280
public class TISpaceBodyCondition_ebIsObjectType : TISpaceBodyCondition
{
	// Token: 0x0600045F RID: 1119 RVA: 0x00014E8C File Offset: 0x0001308C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_spaceBody != null && TICondition.PassesComparison(this.sign, state.ref_spaceBody.objectType == this.strIdx.ToEnum(SpaceObjectType.None), TIUtilities.GetBoolValue(this.strValue));
	}
}
