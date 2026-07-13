using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000056 RID: 86
public class TINationCondition_bFactionControlled : TINationCondition
{
	// Token: 0x06000254 RID: 596 RVA: 0x0001086A File Offset: 0x0000EA6A
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00010872 File Offset: 0x0000EA72
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.executiveFaction != null, TIUtilities.GetBoolValue(this.strValue));
	}
}
