using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000173 RID: 371
public struct PropellantGroup
{
	// Token: 0x0600054B RID: 1355 RVA: 0x00017B98 File Offset: 0x00015D98
	public PropellantGroup(List<TISpaceShipState> ships)
	{
		this.ships = ships;
		this.propellant = ships[0].propellant;
		this.propellantComposition = ships[0].drive.GetPerTankPropellantMaterials(ships[0].faction).ToRVCollection(1f);
		this.str = ships[0].drive.PropellantIcons(true, ships[0].faction);
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x00017C12 File Offset: 0x00015E12
	public override string ToString()
	{
		return new StringBuilder(TIDriveTemplate.propellantStr(this.propellant)).Append(this.str).ToString();
	}

	// Token: 0x04000533 RID: 1331
	public List<TISpaceShipState> ships;

	// Token: 0x04000534 RID: 1332
	public Propellant propellant;

	// Token: 0x04000535 RID: 1333
	public Dictionary<FactionResource, float> propellantComposition;

	// Token: 0x04000536 RID: 1334
	private string str;
}
