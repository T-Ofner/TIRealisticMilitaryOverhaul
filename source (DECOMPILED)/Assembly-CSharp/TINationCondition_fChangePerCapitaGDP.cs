using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000040 RID: 64
public class TINationCondition_fChangePerCapitaGDP : TINationCondition_Numeric_Symbol
{
	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000222 RID: 546 RVA: 0x0001014E File Offset: 0x0000E34E
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.perCapitaGDPInlineSpritePath;
		}
	}

	// Token: 0x06000223 RID: 547 RVA: 0x0001015C File Offset: 0x0000E35C
	public override bool PassesCondition(TIGameState state)
	{
		if (state.ref_nation != null)
		{
			float floatValue = TIUtilities.GetFloatValue(this.strValue);
			for (int i = 1; i <= 31; i++)
			{
				if (TICondition.PassesComparison(this.sign, state.ref_nation.perCapitaGDP - state.ref_nation.HistoryPerCapitaGDP(i), floatValue))
				{
					return true;
				}
			}
		}
		return false;
	}
}
