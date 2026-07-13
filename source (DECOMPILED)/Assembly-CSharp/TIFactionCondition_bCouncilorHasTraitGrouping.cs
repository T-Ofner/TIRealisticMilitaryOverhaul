using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A4 RID: 164
public class TIFactionCondition_bCouncilorHasTraitGrouping : TIFactionCondition
{
	// Token: 0x06000335 RID: 821 RVA: 0x0001232E File Offset: 0x0001052E
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000336 RID: 822 RVA: 0x00012338 File Offset: 0x00010538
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

	// Token: 0x06000337 RID: 823 RVA: 0x00012390 File Offset: 0x00010590
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.councilors.Any<TICouncilorState>((TICouncilorState x) => x.GetTraitGrouping(TIUtilities.GetIntValue(this.strIdx)) != null), TIUtilities.GetBoolValue(this.strValue));
	}
}
