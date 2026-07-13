using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000109 RID: 265
public class TIHabCondition_fPowerToSectorRatio : TIHabCondition_Numeric
{
	// Token: 0x06000439 RID: 1081 RVA: 0x000148E4 File Offset: 0x00012AE4
	public override bool PassesCondition(TIGameState state)
	{
		float num = 0f;
		foreach (TISectorState tisectorState in state.ref_hab.sectors)
		{
			num += (float)tisectorState.SectorPowerGeneration;
		}
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, num / (float)state.ref_hab.sectors.Count, TIUtilities.GetFloatValue(this.strValue));
	}
}
