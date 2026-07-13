using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000079 RID: 121
public class TIRegionCondition_iMissionControl : TIRegionCondition_Numeric_Symbol
{
	// Token: 0x17000049 RID: 73
	// (get) Token: 0x060002BB RID: 699 RVA: 0x00011386 File Offset: 0x0000F586
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.missionControlInlineSpritePath;
		}
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00011392 File Offset: 0x0000F592
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.missionControl, TIUtilities.GetIntValue(this.strValue));
	}
}
