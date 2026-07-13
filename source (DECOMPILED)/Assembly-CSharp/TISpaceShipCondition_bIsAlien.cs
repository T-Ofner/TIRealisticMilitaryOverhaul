using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000121 RID: 289
public class TISpaceShipCondition_bIsAlien : TISpaceShipCondition
{
	// Token: 0x06000471 RID: 1137 RVA: 0x0001503C File Offset: 0x0001323C
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x00015044 File Offset: 0x00013244
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.isAlien || state.ref_ship.faction.IsAlienFaction, TIUtilities.GetBoolValue(this.strValue));
	}
}
