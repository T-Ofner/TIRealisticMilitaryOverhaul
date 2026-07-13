using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000DB RID: 219
public class TICouncilorCondition_bHasTraitGrouping : TICouncilorCondition
{
	// Token: 0x060003C9 RID: 969 RVA: 0x00013959 File Offset: 0x00011B59
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x060003CA RID: 970 RVA: 0x00013964 File Offset: 0x00011B64
	public override List<string> descriptionParams
	{
		get
		{
			List<string> list = new List<string>(1);
			list.Add(string.Join(", ", from x in TICouncilorState.GetAllTraitsOfGrouping(TIUtilities.GetIntValue(this.strIdx))
				select x.displayName));
			return list;
		}
	}

	// Token: 0x060003CB RID: 971 RVA: 0x000139BC File Offset: 0x00011BBC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.GetTraitGrouping(TIUtilities.GetIntValue(this.strIdx)) != null, TIUtilities.GetBoolValue(this.strValue));
	}
}
