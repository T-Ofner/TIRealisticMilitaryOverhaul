using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000141 RID: 321
public class TIArmyCondition_bFactionControlled : TIArmyCondition
{
	// Token: 0x060004CA RID: 1226 RVA: 0x000159E1 File Offset: 0x00013BE1
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x000159E9 File Offset: 0x00013BE9
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_army != null && TICondition.PassesComparison(this.sign, state.ref_army.faction != null, TIUtilities.GetBoolValue(this.strValue));
	}
}
