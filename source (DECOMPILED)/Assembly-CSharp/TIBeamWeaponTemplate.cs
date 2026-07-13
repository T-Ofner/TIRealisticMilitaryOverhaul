using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

// Token: 0x020003D3 RID: 979
public abstract class TIBeamWeaponTemplate : TIShipWeaponTemplate
{
	// Token: 0x06001318 RID: 4888 RVA: 0x0005AAAC File Offset: 0x00058CAC
	public override bool hasMagazine()
	{
		return false;
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06001319 RID: 4889 RVA: 0x0005AAAF File Offset: 0x00058CAF
	public override bool isBeamWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x0600131A RID: 4890 RVA: 0x0005AAB2 File Offset: 0x00058CB2
	public override TIBeamWeaponTemplate ref_beamWeapon
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x0600131B RID: 4891 RVA: 0x0005AAB5 File Offset: 0x00058CB5
	public float shortRange
	{
		get
		{
			return 200f;
		}
	}

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x0600131C RID: 4892 RVA: 0x0005AABC File Offset: 0x00058CBC
	public float mediumRange
	{
		get
		{
			return 400f;
		}
	}

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x0600131D RID: 4893 RVA: 0x0005AAC3 File Offset: 0x00058CC3
	public float longRange
	{
		get
		{
			return 600f;
		}
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x0005AACA File Offset: 0x00058CCA
	public override float EnergyUsage_GJ(float extraInput_MJ = 0f)
	{
		return ((float)this.shotPower_MJ + extraInput_MJ) / this.efficiency / 1000f;
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x0005AAE2 File Offset: 0x00058CE2
	public override float HeatGeneration_GJ(float extraInput_MJ = 0f)
	{
		return this.EnergyUsage_GJ(extraInput_MJ) * (1f - this.efficiency);
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x0005AAF8 File Offset: 0x00058CF8
	public override float buildMass_tons(float value1 = 0f, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false)
	{
		return this.baseWeaponMass_tons;
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x0005AB00 File Offset: 0x00058D00
	public override TIResourcesCost buildCost(float value = 0f, float value2 = 0f)
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		tiresourcesCost.SumCosts_NoDuration(this.weightedBuildMaterials.ToResourcesCost(this.buildMass_tons(value, value2, 0f, 0f, false) * TemplateManager.global.spaceResourceToTons));
		return tiresourcesCost;
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x0005AB41 File Offset: 0x00058D41
	public string GetLocalizedShotPower()
	{
		return Loc.T("TIBeamWeaponTemplate.PowerOnly", new object[] { this.shotPower_MJ.ToString("N1") });
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x0005AB68 File Offset: 0x00058D68
	public override string GetLocalizedTargetingRange()
	{
		if (this.defenseMode && !this.attackMode)
		{
			return Loc.T("TIWeaponTemplate.DefenseTargetingRange", new object[] { Mathf.Min(this.EffectiveRangeAgainstProjectiles_km(), this.RangeToDoDamage_km(TemplateManager.global.DP_DestroyMissile, null)).ToString("N0") });
		}
		return Loc.T("TIWeaponTemplate.TargetingRange", new object[] { this.targetingRange_km.ToString("N0") });
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x0005ABE8 File Offset: 0x00058DE8
	public override string GetLocalizedDefenseTargetingRange(TISpaceShipTemplate template = null)
	{
		if (template == null)
		{
			return base.GetLocalizedDefenseTargetingRange(template);
		}
		return Loc.T("TIWeaponTemplate.DefenseTargetingRange", new object[] { Mathf.Min(this.EffectiveRangeAgainstProjectiles_km(), this.RangeToDoDamage_km(TemplateManager.global.DP_DestroyMissile, null)).ToString("N0") });
	}

	// Token: 0x06001325 RID: 4901
	public abstract float RangeToDoDamage_km(float desiredDamage, TISpaceShipState ship);

	// Token: 0x06001326 RID: 4902 RVA: 0x0005AC3C File Offset: 0x00058E3C
	public override float EffectiveRangeAgainstProjectiles_km()
	{
		return Mathf.Max(200f, this.attackMode ? (this.targetingRange_km / 3f) : this.targetingRange_km);
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x0005AC64 File Offset: 0x00058E64
	public override Damage GetComplexDamage(float range_km, IDamageableType targetType, float targetCrossSectionalArea_m2, float relativeVelocity_kps = -1f, CombatWeaponCarrierState attacker = null, TIFactionState attackingFaction = null, float warheadMassOverride_kg = -1f)
	{
		if (attacker != null)
		{
			attackingFaction = attacker.GetFaction();
		}
		DamageBreakdown damageBreakdown = this.DamageAtRange_points(range_km, targetCrossSectionalArea_m2, attacker, 0f, 0f, true);
		return new Damage(this, range_km, this.GetDamageType(), damageBreakdown.directDamage_Points, damageBreakdown.chippingDamage_Points, 0, attackingFaction);
	}

	// Token: 0x04001116 RID: 4374
	public int shotPower_MJ;

	// Token: 0x04001117 RID: 4375
	protected Dictionary<float, float> _damageMinRange = new Dictionary<float, float>();
}
