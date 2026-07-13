using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000113 RID: 275
public class TINaturalSpaceObjectCondition_bTargetDataName : TINaturalSpaceObjectCondition
{
	// Token: 0x06000453 RID: 1107 RVA: 0x00014D14 File Offset: 0x00012F14
	public override bool PassesCondition(TIGameState state)
	{
		bool flag = state.ref_naturalSpaceObject != null;
		if (flag)
		{
			return TICondition.PassesComparison(this.sign, state.ref_naturalSpaceObject.templateName, this.strIdx);
		}
		return flag;
	}
}
