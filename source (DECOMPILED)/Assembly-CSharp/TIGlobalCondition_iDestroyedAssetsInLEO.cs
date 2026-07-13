using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000CB RID: 203
public class TIGlobalCondition_iDestroyedAssetsInLEO : TIGlobalCondition
{
	// Token: 0x0600039C RID: 924 RVA: 0x0001303C File Offset: 0x0001123C
	public override bool PassesCondition(TIGameState state)
	{
		int num = 0;
		foreach (TIOrbitState tiorbitState in GameStateManager.Earth().orbits.Where<TIOrbitState>((TIOrbitState x) => x.isEarthLEO))
		{
			num += tiorbitState.destroyedAssets;
		}
		return TICondition.PassesComparison(this.sign, num, TIUtilities.GetIntValue(this.strValue));
	}
}
