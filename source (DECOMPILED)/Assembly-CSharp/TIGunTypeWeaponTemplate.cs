using System;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020003D7 RID: 983
public abstract class TIGunTypeWeaponTemplate : TIProjectileWeaponTemplate
{
	// Token: 0x17000286 RID: 646
	// (get) Token: 0x0600136C RID: 4972 RVA: 0x0005BD5C File Offset: 0x00059F5C
	public override bool canBombardThroughAtmosphere
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x0600136D RID: 4973 RVA: 0x0005BD5F File Offset: 0x00059F5F
	public override TIGunTypeWeaponTemplate ref_gunWeapon
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x0600136E RID: 4974 RVA: 0x0005BD62 File Offset: 0x00059F62
	public override bool isGunTypeWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x0005BD65 File Offset: 0x00059F65
	public override float BaseDamageAtRange_MJ(float range_km, bool applyChipping = true)
	{
		return this.KineticEnergyDamage_MJ(this.muzzleVelocity_kps, this.warheadMass_kg) * (applyChipping ? (1f - this.flatChipping) : 1f);
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x0005BD90 File Offset: 0x00059F90
	public float MinVelocityFor1Damage_kps()
	{
		if (this._shipVelocityFor1Damage_kps == -1f)
		{
			if (this.BaseDamageAtRange_MJ(0f, false) >= 20f)
			{
				this._shipVelocityFor1Damage_kps = 0f;
			}
			else
			{
				this._shipVelocityFor1Damage_kps = Mathf.Sqrt(20f / (0.5f * this.warheadMass_kg)) - this.muzzleVelocity_kps;
			}
		}
		return this._shipVelocityFor1Damage_kps;
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x0005BDF4 File Offset: 0x00059FF4
	public override float DamageAtRange_MJ(float range_km, float targetCrossSection_m, CombatWeaponCarrierState attacker = null, float finalVelocity_kps = 0f, float warheadMass_kg = 0f, bool applyChipping = true)
	{
		float num = this.KineticEnergyDamage_MJ(finalVelocity_kps, warheadMass_kg) * (applyChipping ? (1f - this.flatChipping) : 1f);
		float num2 = num;
		float? num3;
		if (attacker == null)
		{
			num3 = null;
		}
		else
		{
			TISpaceShipState tispaceShipState = attacker.ref_shipCarrier();
			num3 = ((tispaceShipState != null) ? new float?(tispaceShipState.SumOfficerEffectsModifiers(OfficerEffectType.GunDamage, num)) : null);
		}
		float? num4 = num3;
		float valueOrDefault = num4.GetValueOrDefault();
		float? num5;
		if (attacker == null)
		{
			num5 = null;
		}
		else
		{
			TISpaceShipState tispaceShipState2 = attacker.ref_shipCarrier();
			num5 = ((tispaceShipState2 != null) ? new float?(tispaceShipState2.SumOfficerEffectsModifiers(OfficerEffectType.GlobalDamage, num)) : null);
		}
		num4 = num5;
		return num2 + (valueOrDefault + num4.GetValueOrDefault());
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x0005BE9C File Offset: 0x0005A09C
	public override string SpecificDescriptionData()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(this.GetLocalizedMuzzleVelocity());
		stringBuilder.AppendLine(this.GetLocalizedPowerAndDamageAtRange(20f));
		stringBuilder.AppendLine(base.GetLocalizedCooldown());
		if (this.warheadMass_kg > 1f)
		{
			stringBuilder.AppendLine(base.GetLocalizedWarheadMass());
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x0005BEFB File Offset: 0x0005A0FB
	public string GetLocalizedMuzzleVelocity()
	{
		return Loc.T("TIProjectileWeaponTemplate.MuzzleVelocity", new object[] { this.muzzleVelocity_kps.ToString("N2") });
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x0005BF20 File Offset: 0x0005A120
	public override float GetSurfaceImpactVelocity_kps(TISpaceBodyState spaceBody, float altitude_km)
	{
		float num = (float)spaceBody.meanRadius_m + altitude_km * 1000f;
		float num2 = (float)Mathd.Sqrt(spaceBody.mu / (double)num);
		float num3 = this.muzzleVelocity_kps * 1000f;
		float num4 = Mathf.Sqrt(num3 * num3 + num2 * num2);
		float num5 = 0.5f * this.warheadMass_kg * num4 * num4;
		float num6 = (float)(spaceBody.surfaceGravity_mps2 + spaceBody.localAccelerationDueToGravity_ms2((double)num)) / 2f;
		float num7 = this.warheadMass_kg * altitude_km * 1000f * num6;
		float num8 = num5 + num7;
		float num9 = Mathf.Sqrt(2f * num8 / this.warheadMass_kg);
		if (spaceBody.atmosphere > Atmosphere.Trace)
		{
			float num10 = (float)spaceBody.template.atmosphereScaleHeight_km * 1000f * (num4 / num3);
			float num11 = (float)spaceBody.template.atmosphereSurfaceDensity_kgpm3 * num10 * 0.001f * num4 * num4;
			float num12 = Mathf.Max(0f, num5 + num7 - num11);
			float num13 = Mathf.Sqrt(2f * num12 / this.warheadMass_kg);
			float num14 = Mathf.Sqrt(2f * this.warheadMass_kg * (float)spaceBody.surfaceGravity_mps2 / 4.0000003E-05f / (float)spaceBody.template.atmosphereSurfaceDensity_kgpm3);
			if (num9 > num14)
			{
				num13 = Mathf.Max(num14, num13);
			}
			else
			{
				num13 = Mathf.Min(num14, num13);
			}
			return num13 / 1000f;
		}
		return num9 / 1000f;
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x06001375 RID: 4981 RVA: 0x0005C087 File Offset: 0x0005A287
	public override float EstimatedImpactVelocity_kps
	{
		get
		{
			return this.muzzleVelocity_kps;
		}
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x0005C08F File Offset: 0x0005A28F
	public override float EffectiveRangeAgainstProjectiles_km()
	{
		return Mathf.Max(this.targetingRange_km / 2f, 200f);
	}

	// Token: 0x04001132 RID: 4402
	public float muzzleVelocity_kps;

	// Token: 0x04001133 RID: 4403
	private float _shipVelocityFor1Damage_kps = -1f;
}
