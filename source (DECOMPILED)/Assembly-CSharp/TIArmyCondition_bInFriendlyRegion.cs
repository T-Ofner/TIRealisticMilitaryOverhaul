using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200013A RID: 314
public class TIArmyCondition_bInFriendlyRegion : TIArmyCondition
{
	// Token: 0x060004B5 RID: 1205 RVA: 0x00015793 File Offset: 0x00013993
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0001579B File Offset: 0x0001399B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_army != null && TICondition.PassesComparison(this.sign, state.ref_army.InFriendlyRegion, TIUtilities.GetBoolValue(this.strValue));
	}
}
