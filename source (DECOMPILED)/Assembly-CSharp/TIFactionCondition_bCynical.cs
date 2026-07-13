using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000AC RID: 172
public class TIFactionCondition_bCynical : TIFactionCondition
{
	// Token: 0x06000350 RID: 848 RVA: 0x000126C1 File Offset: 0x000108C1
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000351 RID: 849 RVA: 0x000126C9 File Offset: 0x000108C9
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.cynical, TIUtilities.GetBoolValue(this.strValue));
	}
}
