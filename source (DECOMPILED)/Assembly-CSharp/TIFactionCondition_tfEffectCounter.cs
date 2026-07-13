using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200009C RID: 156
public class TIFactionCondition_tfEffectCounter : TIFactionCondition
{
	// Token: 0x0600031D RID: 797 RVA: 0x00012024 File Offset: 0x00010224
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x0600031E RID: 798 RVA: 0x0001202C File Offset: 0x0001022C
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				this.strIdx,
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00012050 File Offset: 0x00010250
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, TIEffectsState.SumEffectsModifiers(this.strIdx.ToEnum(Context.None), state.ref_faction, 0f, null), TIUtilities.GetFloatValue(this.strValue));
	}
}
