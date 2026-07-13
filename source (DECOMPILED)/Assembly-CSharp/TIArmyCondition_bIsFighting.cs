using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000139 RID: 313
public class TIArmyCondition_bIsFighting : TIArmyCondition
{
	// Token: 0x060004B2 RID: 1202 RVA: 0x0001574F File Offset: 0x0001394F
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x00015757 File Offset: 0x00013957
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_army != null && TICondition.PassesComparison(this.sign, state.ref_army.IsFighting(false), TIUtilities.GetBoolValue(this.strValue));
	}
}
