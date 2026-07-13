using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000091 RID: 145
public class TIFactionCondition_efResourceValue : TIFactionCondition
{
	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060002F7 RID: 759 RVA: 0x00011B58 File Offset: 0x0000FD58
	public override string symbolResource
	{
		get
		{
			return TIUtilities.InlineResourceStr(this.strIdx.ToEnum(FactionResource.None));
		}
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060002F8 RID: 760 RVA: 0x00011B6B File Offset: 0x0000FD6B
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				this.symbolResource,
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x00011B8C File Offset: 0x0000FD8C
	public override bool PassesCondition(TIGameState state)
	{
		FactionResource factionResource = this.strIdx.ToEnum(FactionResource.None);
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.GetCurrentResourceAmount(factionResource), TIUtilities.GetFloatValue(this.strValue));
	}
}
