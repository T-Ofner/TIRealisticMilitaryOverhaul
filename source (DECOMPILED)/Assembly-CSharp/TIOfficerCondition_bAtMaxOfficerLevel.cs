using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000130 RID: 304
public class TIOfficerCondition_bAtMaxOfficerLevel : TIOfficerCondition
{
	// Token: 0x06000499 RID: 1177 RVA: 0x0001551A File Offset: 0x0001371A
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x00015522 File Offset: 0x00013722
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_officer != null && TICondition.PassesComparison(this.sign, state.ref_officer.rank >= 3, TIUtilities.GetBoolValue(this.strValue));
	}
}
