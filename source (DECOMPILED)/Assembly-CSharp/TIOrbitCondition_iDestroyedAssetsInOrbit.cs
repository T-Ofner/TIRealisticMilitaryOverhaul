using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000111 RID: 273
public class TIOrbitCondition_iDestroyedAssetsInOrbit : TIHabCondition
{
	// Token: 0x0600044F RID: 1103 RVA: 0x00014C9C File Offset: 0x00012E9C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_orbit != null && TICondition.PassesComparison(this.sign, state.ref_orbit.destroyedAssets, TIUtilities.GetIntValue(this.strValue));
	}
}
