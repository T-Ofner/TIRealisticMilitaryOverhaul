using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A9 RID: 169
public class TIFactionCondition_bExtremist : TIFactionCondition
{
	// Token: 0x06000347 RID: 839 RVA: 0x000125F8 File Offset: 0x000107F8
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000348 RID: 840 RVA: 0x00012600 File Offset: 0x00010800
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.extremist, TIUtilities.GetBoolValue(this.strValue));
	}
}
