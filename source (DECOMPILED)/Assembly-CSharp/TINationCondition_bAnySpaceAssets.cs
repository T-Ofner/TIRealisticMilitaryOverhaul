using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200005D RID: 93
public class TINationCondition_bAnySpaceAssets : TINationCondition
{
	// Token: 0x06000269 RID: 617 RVA: 0x00010B0D File Offset: 0x0000ED0D
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00010B18 File Offset: 0x0000ED18
	public override bool PassesCondition(TIGameState state)
	{
		if (state.ref_nation != null)
		{
			ConditionSign sign = this.sign;
			bool flag;
			if (state.ref_nation.boostIncome_month_dekatons <= 0f && state.ref_nation.missionControl <= 0)
			{
				flag = state.ref_nation.regions.Any<TIRegionState>((TIRegionState x) => x.antiSpaceDefenses);
			}
			else
			{
				flag = true;
			}
			return TICondition.PassesComparison(sign, flag, TIUtilities.GetBoolValue(this.strValue));
		}
		return false;
	}
}
