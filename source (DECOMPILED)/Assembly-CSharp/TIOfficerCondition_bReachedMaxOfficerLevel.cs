using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000131 RID: 305
public class TIOfficerCondition_bReachedMaxOfficerLevel : TIOfficerCondition
{
	// Token: 0x0600049C RID: 1180 RVA: 0x00015563 File Offset: 0x00013763
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x0001556B File Offset: 0x0001376B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_officer != null && TICondition.PassesComparison(this.sign, state.ref_officer.maxRank >= 3, TIUtilities.GetBoolValue(this.strValue));
	}
}
