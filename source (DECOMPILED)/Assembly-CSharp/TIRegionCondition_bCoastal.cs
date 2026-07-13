using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200006B RID: 107
public class TIRegionCondition_bCoastal : TIRegionCondition
{
	// Token: 0x0600028F RID: 655 RVA: 0x00010F3E File Offset: 0x0000F13E
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00010F46 File Offset: 0x0000F146
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.isCoastal, TIUtilities.GetBoolValue(this.strValue));
	}
}
