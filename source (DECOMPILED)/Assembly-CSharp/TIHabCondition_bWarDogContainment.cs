using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000108 RID: 264
public class TIHabCondition_bWarDogContainment : TIHabCondition
{
	// Token: 0x06000437 RID: 1079 RVA: 0x0001484C File Offset: 0x00012A4C
	public override bool PassesCondition(TIGameState state)
	{
		bool flag = state.ref_hab.GetNetTechBonusByFaction(TechCategory.LifeScience, state.ref_faction, false) + state.ref_hab.GetNetTechBonusByFaction(TechCategory.Materials, state.ref_faction, false) + state.ref_hab.GetNetTechBonusByFaction(TechCategory.MilitaryScience, state.ref_faction, false) + state.ref_hab.GetNetTechBonusByFaction(TechCategory.Xenology, state.ref_faction, false) >= 0.1f;
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, flag, TIUtilities.GetBoolValue(this.strValue));
	}
}
