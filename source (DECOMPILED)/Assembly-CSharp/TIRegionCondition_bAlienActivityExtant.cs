using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000089 RID: 137
public class TIRegionCondition_bAlienActivityExtant : TIRegionCondition
{
	// Token: 0x060002DE RID: 734 RVA: 0x000117CD File Offset: 0x0000F9CD
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060002DF RID: 735 RVA: 0x000117D5 File Offset: 0x0000F9D5
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.alienActivity.Extant(), TIUtilities.GetBoolValue(this.strValue));
	}
}
