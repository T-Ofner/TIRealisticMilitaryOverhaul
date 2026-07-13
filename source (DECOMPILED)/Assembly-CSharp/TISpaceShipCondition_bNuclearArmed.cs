using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000129 RID: 297
public class TISpaceShipCondition_bNuclearArmed : TISpaceShipCondition
{
	// Token: 0x06000489 RID: 1161 RVA: 0x00015370 File Offset: 0x00013570
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x00015378 File Offset: 0x00013578
	public override bool PassesCondition(TIGameState state)
	{
		IEnumerable<ModuleDataEntry> enumerable = from x in state.ref_ship.NuclearWeaponModuleData()
			where state.ref_ship.WeaponHasAmmo(x)
			select x;
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, enumerable.Count<ModuleDataEntry>() > 0, TIUtilities.GetBoolValue(this.strValue));
	}
}
