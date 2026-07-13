using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200005B RID: 91
public class TINationCondition_bExecFactionOwnsCPType : TINationCondition
{
	// Token: 0x06000262 RID: 610 RVA: 0x00010A40 File Offset: 0x0000EC40
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x06000263 RID: 611 RVA: 0x00010A48 File Offset: 0x0000EC48
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetControlPointString(this.strIdx.ToEnum(ControlPointType.none)) };
		}
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00010A68 File Offset: 0x0000EC68
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.executiveFaction == state.ref_nation.GetControlPointTypeOwner(this.strIdx.ToEnum(ControlPointType.none)), TIUtilities.GetBoolValue(this.strValue));
	}
}
