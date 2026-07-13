using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000133 RID: 307
public class TIOfficerCondition_bOnAHab : TIOfficerCondition
{
	// Token: 0x060004A2 RID: 1186 RVA: 0x000155F4 File Offset: 0x000137F4
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x000155FC File Offset: 0x000137FC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_officer != null && TICondition.PassesComparison(this.sign, TIGameState.Valid(state.ref_officer.hab), TIUtilities.GetBoolValue(this.strValue));
	}
}
