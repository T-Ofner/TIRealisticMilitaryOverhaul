using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200010E RID: 270
public class TIHabCondition_bUnderConstruction : TIHabCondition
{
	// Token: 0x06000447 RID: 1095 RVA: 0x00014B6F File Offset: 0x00012D6F
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000448 RID: 1096 RVA: 0x00014B77 File Offset: 0x00012D77
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.CompletedModules().Count == 0, TIUtilities.GetBoolValue(this.strValue));
	}
}
