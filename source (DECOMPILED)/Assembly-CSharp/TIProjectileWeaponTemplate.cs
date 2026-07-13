using System;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

// Token: 0x020003D6 RID: 982
public abstract class TIProjectileWeaponTemplate : TIShipWeaponTemplate
{
	// Token: 0x1700027E RID: 638
	// (get) Token: 0x06001352 RID: 4946 RVA: 0x0005B8A9 File Offset: 0x00059AA9
	public virtual string ammoIconPath
	{
		get
		{
			return "ui_spacecombat/ICO_remaining_ammo_shell";
		}
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x0005B8B0 File Offset: 0x00059AB0
	public override float BaseDamageAtRange_points(float range_km, bool applyChipping = true)
	{
		if (applyChipping)
		{
			if (this._baseDamageAtRange_Points_WithChipping == -1f)
			{
				this._baseDamageAtRange_Points_WithChipping = base.BaseDamageAtRange_points(range_km, applyChipping);
			}
			return this._baseDamageAtRange_Points_WithChipping;
		}
		if (this._baseDamageATRange_Points_NoChipping == -1f)
		{
			this._baseDamageATRange_Points_NoChipping = base.BaseDamageAtRange_points(range_km, applyChipping);
		}
		return this._baseDamageATRange_Points_NoChipping;
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x0005B903 File Offset: 0x00059B03
	public float EstimatedBaseDamageAtRange_points(float range_km, bool applyChipping = true)
	{
		return base.BaseDamageAtRange_points(range_km, applyChipping);
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06001355 RID: 4949 RVA: 0x0005B90F File Offset: 0x00059B0F
	public virtual float minDamageForPDToFire
	{
		get
		{
			return TemplateManager.global.DP_DestroyMissile;
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x06001356 RID: 4950 RVA: 0x0005B91B File Offset: 0x00059B1B
	public float magazineMass_kg
	{
		get
		{
			return (float)this.magazine * this.ammoMass_kg;
		}
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x06001357 RID: 4951 RVA: 0x0005B92B File Offset: 0x00059B2B
	public float magazineMass_tons
	{
		get
		{
			return this.magazineMass_kg / 1000f;
		}
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x0005B939 File Offset: 0x00059B39
	public override bool hasMagazine()
	{
		return true;
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06001359 RID: 4953 RVA: 0x0005B93C File Offset: 0x00059B3C
	public override TIProjectileWeaponTemplate ref_projectileWeapon
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x0600135A RID: 4954 RVA: 0x0005B93F File Offset: 0x00059B3F
	public override bool isProjectileWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x0005B944 File Offset: 0x00059B44
	public int FullAmmoCount_Max(TISpaceShipTemplate ship)
	{
		return (int)((((float)1 + ((ship != null) ? new float?(ship.magazineModuleMultiplier) : null)) ?? 1f) * (float)this.magazine);
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x0005B9B4 File Offset: 0x00059BB4
	public int FullAmmoCount_Current(TISpaceShipState ship)
	{
		return (int)((((float)1 + ((ship != null) ? new float?(ship.functionalMagazineModulesAmmoMultiplier) : null)) ?? 1f) * (float)this.magazine);
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x0005BA24 File Offset: 0x00059C24
	public int FullAmmoCount_PendingRepairs(TISpaceShipState ship, float pendingRepairedMagazinesMultiplier)
	{
		return (int)(1f + ((pendingRepairedMagazinesMultiplier + ((ship != null) ? new float?(ship.functionalMagazineModulesAmmoMultiplier) : null)) ?? 1f) * (float)this.magazine);
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x0005BA96 File Offset: 0x00059C96
	public override float buildMass_tons(float shipMagazineMultiplier = 0f, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false)
	{
		return this.baseWeaponMass_tons + (1f + shipMagazineMultiplier) * this.magazineMass_tons;
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x0005BAAD File Offset: 0x00059CAD
	public override TIResourcesCost buildCost(float magazineMultiplier = 0f, float value2 = 0f)
	{
		TIResourcesCost emptyWeaponCost = this.emptyWeaponCost;
		emptyWeaponCost.SumCosts_NoDuration(this.magazineCost(magazineMultiplier));
		return emptyWeaponCost;
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06001360 RID: 4960 RVA: 0x0005BAC2 File Offset: 0x00059CC2
	public TIResourcesCost emptyWeaponCost
	{
		get
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			tiresourcesCost.SumCosts_NoDuration(this.weightedBuildMaterials.ToResourcesCost(this.baseWeaponMass_tons * TemplateManager.global.spaceResourceToTons));
			return tiresourcesCost;
		}
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x0005BAEB File Offset: 0x00059CEB
	public virtual TIResourcesCost magazineCost(float magazineMultiplier)
	{
		return this.ammoMaterials.ToResourcesCost((1f + magazineMultiplier) * this.magazineMass_tons * TemplateManager.global.spaceResourceToTons);
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x0005BB11 File Offset: 0x00059D11
	public override float chipping(float range_km = 0f)
	{
		return this.flatChipping;
	}

	// Token: 0x06001363 RID: 4963 RVA: 0x0005BB19 File Offset: 0x00059D19
	protected virtual float KineticEnergyDamage_MJ(float finalVelocity_kps, float warheadMass_kg)
	{
		return 0.5f * warheadMass_kg * Mathf.Pow(finalVelocity_kps * 1000f, 2f) * 1E-06f;
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x0005BB3C File Offset: 0x00059D3C
	public override Damage GetComplexDamage(float range_km, IDamageableType targetType, float targetCrossSectionalArea_m2, float relativeVelocity_kps = -1f, CombatWeaponCarrierState attacker = null, TIFactionState attackingFaction = null, float warheadMassOverride_kg = -1f)
	{
		if (relativeVelocity_kps < 0f)
		{
			relativeVelocity_kps = this.EstimatedImpactVelocity_kps;
		}
		DamageBreakdown damageBreakdown = this.DamageAtRange_points(0f, targetCrossSectionalArea_m2, attacker, relativeVelocity_kps, (warheadMassOverride_kg > 0f) ? warheadMassOverride_kg : this.warheadMass_kg, true);
		return new Damage(this, 0f, this.GetDamageType(), damageBreakdown.directDamage_Points, damageBreakdown.chippingDamage_Points, 0, attackingFaction);
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x0005BBA0 File Offset: 0x00059DA0
	public override string SpecificDescriptionData()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(this.GetLocalizedPowerAndDamageAtRange(20f));
		stringBuilder.AppendLine(base.GetLocalizedCooldown());
		if (this.warheadMass_kg > 1f)
		{
			stringBuilder.AppendLine(this.GetLocalizedWarheadMass());
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x0005BBF2 File Offset: 0x00059DF2
	public string GetLocalizedWarheadMass()
	{
		return Loc.T("TIProjectileWeaponTemplate.WarheadMass", new object[] { this.warheadMass_kg.ToString("N0") });
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x0005BC18 File Offset: 0x00059E18
	public override string GetLocalizedPowerAndDamageAtRange(float range)
	{
		if (this.isMissileWeapon && (this.ref_missileWeapon.warheadClass == WarheadClass.Nuclear || this.ref_missileWeapon.warheadClass == WarheadClass.ShapedNuclear))
		{
			return Loc.T("TIProjectileWeaponTemplate.Damage", new object[]
			{
				TIUtilities.FormatBigNumber((double)this.BaseDamageAtRange_MJ(range, false), 1, false),
				TIUtilities.FormatBigNumber((double)this.BaseDamageAtRange_points(range, false), 1, false)
			});
		}
		return Loc.T("TIProjectileWeaponTemplate.Damage", new object[]
		{
			this.BaseDamageAtRange_MJ(range, false).ToString("N1"),
			this.BaseDamageAtRange_points(range, false).ToString("N1")
		});
	}

	// Token: 0x06001368 RID: 4968
	public abstract float GetSurfaceImpactVelocity_kps(TISpaceBodyState spaceBody, float altitude_km);

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06001369 RID: 4969
	public abstract float EstimatedImpactVelocity_kps { get; }

	// Token: 0x0600136A RID: 4970 RVA: 0x0005BCC0 File Offset: 0x00059EC0
	public override float EstimateChanceToHit(float range_km, TISpaceShipState targetState = null, TISpaceShipTemplate targetTemplate = null, float overrideTargetAcceleration_mps2 = -1f)
	{
		float num = 1f;
		if (overrideTargetAcceleration_mps2 >= 0f)
		{
			num = overrideTargetAcceleration_mps2;
		}
		else if (targetState != null)
		{
			num = targetState.combatAcceleration_mps2;
		}
		else if (targetTemplate != null)
		{
			num = targetTemplate.baseCombatAcceleration_mps2;
		}
		float num2 = num / 0.4f;
		if (num2 > 1f)
		{
			num2 = Mathf.Pow(num2, 0.5f);
		}
		num2 /= this.EstimatedImpactVelocity_kps / 9f;
		return Mathf.Clamp(1f / num2, 0f, 1f);
	}

	// Token: 0x04001126 RID: 4390
	public int magazine;

	// Token: 0x04001127 RID: 4391
	public ResourceCostBuilder ammoMaterials;

	// Token: 0x04001128 RID: 4392
	public float ammoMass_kg;

	// Token: 0x04001129 RID: 4393
	public float warheadMass_kg;

	// Token: 0x0400112A RID: 4394
	public float flatChipping;

	// Token: 0x0400112B RID: 4395
	protected const float noseSurfaceArea_m2 = 0.001f;

	// Token: 0x0400112C RID: 4396
	protected const float dragCoefficient = 0.04f;

	// Token: 0x0400112D RID: 4397
	public string shotModelResource;

	// Token: 0x0400112E RID: 4398
	public string impactVisualFXResource;

	// Token: 0x0400112F RID: 4399
	public string impactSoundFXResource;

	// Token: 0x04001130 RID: 4400
	private float _baseDamageAtRange_Points_WithChipping = -1f;

	// Token: 0x04001131 RID: 4401
	private float _baseDamageATRange_Points_NoChipping = -1f;
}
