using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000132 RID: 306
public class TIOfficerCondition_bOnAShip : TIOfficerCondition
{
	// Token: 0x0600049F RID: 1183 RVA: 0x000155AC File Offset: 0x000137AC
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x000155B4 File Offset: 0x000137B4
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_officer != null && TICondition.PassesComparison(this.sign, TIGameState.Valid(state.ref_officer.ship), TIUtilities.GetBoolValue(this.strValue));
	}
}
