using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200013B RID: 315
public class TIArmyCondition_bIsAttacking : TIArmyCondition
{
	// Token: 0x060004B8 RID: 1208 RVA: 0x000157D6 File Offset: 0x000139D6
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x000157DE File Offset: 0x000139DE
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_army != null && TICondition.PassesComparison(this.sign, state.ref_army.IsAttacking(), TIUtilities.GetBoolValue(this.strValue));
	}
}
