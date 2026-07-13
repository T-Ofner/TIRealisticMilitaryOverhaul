using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000127 RID: 295
public class TISpaceShipCondition_bLaserBonusPower : TISpaceShipCondition
{
	// Token: 0x06000484 RID: 1156 RVA: 0x000152EB File Offset: 0x000134EB
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x000152F3 File Offset: 0x000134F3
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.GetLaserBonusPower_MJ() > 0f, TIUtilities.GetBoolValue(this.strValue));
	}
}
