using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000054 RID: 84
public class TINationCondition_efMonthlyIPsToPriority : TINationCondition
{
	// Token: 0x17000039 RID: 57
	// (get) Token: 0x0600024F RID: 591 RVA: 0x000107A8 File Offset: 0x0000E9A8
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				TIUtilities.GetPriorityString(this.strIdx.ToEnum(PriorityType.Economy), false),
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000107D8 File Offset: 0x0000E9D8
	public override bool PassesCondition(TIGameState state)
	{
		PriorityType priorityType = this.strIdx.ToEnum(PriorityType.Economy);
		TINationState ref_nation = state.ref_nation;
		return ref_nation != null && TICondition.PassesComparison(this.sign, ref_nation.ControlPointWeightsTotalToPriorityIP(priorityType) * 30.436874f, TIUtilities.GetFloatValue(this.strValue));
	}
}
