using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200012B RID: 299
public class TISpaceShipCondition_bEligibleOfficerTemplates : TISpaceShipCondition
{
	// Token: 0x0600048E RID: 1166 RVA: 0x00015430 File Offset: 0x00013630
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x00015438 File Offset: 0x00013638
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.EligibleFreeOfficerCreationTemplates().Count > 0, TIUtilities.GetBoolValue(this.strValue));
	}
}
