using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000057 RID: 87
public class TINationCondition_bIsAlienNation : TINationCondition
{
	// Token: 0x06000257 RID: 599 RVA: 0x000108B3 File Offset: 0x0000EAB3
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000258 RID: 600 RVA: 0x000108BB File Offset: 0x0000EABB
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.alienNation, TIUtilities.GetBoolValue(this.strValue));
	}
}
