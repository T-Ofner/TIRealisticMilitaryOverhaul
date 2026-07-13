using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000070 RID: 112
public class TIRegionCondition_eRugged : TIRegionCondition
{
	// Token: 0x17000042 RID: 66
	// (get) Token: 0x0600029E RID: 670 RVA: 0x000110BB File Offset: 0x0000F2BB
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.ruggedRegionInlineSpritePath;
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x0600029F RID: 671 RVA: 0x000110C7 File Offset: 0x0000F2C7
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { Loc.T(new StringBuilder("UI.Nation.Terrain").Append(this.strValue).ToString()) };
		}
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x000110F4 File Offset: 0x0000F2F4
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, (int)state.ref_region.terrain, (int)this.strValue.ToEnum(TerrainType.None));
	}
}
