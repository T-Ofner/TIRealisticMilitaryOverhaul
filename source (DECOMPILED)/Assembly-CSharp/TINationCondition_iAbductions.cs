using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000052 RID: 82
public class TINationCondition_iAbductions : TINationCondition
{
	// Token: 0x0600024A RID: 586 RVA: 0x000106BC File Offset: 0x0000E8BC
	public override bool PassesCondition(TIGameState state)
	{
		if (state.ref_nation != null)
		{
			return TICondition.PassesComparison(this.sign, state.ref_nation.regions.Sum<TIRegionState>((TIRegionState x) => x.abductions), TIUtilities.GetIntValue(this.strValue));
		}
		return false;
	}
}
