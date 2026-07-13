using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000AB RID: 171
public class TIFactionCondition_bAntiAlien : TIFactionCondition
{
	// Token: 0x0600034D RID: 845 RVA: 0x0001267E File Offset: 0x0001087E
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600034E RID: 846 RVA: 0x00012686 File Offset: 0x00010886
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.antiAlien, TIUtilities.GetBoolValue(this.strValue));
	}
}
