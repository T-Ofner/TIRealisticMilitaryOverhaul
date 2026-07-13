using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000138 RID: 312
public class TIArmyCondition_bOccupyingRegion : TIArmyCondition
{
	// Token: 0x060004AF RID: 1199 RVA: 0x0001570B File Offset: 0x0001390B
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x00015713 File Offset: 0x00013913
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_army != null && TICondition.PassesComparison(this.sign, state.ref_army.OccupyingRegion(true), TIUtilities.GetBoolValue(this.strValue));
	}
}
