using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E8 RID: 232
public class TICouncilorCondition_iAssassinatedAliens : TIFactionCondition
{
	// Token: 0x17000081 RID: 129
	// (get) Token: 0x060003EF RID: 1007 RVA: 0x00013F0E File Offset: 0x0001210E
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x00013F24 File Offset: 0x00012124
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor.assassinations.Keys.Contains(GameStateManager.AlienFaction()) && TICondition.PassesComparison(this.sign, state.ref_councilor.assassinations[GameStateManager.AlienFaction()], TIUtilities.GetIntValue(this.strValue));
	}
}
