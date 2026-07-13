using System;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

// Token: 0x020003D5 RID: 981
public class TIParticleWeaponTemplate : TIBeamWeaponTemplate
{
	// Token: 0x1700027A RID: 634
	// (get) Token: 0x06001343 RID: 4931 RVA: 0x0005B549 File Offset: 0x00059749
	public override WeaponClass weaponClass
	{
		get
		{
			return WeaponClass.Particle;
		}
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x06001344 RID: 4932 RVA: 0x0005B54C File Offset: 0x0005974C
	public override bool canBombardThroughAtmosphere
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x06001345 RID: 4933 RVA: 0x0005B54F File Offset: 0x0005974F
	public override TIParticleWeaponTemplate ref_particleWeapon
	{
		get
		{
			return this;
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x06001346 RID: 4934 RVA: 0x0005B552 File Offset: 0x00059752
	public override bool isParticleWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x0005B558 File Offset: 0x00059758
	public override float DamageAtRange_MJ(float range_km, float targetCrossSectionArea_m2, CombatWeaponCarrierState attacker, float finalVelocity_kps = 0f, float warheadMass_kg = 0f, bool applyChipping = true)
	{
		float num = this.BaseDamageAtRange_MJ(range_km, applyChipping);
		float? num2;
		if (attacker == null)
		{
			num2 = null;
		}
		else
		{
			TISpaceShipState tispaceShipState = attacker.ref_shipCarrier();
			num2 = ((tispaceShipState != null) ? new float?(tispaceShipState.GetBonusPowerForWeapon_MJ(this)) : null);
		}
		float? num3 = num2;
		float num4 = num + num3.GetValueOrDefault();
		float num5 = num4;
		float num6 = TIEffectsState.SumEffectsModifiers(Context.ParticleLaserDamage, (attacker != null) ? attacker.GetFaction() : null, num4, null);
		float? num7;
		if (attacker == null)
		{
			num7 = null;
		}
		else
		{
			TISpaceShipState tispaceShipState2 = attacker.ref_shipCarrier();
			num7 = ((tispaceShipState2 != null) ? new float?(tispaceShipState2.SumOfficerEffectsModifiers(OfficerEffectType.BeamDamage, num4)) : null);
		}
		num3 = num7;
		float num8 = num6 + num3.GetValueOrDefault();
		float? num9;
		if (attacker == null)
		{
			num9 = null;
		}
		else
		{
			TISpaceShipState tispaceShipState3 = attacker.ref_shipCarrier();
			num9 = ((tispaceShipState3 != null) ? new float?(tispaceShipState3.SumOfficerEffectsModifiers(OfficerEffectType.GlobalDamage, num4)) : null);
		}
		num3 = num9;
		num4 = num5 + (num8 + num3.GetValueOrDefault());
		float num10 = this.SpotSurfaceArea_m2(range_km);
		if (num10 > targetCrossSectionArea_m2)
		{
			num4 *= targetCrossSectionArea_m2 / num10;
		}
		return num4;
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x0005B648 File Offset: 0x00059848
	public float SpotSurfaceArea_m2(float range_km)
	{
		ParticleBeamDispersionModel particleBeamDispersionModel = this.dispersionModel;
		float num;
		if (particleBeamDispersionModel == ParticleBeamDispersionModel.Charged || particleBeamDispersionModel != ParticleBeamDispersionModel.Neutral)
		{
			num = this.lensRadius_cm * Mathf.Pow(2f, range_km / this.doublingRange_km) * 0.01f;
		}
		else
		{
			num = this.emittance_mrad * (range_km * 1000f) * 1E-06f / (this.lensRadius_cm * 0.01f);
		}
		return 3.1415927f * num * num;
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x0005B6B0 File Offset: 0x000598B0
	public override float BaseDamageAtRange_MJ(float range_km, bool applyChipping = true)
	{
		return (float)Mathf.Max(0, this.shotPower_MJ);
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x0005B6C0 File Offset: 0x000598C0
	public override float RangeToDoDamage_km(float desiredDamage_Points, TISpaceShipState ship)
	{
		if (this._damageMinRange.ContainsKey(desiredDamage_Points))
		{
			return this._damageMinRange[desiredDamage_Points];
		}
		ParticleBeamDispersionModel particleBeamDispersionModel = this.dispersionModel;
		float num;
		if (particleBeamDispersionModel == ParticleBeamDispersionModel.Charged || particleBeamDispersionModel != ParticleBeamDispersionModel.Neutral)
		{
			num = this.targetingRange_km;
		}
		else
		{
			num = this.targetingRange_km;
		}
		float num2 = Mathf.Max(0f, num);
		this._damageMinRange[desiredDamage_Points] = num2;
		return num2;
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x0005B720 File Offset: 0x00059920
	public override float chipping(float range_km = 0f)
	{
		return 0f;
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x0005B728 File Offset: 0x00059928
	public override string SpecificDescriptionData()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.attackMode)
		{
			stringBuilder.AppendLine(this.GetLocalizedPowerAndDamageAtRange(500f));
			stringBuilder.AppendLine(this.GetLocalizedDamageBreakdown());
		}
		stringBuilder.AppendLine(base.GetLocalizedCooldown());
		return stringBuilder.ToString();
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x0005B778 File Offset: 0x00059978
	public string GetLocalizedDamageBreakdown()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Loc.T("TIParticleWeaponTemplate.HeatDamage", new object[] { this.heatFraction.ToPercent("P0") }));
		stringBuilder.AppendLine(Loc.T("TIParticleWeaponTemplate.XRayDamage", new object[] { this.xRayFraction.ToPercent("P0") }));
		stringBuilder.AppendLine(Loc.T("TIParticleWeaponTemplate.BaryonicDamage", new object[]
		{
			5f,
			this.baryonFraction.ToPercent("P0")
		}));
		return stringBuilder.ToString();
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x0005B81C File Offset: 0x00059A1C
	public override string GetLocalizedPowerAndDamageAtRange(float range)
	{
		return Loc.T("TIParticleWeaponTemplate.DamageAtRange", new object[]
		{
			this.BaseDamageAtRange_MJ(range, false).ToString("N1"),
			range,
			this.BaseDamageAtRange_points(range, false).ToString("N1")
		});
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x0005B872 File Offset: 0x00059A72
	public override DamageType GetDamageType()
	{
		return DamageType.ParticleBeam;
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x0005B875 File Offset: 0x00059A75
	public override bool CanOnlyDefensivelyTargetMissiles()
	{
		return this.dispersionModel == ParticleBeamDispersionModel.Charged;
	}

	// Token: 0x0400111E RID: 4382
	public ParticleBeamDispersionModel dispersionModel;

	// Token: 0x0400111F RID: 4383
	public float doublingRange_km = 1f;

	// Token: 0x04001120 RID: 4384
	public float emittance_mrad = 1f;

	// Token: 0x04001121 RID: 4385
	public float lensRadius_cm = 5f;

	// Token: 0x04001122 RID: 4386
	public float heatFraction;

	// Token: 0x04001123 RID: 4387
	public float xRayFraction;

	// Token: 0x04001124 RID: 4388
	public float baryonFraction;

	// Token: 0x04001125 RID: 4389
	public const float BARYONIC_DAMAGE_MULTIPLIER = 5f;
}
