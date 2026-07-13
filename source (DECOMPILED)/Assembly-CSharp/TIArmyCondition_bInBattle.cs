using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000137 RID: 311
public class TIArmyCondition_bInBattle : TIArmyCondition
{
	// Token: 0x060004AC RID: 1196 RVA: 0x000156C8 File Offset: 0x000138C8
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x000156D0 File Offset: 0x000138D0
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_army != null && TICondition.PassesComparison(this.sign, state.ref_army.InBattleWithArmies(), TIUtilities.GetBoolValue(this.strValue));
	}
}
