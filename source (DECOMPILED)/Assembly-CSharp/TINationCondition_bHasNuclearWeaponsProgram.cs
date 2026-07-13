using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000051 RID: 81
public class TINationCondition_bHasNuclearWeaponsProgram : TINationCondition
{
	// Token: 0x06000248 RID: 584 RVA: 0x00010680 File Offset: 0x0000E880
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.nuclearProgram, TIUtilities.GetBoolValue(this.strValue));
	}
}
