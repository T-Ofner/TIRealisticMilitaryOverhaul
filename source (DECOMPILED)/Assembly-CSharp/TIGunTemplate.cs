using System;
using PavonisInteractive.TerraInvicta.Ship;

// Token: 0x020003D8 RID: 984
public class TIGunTemplate : TIGunTypeWeaponTemplate
{
	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06001378 RID: 4984 RVA: 0x0005C0BA File Offset: 0x0005A2BA
	public override WeaponClass weaponClass
	{
		get
		{
			return WeaponClass.NavalGun;
		}
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x0005C0BD File Offset: 0x0005A2BD
	public override float EnergyUsage_GJ(float extraInput_MW = 0f)
	{
		return 0f;
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x0005C0C4 File Offset: 0x0005A2C4
	public override float HeatGeneration_GJ(float extraInput_MJ = 0f)
	{
		return 0f;
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x0600137B RID: 4987 RVA: 0x0005C0CB File Offset: 0x0005A2CB
	public override bool selfPowered
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x0005C0CE File Offset: 0x0005A2CE
	public override DamageType GetDamageType()
	{
		return DamageType.Kinetic;
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x0600137D RID: 4989 RVA: 0x0005C0D1 File Offset: 0x0005A2D1
	public override bool isNavalGunWeapon
	{
		get
		{
			return true;
		}
	}
}
