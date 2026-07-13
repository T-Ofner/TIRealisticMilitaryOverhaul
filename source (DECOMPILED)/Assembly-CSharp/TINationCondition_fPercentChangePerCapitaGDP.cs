using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000041 RID: 65
public class TINationCondition_fPercentChangePerCapitaGDP : TINationCondition_Numeric_Symbol
{
	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000225 RID: 549 RVA: 0x000101C1 File Offset: 0x0000E3C1
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.perCapitaGDPInlineSpritePath;
		}
	}

	// Token: 0x06000226 RID: 550 RVA: 0x000101D0 File Offset: 0x0000E3D0
	public override bool PassesCondition(TIGameState state)
	{
		if (state.ref_nation != null)
		{
			float floatValue = TIUtilities.GetFloatValue(this.strValue);
			for (int i = 1; i <= 31; i++)
			{
				if (TICondition.PassesComparison(this.sign, (state.ref_nation.perCapitaGDP - state.ref_nation.HistoryPerCapitaGDP(i)) / state.ref_nation.HistoryPerCapitaGDP(i), floatValue))
				{
					return true;
				}
			}
		}
		return false;
	}
}
