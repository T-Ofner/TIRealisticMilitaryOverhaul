using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000053 RID: 83
public class TINationCondition_efPriority : TINationCondition
{
	// Token: 0x17000038 RID: 56
	// (get) Token: 0x0600024C RID: 588 RVA: 0x00010726 File Offset: 0x0000E926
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

	// Token: 0x0600024D RID: 589 RVA: 0x00010754 File Offset: 0x0000E954
	public override bool PassesCondition(TIGameState state)
	{
		PriorityType priorityType = this.strIdx.ToEnum(PriorityType.Economy);
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.percentWeighttoPriority(priorityType), TIUtilities.GetFloatValue(this.strValue));
	}
}
