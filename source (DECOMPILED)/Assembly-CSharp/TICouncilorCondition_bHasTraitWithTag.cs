using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000DC RID: 220
public class TICouncilorCondition_bHasTraitWithTag : TICouncilorCondition
{
	// Token: 0x060003CD RID: 973 RVA: 0x00013A10 File Offset: 0x00011C10
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x060003CE RID: 974 RVA: 0x00013A18 File Offset: 0x00011C18
	public override List<string> descriptionParams
	{
		get
		{
			List<string> list = new List<string>(1);
			list.Add(TIUtilities.ConstructTextList((from x in TICouncilorState.GetAllTraitsWithTag(this.strIdx)
				select x.displayName).ToList<string>(), true, false));
			return list;
		}
	}

	// Token: 0x060003CF RID: 975 RVA: 0x00013A6C File Offset: 0x00011C6C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.HasTraitWithTag(this.strIdx), TIUtilities.GetBoolValue(this.strValue));
	}
}
