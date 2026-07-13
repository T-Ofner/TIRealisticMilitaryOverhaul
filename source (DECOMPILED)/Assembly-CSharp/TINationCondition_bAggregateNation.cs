using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000059 RID: 89
public class TINationCondition_bAggregateNation : TINationCondition
{
	// Token: 0x0600025D RID: 605 RVA: 0x000109A9 File Offset: 0x0000EBA9
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600025E RID: 606 RVA: 0x000109B1 File Offset: 0x0000EBB1
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.aggregateNation, TIUtilities.GetBoolValue(this.strValue));
	}
}
