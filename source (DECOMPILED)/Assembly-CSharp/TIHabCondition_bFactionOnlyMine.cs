using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F8 RID: 248
public class TIHabCondition_bFactionOnlyMine : TIHabCondition
{
	// Token: 0x06000416 RID: 1046 RVA: 0x000143B0 File Offset: 0x000125B0
	public override bool PassesCondition(TIGameState state)
	{
		if (state.ref_hab != null)
		{
			ConditionSign sign = this.sign;
			bool flag;
			if (state.ref_hab.HasMine)
			{
				flag = state.ref_faction.habs.Count<TIHabState>((TIHabState x) => x.HasMine) == 1;
			}
			else
			{
				flag = false;
			}
			return TICondition.PassesComparison(sign, flag, TIUtilities.GetBoolValue(this.strValue));
		}
		return false;
	}
}
