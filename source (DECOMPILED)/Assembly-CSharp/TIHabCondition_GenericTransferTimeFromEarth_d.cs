using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F1 RID: 241
public class TIHabCondition_GenericTransferTimeFromEarth_d : TIHabCondition_Numeric
{
	// Token: 0x06000404 RID: 1028 RVA: 0x0001414B File Offset: 0x0001234B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, TISpaceObjectState.GenericTransferTimeFromEarthsSurface_d(state.ref_faction, state), TIUtilities.GetFloatValue(this.strValue));
	}
}
