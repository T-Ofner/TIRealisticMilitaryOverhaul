using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000CF RID: 207
public class TIGlobalCondition_bDummyCondition : TIGlobalCondition
{
	// Token: 0x060003A5 RID: 933 RVA: 0x000132D0 File Offset: 0x000114D0
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x000132D8 File Offset: 0x000114D8
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, true, TIUtilities.GetBoolValue(this.strValue));
	}
}
