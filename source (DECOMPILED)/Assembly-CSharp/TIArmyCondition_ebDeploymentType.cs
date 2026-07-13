using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200013F RID: 319
public class TIArmyCondition_ebDeploymentType : TIArmyCondition
{
	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000158FA File Offset: 0x00013AFA
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { this.strIdx };
		}
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x0001590E File Offset: 0x00013B0E
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x00015918 File Offset: 0x00013B18
	public override bool PassesCondition(TIGameState state)
	{
		DeploymentType deploymentType = this.strIdx.ToEnum(DeploymentType.None);
		return state.ref_army != null && TICondition.PassesComparison(this.sign, state.ref_army.deploymentType == deploymentType, TIUtilities.GetBoolValue(this.strValue));
	}
}
