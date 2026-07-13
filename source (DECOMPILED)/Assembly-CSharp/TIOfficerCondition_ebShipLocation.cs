using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000134 RID: 308
public class TIOfficerCondition_ebShipLocation : TIOfficerCondition
{
	// Token: 0x060004A5 RID: 1189 RVA: 0x0001563C File Offset: 0x0001383C
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x00015644 File Offset: 0x00013844
	public override bool PassesCondition(TIGameState state)
	{
		ShipSystem shipSystem = this.strIdx.ToEnum(ShipSystem.None);
		return state.ref_officer != null && TICondition.PassesComparison(this.sign, state.ref_officer.template.location == shipSystem, TIUtilities.GetBoolValue(this.strValue));
	}
}
