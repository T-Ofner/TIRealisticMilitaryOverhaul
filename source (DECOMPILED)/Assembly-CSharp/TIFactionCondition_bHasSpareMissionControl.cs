using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000095 RID: 149
public class TIFactionCondition_bHasSpareMissionControl : TIFactionCondition
{
	// Token: 0x06000307 RID: 775 RVA: 0x00011D83 File Offset: 0x0000FF83
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000308 RID: 776 RVA: 0x00011D8B File Offset: 0x0000FF8B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.AnyAvailableMissionControl, TIUtilities.GetBoolValue(this.strValue));
	}
}
