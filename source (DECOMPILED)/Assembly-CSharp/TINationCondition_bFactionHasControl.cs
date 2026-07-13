using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200005E RID: 94
public class TINationCondition_bFactionHasControl : TINationCondition
{
	// Token: 0x0600026C RID: 620 RVA: 0x00010BA5 File Offset: 0x0000EDA5
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x0600026D RID: 621 RVA: 0x00010BAD File Offset: 0x0000EDAD
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { GameStateManager.FindByTemplate<TIFactionState>(this.strIdx, false).displayNameWithColor };
		}
	}

	// Token: 0x0600026E RID: 622 RVA: 0x00010BCC File Offset: 0x0000EDCC
	public override bool PassesCondition(TIGameState state)
	{
		TIFactionState tifactionState = GameStateManager.FindByTemplate<TIFactionState>(this.strIdx, false);
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.executiveFaction == tifactionState, TIUtilities.GetBoolValue(this.strValue));
	}
}
