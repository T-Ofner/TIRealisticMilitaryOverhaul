using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000AA RID: 170
public class TIFactionCondition_bProAlien : TIFactionCondition
{
	// Token: 0x0600034A RID: 842 RVA: 0x0001263B File Offset: 0x0001083B
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600034B RID: 843 RVA: 0x00012643 File Offset: 0x00010843
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.proAlien, TIUtilities.GetBoolValue(this.strValue));
	}
}
