using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200010D RID: 269
public class TIHabCondition_bHasSpecialRule : TIHabCondition
{
	// Token: 0x06000443 RID: 1091 RVA: 0x00014A9A File Offset: 0x00012C9A
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x06000444 RID: 1092 RVA: 0x00014AA4 File Offset: 0x00012CA4
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { Loc.T(new StringBuilder("HabModuleSpecialRule.").Append(this.strIdx.ToEnum(HabModuleSpecialRule.none).ToString()).ToString(), new object[] { "X", "X%", "X" }) };
		}
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x00014B10 File Offset: 0x00012D10
	public override bool PassesCondition(TIGameState state)
	{
		HabModuleSpecialRule habModuleSpecialRule = this.strIdx.ToEnum(HabModuleSpecialRule.none);
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.ActiveSpecialAbilities(state.ref_faction).Contains(habModuleSpecialRule), TIUtilities.GetBoolValue(this.strValue));
	}
}
