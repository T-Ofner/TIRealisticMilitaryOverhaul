using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200006F RID: 111
public class TIRegionCondition_eEnvironment : TIRegionCondition
{
	// Token: 0x17000041 RID: 65
	// (get) Token: 0x0600029B RID: 667 RVA: 0x0001104D File Offset: 0x0000F24D
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { Loc.T(new StringBuilder("UI.Nation.Eco").Append(this.strValue).ToString()) };
		}
	}

	// Token: 0x0600029C RID: 668 RVA: 0x0001107A File Offset: 0x0000F27A
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, (int)state.ref_region.template.environment, (int)this.strValue.ToEnum(EnvironmentType.None));
	}
}
