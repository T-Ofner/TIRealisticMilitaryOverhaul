using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

// Token: 0x020003D9 RID: 985
public class TIPlasmaWeaponTemplate : TIGunTypeWeaponTemplate
{
	// Token: 0x1700028D RID: 653
	// (get) Token: 0x0600137F RID: 4991 RVA: 0x0005C0DC File Offset: 0x0005A2DC
	public override bool canBombardThroughAtmosphere
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06001380 RID: 4992 RVA: 0x0005C0DF File Offset: 0x0005A2DF
	public override WeaponClass weaponClass
	{
		get
		{
			return WeaponClass.Plasma;
		}
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x0005C0E2 File Offset: 0x0005A2E2
	public override TIResourcesCost magazineCost(float magazines)
	{
		return new TIResourcesCost();
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x0005C0E9 File Offset: 0x0005A2E9
	public override bool magazineRequiresResources()
	{
		return false;
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06001383 RID: 4995 RVA: 0x0005C0EC File Offset: 0x0005A2EC
	public override bool isPlasmaWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x0005C0EF File Offset: 0x0005A2EF
	public override float EnergyUsage_GJ(float extraInput_MW = 0f)
	{
		return (this.chargingEnergy_GJ + 0.5f * this.warheadMass_kg * Mathf.Pow(this.muzzleVelocity_kps * 1000f, 2f) * 1E-09f) / this.efficiency;
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x0005C128 File Offset: 0x0005A328
	public override float HeatGeneration_GJ(float extraInput_MJ = 0f)
	{
		return this.EnergyUsage_GJ(extraInput_MJ) * (1f - this.efficiency);
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x0005C140 File Offset: 0x0005A340
	public override TIResourcesCost buildCost(float value = 0f, float value2 = 0f)
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		tiresourcesCost.SumCosts_NoDuration(this.weightedBuildMaterials.ToResourcesCost(this.buildMass_tons(value, value2, 0f, 0f, false) * TemplateManager.global.spaceResourceToTons));
		return tiresourcesCost;
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x0005C181 File Offset: 0x0005A381
	public string GetLocalizedChargingEnergy()
	{
		return Loc.T("UI.Fleets.GJ", new object[] { this.chargingEnergy_GJ.ToString("N1") });
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x0005C1A6 File Offset: 0x0005A3A6
	public override DamageType GetDamageType()
	{
		return DamageType.Thermal;
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x0005C1A9 File Offset: 0x0005A3A9
	public override float GetSurfaceImpactVelocity_kps(TISpaceBodyState spaceBody, float altitude_km)
	{
		return this.muzzleVelocity_kps;
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x0005C1B1 File Offset: 0x0005A3B1
	public override float EffectiveRangeAgainstProjectiles_km()
	{
		return Mathf.Max(200f, this.attackMode ? (this.targetingRange_km / 3f) : this.targetingRange_km);
	}

	// Token: 0x04001134 RID: 4404
	public float chargingEnergy_GJ;
}
