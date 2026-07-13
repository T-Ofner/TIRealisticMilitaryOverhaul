using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F7 RID: 247
public class TIHabCondition_iMineTier : TIHabCondition_Numeric
{
	// Token: 0x06000414 RID: 1044 RVA: 0x00014334 File Offset: 0x00012534
	public override bool PassesCondition(TIGameState state)
	{
		if (state.ref_hab != null)
		{
			ConditionSign sign = this.sign;
			TIHabModuleState mine = state.ref_hab.mine;
			int? num;
			if (mine == null)
			{
				num = null;
			}
			else
			{
				TIHabModuleTemplate moduleTemplate = mine.moduleTemplate;
				num = ((moduleTemplate != null) ? new int?(moduleTemplate.tier) : null);
			}
			int? num2 = num;
			return TICondition.PassesComparison(sign, num2.GetValueOrDefault(), TIUtilities.GetIntValue(this.strValue));
		}
		return false;
	}
}
