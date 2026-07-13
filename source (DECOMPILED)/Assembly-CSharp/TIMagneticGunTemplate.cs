using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

// Token: 0x020003DA RID: 986
public class TIMagneticGunTemplate : TIGunTypeWeaponTemplate
{
	// Token: 0x17000290 RID: 656
	// (get) Token: 0x0600138C RID: 5004 RVA: 0x0005C1E1 File Offset: 0x0005A3E1
	public override WeaponClass weaponClass
	{
		get
		{
			return WeaponClass.Magnetic;
		}
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x0600138D RID: 5005 RVA: 0x0005C1E4 File Offset: 0x0005A3E4
	public override bool canBombardThroughAtmosphere
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x0600138E RID: 5006 RVA: 0x0005C1E7 File Offset: 0x0005A3E7
	public override bool isMagneticGunWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x0600138F RID: 5007 RVA: 0x0005C1EA File Offset: 0x0005A3EA
	public override float minDamageForPDToFire
	{
		get
		{
			return TemplateManager.global.DP_FireAtMagRound;
		}
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x0005C1F6 File Offset: 0x0005A3F6
	public override float EnergyUsage_GJ(float extraInput_MW = 0f)
	{
		return 0.5f * this.ammoMass_kg * (Mathf.Pow(this.muzzleVelocity_kps * 1000f, 2f) / this.efficiency) * 1E-09f;
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x0005C228 File Offset: 0x0005A428
	protected override float KineticEnergyDamage_MJ(float finalVelocity_kps, float warheadMass_kg)
	{
		return 0.5f * warheadMass_kg * Mathf.Pow(finalVelocity_kps * 1000f, 2f) * 1E-06f;
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x0005C249 File Offset: 0x0005A449
	public override float HeatGeneration_GJ(float extraInput_MJ = 0f)
	{
		return this.EnergyUsage_GJ(extraInput_MJ) * (1f - this.efficiency);
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x0005C260 File Offset: 0x0005A460
	public override float DamageAtRange_MJ(float range_km, float targetCrossSection_m, CombatWeaponCarrierState attacker = null, float finalVelocity_kps = 0f, float warheadMass_kg = 0f, bool applyChipping = true)
	{
		float num = this.KineticEnergyDamage_MJ(finalVelocity_kps, warheadMass_kg) * (applyChipping ? (1f - this.flatChipping) : 1f);
		float num2 = num;
		float num3 = TIEffectsState.SumEffectsModifiers(Context.ShipMagDamage, (attacker != null) ? attacker.GetFaction() : null, num, null);
		float? num4;
		if (attacker == null)
		{
			num4 = null;
		}
		else
		{
			TISpaceShipState tispaceShipState = attacker.ref_shipCarrier();
			num4 = ((tispaceShipState != null) ? new float?(tispaceShipState.SumOfficerEffectsModifiers(OfficerEffectType.GunDamage, num)) : null);
		}
		float? num5 = num4;
		float num6 = num3 + num5.GetValueOrDefault();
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
		return num2 + (num6 + num5.GetValueOrDefault());
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x0005C31E File Offset: 0x0005A51E
	public override DamageType GetDamageType()
	{
		return DamageType.Kinetic;
	}
}
