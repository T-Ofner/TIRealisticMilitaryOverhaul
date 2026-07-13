using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

// Token: 0x020003DB RID: 987
public class TIMissileTemplate : TIProjectileWeaponTemplate
{
	// Token: 0x17000294 RID: 660
	// (get) Token: 0x06001396 RID: 5014 RVA: 0x0005C329 File Offset: 0x0005A529
	public override TIMissileTemplate ref_missileWeapon
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x06001397 RID: 5015 RVA: 0x0005C32C File Offset: 0x0005A52C
	public override WeaponClass weaponClass
	{
		get
		{
			return WeaponClass.Missile;
		}
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06001398 RID: 5016 RVA: 0x0005C32F File Offset: 0x0005A52F
	public override bool isMissileWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06001399 RID: 5017 RVA: 0x0005C332 File Offset: 0x0005A532
	public override bool staticLauncher
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x0600139A RID: 5018 RVA: 0x0005C335 File Offset: 0x0005A535
	public override bool canBombardThroughAtmosphere
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x0600139B RID: 5019 RVA: 0x0005C338 File Offset: 0x0005A538
	public override string ammoIconPath
	{
		get
		{
			return "ui_spacecombat/ICO_remaining_ammo_missile";
		}
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x0005C33F File Offset: 0x0005A53F
	protected override List<FireMode> GetAllowedFireModes()
	{
		return new List<FireMode>
		{
			FireMode.Offense,
			FireMode.Defense,
			FireMode.Focus
		};
	}

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x0600139D RID: 5021 RVA: 0x0005C35B File Offset: 0x0005A55B
	public float acceleration_mps2
	{
		get
		{
			return this.acceleration_g * 9.80665f;
		}
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x0005C36C File Offset: 0x0005A56C
	public override DamageType GetDamageType()
	{
		switch (this.warheadClass)
		{
		case WarheadClass.Explosive:
		case WarheadClass.Antimatter:
			return DamageType.Explosive;
		case WarheadClass.Nuclear:
		case WarheadClass.ShapedNuclear:
			return DamageType.Nuclear;
		}
		return DamageType.Kinetic;
	}

	// Token: 0x1700029B RID: 667
	// (get) Token: 0x0600139F RID: 5023 RVA: 0x0005C3A5 File Offset: 0x0005A5A5
	public bool AOEWeapon
	{
		get
		{
			return this.warheadClass == WarheadClass.Nuclear || this.warheadClass == WarheadClass.ShapedNuclear || this.warheadClass == WarheadClass.Antimatter;
		}
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x060013A0 RID: 5024 RVA: 0x0005C3C4 File Offset: 0x0005A5C4
	public override float EstimatedImpactVelocity_kps
	{
		get
		{
			return this.deltaV_kps * 0.5f;
		}
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x0005C3D4 File Offset: 0x0005A5D4
	public override float EstimateChanceToHit(float range_km, TISpaceShipState targetState = null, TISpaceShipTemplate targetTemplate = null, float overrideTargetAcceleration_mps2 = -1f)
	{
		bool flag = false;
		float num = -1f;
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
		if ((targetState != null || targetTemplate != null) && range_km > 0f)
		{
			float num2 = this.acceleration_mps2 - num;
			float num3 = this.deltaV_kps * 1000f / this.acceleration_mps2;
			flag = 0.5f * num2 * Mathf.Pow(num3, 2f) < range_km;
			float num4;
			if (targetState != null)
			{
				num4 = targetState.currentDeltaV_kps;
			}
			else
			{
				num4 = targetTemplate.baseCruiseDeltaV_kps(false);
			}
			if (flag && targetState != null && num4 < this.deltaV_kps)
			{
				flag = false;
			}
		}
		return Mathf.Pow(base.EstimateChanceToHit(range_km, targetState, targetTemplate, overrideTargetAcceleration_mps2), 0.3f) * (flag ? 0.5f : 1f);
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x0005C4B4 File Offset: 0x0005A6B4
	public override float EstimateDPS(float expectedRange_km, TISpaceShipTemplate target, bool applyOverkillPenalty)
	{
		return base.EstimateDPS(expectedRange_km, target, applyOverkillPenalty);
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x0005C4BF File Offset: 0x0005A6BF
	public override float EnergyUsage_GJ(float extraInput_MW = 0f)
	{
		return 0f;
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x0005C4C6 File Offset: 0x0005A6C6
	public override float HeatGeneration_GJ(float extraInput_MJ = 0f)
	{
		return 0f;
	}

	// Token: 0x1700029D RID: 669
	// (get) Token: 0x060013A5 RID: 5029 RVA: 0x0005C4CD File Offset: 0x0005A6CD
	public override bool selfPowered
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x0005C4D0 File Offset: 0x0005A6D0
	protected override float KineticEnergyDamage_MJ(float finalVelocity_kps, float warheadMass_kg)
	{
		switch (this.warheadClass)
		{
		case WarheadClass.Explosive:
			return 0.1f * (0.5f * warheadMass_kg * Mathf.Pow(finalVelocity_kps * 1000f, 2f) * 1E-06f);
		default:
			return 0.5f * warheadMass_kg * Mathf.Pow(finalVelocity_kps * 1000f, 2f) * 1E-06f;
		case WarheadClass.Nuclear:
		case WarheadClass.ShapedNuclear:
		case WarheadClass.Antimatter:
			return 0f;
		}
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x0005C550 File Offset: 0x0005A750
	public override float DamageAtRange_MJ(float range_km, float targetCrossSection_m, CombatWeaponCarrierState attacker, float finalVelocity_kps = 0f, float warheadMass_kg = 0f, bool applyChipping = true)
	{
		float num = (this.flatDamage_MJ + this.KineticEnergyDamage_MJ(finalVelocity_kps, warheadMass_kg)) * (applyChipping ? (1f - this.flatChipping) : 1f);
		float num2 = num;
		WarheadClass warheadClass = this.warheadClass;
		if (warheadClass <= WarheadClass.Fragmentation)
		{
			num2 += TIEffectsState.SumEffectsModifiers(Context.ShipConvMissileDamage, (attacker != null) ? attacker.GetFaction() : null, num, null);
			float num3 = num2;
			float? num4;
			if (attacker == null)
			{
				num4 = null;
			}
			else
			{
				TISpaceShipState tispaceShipState = attacker.ref_shipCarrier();
				num4 = ((tispaceShipState != null) ? new float?(tispaceShipState.SumOfficerEffectsModifiers(OfficerEffectType.MissileDamage, num)) : null);
			}
			float? num5 = num4;
			num2 = num3 + num5.GetValueOrDefault();
			float num6 = num2;
			float? num7;
			if (attacker == null)
			{
				num7 = null;
			}
			else
			{
				TISpaceShipState tispaceShipState2 = attacker.ref_shipCarrier();
				num7 = ((tispaceShipState2 != null) ? new float?(tispaceShipState2.SumOfficerEffectsModifiers(OfficerEffectType.GlobalDamage, num)) : null);
			}
			num5 = num7;
			num2 = num6 + num5.GetValueOrDefault();
		}
		return num2;
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x0005C628 File Offset: 0x0005A828
	public override float BaseDamageAtRange_MJ(float range_km, bool applyChipping = true)
	{
		return (this.flatDamage_MJ + this.KineticEnergyDamage_MJ(this.deltaV_kps, this.warheadMass_kg)) * (applyChipping ? (1f - this.flatChipping) : 1f);
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x0005C65C File Offset: 0x0005A85C
	public float RangeAtOneDamage_km(WarheadClass warheadClass)
	{
		switch (warheadClass)
		{
		case WarheadClass.Nuclear:
		case WarheadClass.Antimatter:
			return Mathf.Sqrt(this.flatDamage_MJ / 12.566371f / 1000f) / 20f;
		case WarheadClass.ShapedNuclear:
		{
			float num = Mathf.Tan(0.017453292f * this.shapedChargeAngle);
			return Mathf.Sqrt(this.flatDamage_MJ * 0.1f) / 3.1415927f / num / 1000f / 20f;
		}
		default:
			Debug.LogError("Invalid Warhead Type for calculating range for 1 unit of damage.");
			return 0f;
		}
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x0005C6E4 File Offset: 0x0005A8E4
	public override Damage GetComplexDamage(float range_km, IDamageableType targetType, float targetCrossSectionalArea_m2, float relativeVelocity_kps = -1f, CombatWeaponCarrierState attacker = null, TIFactionState attackingFaction = null, float warheadMassOverride_kg = -1f)
	{
		DamageType damageType = this.GetDamageType();
		if (this.AOEWeapon && targetType == IDamageableType.StationModule)
		{
			return new Damage(this, 0f, damageType, this.flatDamage_MJ / 20f, 0f, 0, attackingFaction);
		}
		if (relativeVelocity_kps < 0f)
		{
			relativeVelocity_kps = this.EstimatedImpactVelocity_kps;
		}
		DamageBreakdown damageBreakdown = this.DamageAtRange_points(0f, targetCrossSectionalArea_m2, attacker, relativeVelocity_kps, this.warheadMass_kg, true);
		float num = (this.AOEWeapon ? 0f : damageBreakdown.chippingDamage_Points);
		int num2 = (this.AOEWeapon ? ((int)damageBreakdown.chippingDamage_Points) : 0);
		return new Damage(this, 0f, damageType, damageBreakdown.directDamage_Points, num, num2, attackingFaction);
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x0005C790 File Offset: 0x0005A990
	public override string SpecificDescriptionData()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.SpecificDescriptionData());
		stringBuilder.AppendLine(this.GetLocalizedWarheadTypeAndChipping());
		if (this.warheadClass == WarheadClass.ShapedNuclear)
		{
			stringBuilder.AppendLine(this.GetLocalizedShapeChargeAngle());
		}
		if (this.AOEWeapon)
		{
			stringBuilder.AppendLine(this.GetLocalizedEffectiveAOE());
		}
		stringBuilder.AppendLine(this.GetLocalizedAcceleration());
		stringBuilder.AppendLine(this.GetLocalizedDV());
		return stringBuilder.ToString();
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x0005C808 File Offset: 0x0005AA08
	public string GetLocalizedWarheadTypeAndChipping()
	{
		string text = Loc.T("TIMissileTemplate.Warhead." + this.warheadClass.ToString(), new object[] { this.flatChipping.ToPercent("P0") });
		return Loc.T("TIMissileTemplate.Warhead", new object[] { text });
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x0005C863 File Offset: 0x0005AA63
	public string GetLocalizedWarheadType()
	{
		return Loc.T("TIMissileTemplate.WarheadType." + this.warheadClass.ToString());
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x0005C888 File Offset: 0x0005AA88
	public string GetLocalizedAcceleration()
	{
		return Loc.T("TIMissileTemplate.Acc", new object[] { TIUtilities.FormatSmallNumber(this.acceleration_g, 7, 0, true, false) });
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x0005C8B8 File Offset: 0x0005AAB8
	public string GetLocalizedDV()
	{
		return Loc.T("TIMissileTemplate.DV", new object[] { TIUtilities.FormatSmallNumber(this.deltaV_kps, 7, 0, true, false) });
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x0005C8E8 File Offset: 0x0005AAE8
	public string GetLocalizedShapeChargeAngle()
	{
		return Loc.T("TIMissileTemplate.ShapedNuclearAngle", new object[] { TIUtilities.FormatSmallNumber(this.shapedChargeAngle, 7, 0, true, false) });
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x0005C918 File Offset: 0x0005AB18
	public string GetLocalizedEffectiveAOE()
	{
		float num = this.RangeAtOneDamage_km(this.warheadClass);
		switch (this.warheadClass)
		{
		case WarheadClass.Nuclear:
		case WarheadClass.Antimatter:
			return Loc.T("TIMissileTemplate.EffectiveAOERange_Sphere", new object[] { num.ToString("N0") });
		case WarheadClass.ShapedNuclear:
			return Loc.T("TIMissileTemplate.EffectiveAOERange_Cone", new object[] { num.ToString("N0") });
		default:
			return string.Empty;
		}
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x0005C994 File Offset: 0x0005AB94
	public override float GetSurfaceImpactVelocity_kps(TISpaceBodyState spaceBody, float altitude_km)
	{
		float num = (float)spaceBody.meanRadius_m + altitude_km * 1000f;
		float num2 = (float)Mathd.Sqrt(spaceBody.mu / (double)num);
		float num3 = this.deltaV_kps * 1000f;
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
			return num13;
		}
		return num9;
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x0005CAEF File Offset: 0x0005ACEF
	public override bool CanOnlyDefensivelyTargetMissiles()
	{
		return this.defenseMode;
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x0005CAF7 File Offset: 0x0005ACF7
	public override float EffectiveRangeAgainstProjectiles_km()
	{
		return this.targetingRange_km;
	}

	// Token: 0x04001135 RID: 4405
	public float acceleration_g;

	// Token: 0x04001136 RID: 4406
	public float deltaV_kps;

	// Token: 0x04001137 RID: 4407
	public float rotation_degps;

	// Token: 0x04001138 RID: 4408
	public float thrustRamp_s;

	// Token: 0x04001139 RID: 4409
	public float turnRamp_s;

	// Token: 0x0400113A RID: 4410
	public float maneuver_angle;

	// Token: 0x0400113B RID: 4411
	public WarheadClass warheadClass;

	// Token: 0x0400113C RID: 4412
	public float shapedChargeAngle;

	// Token: 0x0400113D RID: 4413
	public const float shapedChargeEfficiency = 0.1f;
}
