using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200013E RID: 318
public class TIArmyCondition_ebArmyType : TIArmyCondition
{
	// Token: 0x060004C0 RID: 1216 RVA: 0x0001589B File Offset: 0x00013A9B
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x000158A4 File Offset: 0x00013AA4
	public override bool PassesCondition(TIGameState state)
	{
		ArmyType armyType = this.strIdx.ToEnum(ArmyType.Human);
		return state.ref_army != null && TICondition.PassesComparison(this.sign, state.ref_army.armyType == armyType, TIUtilities.GetBoolValue(this.strValue));
	}
}
