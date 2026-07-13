using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000072 RID: 114
public class TIRegionCondition_fAbsLatitude : TIRegionCondition_Numeric_NoSymbol
{
	// Token: 0x060002A4 RID: 676 RVA: 0x0001116B File Offset: 0x0000F36B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, Mathf.Abs(state.ref_region.latitude), TIUtilities.GetFloatValue(this.strValue));
	}
}
