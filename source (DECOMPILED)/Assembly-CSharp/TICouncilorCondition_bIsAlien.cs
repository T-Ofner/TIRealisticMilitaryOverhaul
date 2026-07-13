using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000D6 RID: 214
public class TICouncilorCondition_bIsAlien : TICouncilorCondition
{
	// Token: 0x060003BA RID: 954 RVA: 0x00013748 File Offset: 0x00011948
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.isAlien, TIUtilities.GetBoolValue(this.strValue));
	}
}
