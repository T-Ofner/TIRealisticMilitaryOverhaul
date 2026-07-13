using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000AD RID: 173
public class TIFactionCondition_bBelievers : TIFactionCondition
{
	// Token: 0x06000353 RID: 851 RVA: 0x00012704 File Offset: 0x00010904
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000354 RID: 852 RVA: 0x0001270C File Offset: 0x0001090C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.believers, TIUtilities.GetBoolValue(this.strValue));
	}
}
