using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200005C RID: 92
public class TINationCondition_bSpaceflightProgram : TINationCondition
{
	// Token: 0x06000266 RID: 614 RVA: 0x00010ACA File Offset: 0x0000ECCA
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00010AD2 File Offset: 0x0000ECD2
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.spaceFlightProgram, TIUtilities.GetBoolValue(this.strValue));
	}
}
