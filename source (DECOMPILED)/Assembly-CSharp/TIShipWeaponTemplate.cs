using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

// Token: 0x020003D2 RID: 978
public abstract class TIShipWeaponTemplate : TIShipPartTemplate
{
	// Token: 0x060012D9 RID: 4825 RVA: 0x00059992 File Offset: 0x00057B92
	public override float AIScoringValueForResearch()
	{
		return 8f * this.GenericScore();
	}

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x060012DA RID: 4826
	public abstract WeaponClass weaponClass { get; }

	// Token: 0x060012DB RID: 4827
	public abstract float EnergyUsage_GJ(float extraInput_MJ = 0f);

	// Token: 0x060012DC RID: 4828
	public abstract float HeatGeneration_GJ(float extraInput_MJ = 0f);

	// Token: 0x060012DD RID: 4829
	public abstract float chipping(float range_km = 0f);

	// Token: 0x060012DE RID: 4830
	public abstract bool hasMagazine();

	// Token: 0x060012DF RID: 4831 RVA: 0x000599A0 File Offset: 0x00057BA0
	public virtual bool magazineRequiresResources()
	{
		return this.hasMagazine();
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x060012E0 RID: 4832 RVA: 0x000599A8 File Offset: 0x00057BA8
	public virtual bool staticLauncher
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x060012E1 RID: 4833 RVA: 0x000599AB File Offset: 0x00057BAB
	public virtual bool canBombardThroughAtmosphere
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x000599AE File Offset: 0x00057BAE
	public virtual bool CanOnlyDefensivelyTargetMissiles()
	{
		return false;
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x060012E3 RID: 4835 RVA: 0x000599B1 File Offset: 0x00057BB1
	public virtual bool selfPowered
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060012E4 RID: 4836
	public abstract float DamageAtRange_MJ(float range_km, float targetCrossSection_m, CombatWeaponCarrierState attacker, float finalVelocity_kps = 0f, float warheadMass_kg = 0f, bool applyChipping = true);

	// Token: 0x060012E5 RID: 4837
	public abstract float BaseDamageAtRange_MJ(float range_km, bool applyChipping = true);

	// Token: 0x060012E6 RID: 4838
	public abstract Damage GetComplexDamage(float range_km, IDamageableType targetType, float targetCrossSectionalArea_m2, float relativeVelocity_kps = -1f, CombatWeaponCarrierState attacker = null, TIFactionState attackingFaction = null, float warheadMassOverride_kg = -1f);

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x060012E7 RID: 4839 RVA: 0x000599B4 File Offset: 0x00057BB4
	public string combatIconResource
	{
		get
		{
			return this.iconResource;
		}
	}

	// Token: 0x060012E8 RID: 4840
	public abstract float EffectiveRangeAgainstProjectiles_km();

	// Token: 0x060012E9 RID: 4841 RVA: 0x000599BC File Offset: 0x00057BBC
	public float GetGffectiveRange_km(IDamageable target)
	{
		if (target.damageableType != IDamageableType.BallisticProjectile && target.damageableType != IDamageableType.Missile)
		{
			return this.targetingRange_km;
		}
		return this.EffectiveRangeAgainstProjectiles_km();
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x060012EA RID: 4842 RVA: 0x000599DD File Offset: 0x00057BDD
	public override TIShipWeaponTemplate ref_weapon
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x060012EB RID: 4843 RVA: 0x000599E0 File Offset: 0x00057BE0
	public override bool isWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x000599E3 File Offset: 0x00057BE3
	protected virtual List<FireMode> GetAllowedFireModes()
	{
		return new List<FireMode>
		{
			FireMode.Offense,
			FireMode.Defense,
			FireMode.Guardian,
			FireMode.Focus
		};
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x060012ED RID: 4845 RVA: 0x00059A08 File Offset: 0x00057C08
	public virtual FireMode DefaultFireMode
	{
		get
		{
			if (this.attackMode && this.defenseMode && this.GetActualFireModes(false).Contains(FireMode.Guardian))
			{
				return FireMode.Guardian;
			}
			if (this.attackMode && this.defenseMode && this.GetActualFireModes(false).Contains(FireMode.Offense))
			{
				return FireMode.Offense;
			}
			if (this.attackMode && this.defenseMode)
			{
				return FireMode.Focus;
			}
			if (!this.attackMode)
			{
				return FireMode.Defense;
			}
			if (this.GetActualFireModes(false).Contains(FireMode.Offense))
			{
				return FireMode.Offense;
			}
			return FireMode.Focus;
		}
	}

	// Token: 0x060012EE RID: 4846
	public abstract DamageType GetDamageType();

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x060012EF RID: 4847 RVA: 0x00059A85 File Offset: 0x00057C85
	public float averageCooldown_s
	{
		get
		{
			if (this.salvo_shots > 1)
			{
				return (this.cooldown_s + this.intraSalvoCooldown_s * (float)(this.salvo_shots - 1)) / (float)this.salvo_shots;
			}
			return this.cooldown_s;
		}
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x00059AB6 File Offset: 0x00057CB6
	public virtual float EstimateChanceToHit(float range_km, TISpaceShipState targetState = null, TISpaceShipTemplate targetTemplate = null, float overrideTargetAcceleration_mps2 = -1f)
	{
		return 1f;
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x00059AC0 File Offset: 0x00057CC0
	public virtual float EstimateDPS(float expectedRange_km, TISpaceShipTemplate target = null, bool applyOverkillPenalty = true)
	{
		float num = ((this.targetingRange_km >= expectedRange_km) ? (this.BaseDamageAtRange_points(expectedRange_km, false) * 0.3f) : 0f) + ((this.targetingRange_km >= 200f) ? (this.BaseDamageAtRange_points(200f, false) * 0.15f) : 0f) + ((this.targetingRange_km >= 500f) ? (this.BaseDamageAtRange_points(500f, false) * 0.25f) : 0f) + ((this.targetingRange_km >= 800f) ? (this.BaseDamageAtRange_points(800f, false) * 0.3f) : 0f);
		if (applyOverkillPenalty)
		{
			num = this.ApplyOverkillPenalty(num);
		}
		float num2 = this.EstimateChanceToHit(expectedRange_km, null, target, -1f);
		float num3 = 1f;
		if (this.isPointDefenseTargetable)
		{
			num3 = 0.25f;
		}
		return num * num2 * num3 / this.averageCooldown_s;
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x00059B9C File Offset: 0x00057D9C
	protected float ApplyOverkillPenalty(float damage)
	{
		float num = 100f;
		if (base.isAlien)
		{
			num /= 1.5f;
		}
		if (damage > num)
		{
			damage = num + Mathf.Pow(Mathf.Min(1000f, damage) - num, 0.5f);
		}
		return damage;
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x00059BE0 File Offset: 0x00057DE0
	public float ScoreForRole(ShipRole role)
	{
		float num;
		if (this._combatScoresForRoles.TryGetValue(role, out num))
		{
			return num;
		}
		float expectedCombatRange_km = role.GetExpectedCombatRange_km();
		float num2 = this.EstimateDPS(expectedCombatRange_km, null, true) * 55f;
		if (this.weaponClass == WeaponClass.Laser && this.attackMode)
		{
			num2 = Mathf.Max(1f, num2 * 0.75f);
		}
		if (this.weaponClass == WeaponClass.Missile && this.ref_missileWeapon.warheadClass == WarheadClass.ShapedNuclear)
		{
			num2 /= this.ref_missileWeapon.shapedChargeAngle;
		}
		return this._combatScoresForRoles[role] = num2;
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x00059C70 File Offset: 0x00057E70
	public float GetCuratedDesignScore(ShipRole role, IEnumerable<TIShipWeaponTemplate> allOptions, bool willUseRandomWeightedSelection)
	{
		TIShipWeaponTemplate.<>c__DisplayClass54_0 CS$<>8__locals1 = new TIShipWeaponTemplate.<>c__DisplayClass54_0();
		CS$<>8__locals1.role = role;
		float num = this.ScoreForRole(CS$<>8__locals1.role);
		bool flag = allOptions.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => x.isMagneticGunWeapon);
		bool flag2 = allOptions.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => x.isLaserWeapon);
		if (flag && this.isGunTypeWeapon)
		{
			IEnumerable<TIShipWeaponTemplate> enumerable = allOptions.Where<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => x.isGunTypeWeapon);
			CS$<>8__locals1.bestGunScore = num;
			float num2 = num;
			foreach (TIShipWeaponTemplate tishipWeaponTemplate in enumerable)
			{
				float num3 = tishipWeaponTemplate.ScoreForRole(CS$<>8__locals1.role);
				CS$<>8__locals1.bestGunScore = Mathf.Max(CS$<>8__locals1.bestGunScore, num3);
				num2 += num3;
			}
			num = CS$<>8__locals1.<GetCuratedDesignScore>g__GetAdjustedGunScore|3(num);
			if (willUseRandomWeightedSelection)
			{
				float num4 = enumerable.Sum<TIShipWeaponTemplate>((TIShipWeaponTemplate x) => base.<GetCuratedDesignScore>g__GetAdjustedGunScore|3(x.ScoreForRole(CS$<>8__locals1.role)));
				num *= num2 / num4;
			}
		}
		if (this.attackMode)
		{
			switch (CS$<>8__locals1.role)
			{
			case ShipRole.LS_Penetrator:
			case ShipRole.MS_Strike:
			case ShipRole.SS_Interceptor:
				if (this.isLaserWeapon || (this.isNavalGunWeapon && !flag2 && !flag))
				{
					num *= 10000000f;
				}
				else
				{
					num /= 10000000f;
				}
				break;
			case ShipRole.LM_Protector:
				if (!this.guardianMode || this.isMissileWeapon)
				{
					num /= 10000000f;
				}
				break;
			case ShipRole.LM_Interdictor:
			case ShipRole.MM_SpaceSuperiority:
			case ShipRole.SM_Patrol:
				if (this.isMagneticGunWeapon || this.isParticleWeapon)
				{
					num *= 10000000f;
				}
				else
				{
					num /= 10000000f;
				}
				break;
			case ShipRole.LL_Intruder:
			case ShipRole.ML_Standoff:
			case ShipRole.SL_Defender:
				if (this.isMissileWeapon || this.isPlasmaWeapon)
				{
					num *= 10000000f;
				}
				else
				{
					num /= 10000000f;
				}
				break;
			case ShipRole.LL_Bomber:
				if (this.attackMode && this.bombardmentValue > 0f && !this.isMissileWeapon)
				{
					num *= Mathf.Max(1f, this.bombardmentValue * this.bombardmentValue);
				}
				else
				{
					num /= 10000000f;
				}
				break;
			}
		}
		return num;
	}

	// Token: 0x060012F5 RID: 4853 RVA: 0x00059ED4 File Offset: 0x000580D4
	public float GenericScore()
	{
		if (this._combatScore <= 0f)
		{
			this._combatScore = (this.ScoreForRole(ShipRole.LL_Intruder) + this.ScoreForRole(ShipRole.MM_SpaceSuperiority) + this.ScoreForRole(ShipRole.SS_Interceptor)) / 3f;
		}
		return this._combatScore;
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x00059F0F File Offset: 0x0005810F
	public bool IsValidRefitPart(TIShipWeaponTemplate oldWeapon)
	{
		return this.weaponClass == oldWeapon.weaponClass && this.noseWeapon == oldWeapon.noseWeapon && this.internalSize == oldWeapon.internalSize;
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x00059F40 File Offset: 0x00058140
	public virtual DamageBreakdown DamageAtRange_points(float range_km, float defenderCrossSectionalArea_m2, CombatWeaponCarrierState attacker = null, float finalVelocity_kps = 0f, float warheadMass_kg = 0f, bool applyChipping = true)
	{
		float num = this.DamageAtRange_MJ(range_km, defenderCrossSectionalArea_m2, attacker, finalVelocity_kps, warheadMass_kg, false) / 20f;
		if (applyChipping)
		{
			float num2 = this.chipping(range_km);
			return new DamageBreakdown(num * (1f - num2), num * num2);
		}
		return new DamageBreakdown(num, 0f);
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x00059F8B File Offset: 0x0005818B
	public virtual float BaseDamageAtRange_points(float range_km, bool applyChipping = true)
	{
		return this.BaseDamageAtRange_MJ(range_km, applyChipping) / 20f;
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x00059F9B File Offset: 0x0005819B
	public float GetLocalBombardmentValue(TISpaceBodyState spaceBody)
	{
		if (this.bombardmentValue <= 0f || (!this.canBombardThroughAtmosphere && (spaceBody == null || spaceBody.restrictsOrbitalBombardment)))
		{
			return 0f;
		}
		return this.GenericScore();
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x00059FCC File Offset: 0x000581CC
	public float GetLocalBombardmentValue(TISpaceBodyState spaceBody, float range_km)
	{
		if (this.bombardmentValue <= 0f || (!this.canBombardThroughAtmosphere && (spaceBody == null || spaceBody.restrictsOrbitalBombardment)))
		{
			return 0f;
		}
		if (range_km <= TemplateManager.global.lowBombardmentAltitude_km)
		{
			return this.ScoreForRole(ShipRole.SS_Interceptor);
		}
		if (range_km <= TemplateManager.global.medBombardmentAltitude_km)
		{
			return this.ScoreForRole(ShipRole.MM_SpaceSuperiority);
		}
		return this.ScoreForRole(ShipRole.LL_Intruder);
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x060012FB RID: 4859 RVA: 0x0005A034 File Offset: 0x00058234
	public override int internalSize
	{
		get
		{
			switch (this.mount)
			{
			case Mount.TwoHullHoriz:
			case Mount.TwoHullVert:
			case Mount.TwoNoseHoriz:
			case Mount.TwoNoseVert:
				return 2;
			case Mount.ThreeHullHoriz:
			case Mount.ThreeNoseAngle:
				return 3;
			case Mount.FourHull:
			case Mount.FourNose:
				return 4;
			}
			return 1;
		}
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x060012FC RID: 4860 RVA: 0x0005A089 File Offset: 0x00058289
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			if (this.hullWeapon)
			{
				return new List<ShipModuleSlotType> { ShipModuleSlotType.HullHardPoint };
			}
			if (!this.noseWeapon)
			{
				return new List<ShipModuleSlotType>();
			}
			return new List<ShipModuleSlotType> { ShipModuleSlotType.NoseHardPoint };
		}
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x060012FD RID: 4861 RVA: 0x0005A0BB File Offset: 0x000582BB
	public bool guardianMode
	{
		get
		{
			return this.attackMode && this.defenseMode;
		}
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x060012FE RID: 4862 RVA: 0x0005A0D0 File Offset: 0x000582D0
	public bool noseWeapon
	{
		get
		{
			Mount mount = this.mount;
			return mount == Mount.HalfNose || mount - Mount.OneNose <= 4;
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x060012FF RID: 4863 RVA: 0x0005A0F4 File Offset: 0x000582F4
	public bool hullWeapon
	{
		get
		{
			Mount mount = this.mount;
			return mount - Mount.HalfHull <= 5;
		}
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06001300 RID: 4864 RVA: 0x0005A114 File Offset: 0x00058314
	public bool shipWeapon
	{
		get
		{
			Mount mount = this.mount;
			return mount - Mount.HalfNose <= 11;
		}
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06001301 RID: 4865 RVA: 0x0005A134 File Offset: 0x00058334
	public bool multiSlot
	{
		get
		{
			Mount mount = this.mount;
			return mount - Mount.TwoHullHoriz <= 3 || mount - Mount.TwoNoseHoriz <= 3;
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06001302 RID: 4866 RVA: 0x0005A158 File Offset: 0x00058358
	public override bool exoFighterPart
	{
		get
		{
			return this.fighterOnlyWeapon;
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06001303 RID: 4867 RVA: 0x0005A160 File Offset: 0x00058360
	public bool fighterOnlyWeapon
	{
		get
		{
			Mount mount = this.mount;
			return mount - Mount.HalfNose <= 1;
		}
	}

	// Token: 0x06001304 RID: 4868
	public abstract string SpecificDescriptionData();

	// Token: 0x06001305 RID: 4869 RVA: 0x0005A180 File Offset: 0x00058380
	public List<FireMode> GetActualFireModes(bool includeIdle = false)
	{
		List<FireMode> allowedFireModes = this.GetAllowedFireModes();
		List<FireMode> list = new List<FireMode>();
		if (includeIdle)
		{
			list.Add(FireMode.Idle);
		}
		if (this.attackMode)
		{
			if (allowedFireModes.Contains(FireMode.Focus))
			{
				list.Add(FireMode.Focus);
				if (this.isMissileWeapon)
				{
					list.Add(FireMode.Salvo);
				}
			}
			if (allowedFireModes.Contains(FireMode.Offense))
			{
				list.Add(FireMode.Offense);
				if (this.defenseMode)
				{
					list.Add(FireMode.Guardian);
				}
				if (this.isGunTypeWeapon && !this.isPlasmaWeapon)
				{
					list.Add(FireMode.Bracket);
				}
			}
		}
		if (this.defenseMode)
		{
			list.Add(FireMode.Defense);
		}
		return list;
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x0005A214 File Offset: 0x00058414
	public override string GetDescriptionData(TISpaceShipState ship = null, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.isParticleWeapon && this.defenseMode && this.CanOnlyDefensivelyTargetMissiles())
		{
			stringBuilder.AppendLine(Loc.T("TIParticleWeaponTemplate.Defense.MissilesOnly"));
		}
		else if (this.isParticleWeapon && this.defenseMode && !this.CanOnlyDefensivelyTargetMissiles() && this.ref_particleWeapon.heatFraction < 1f)
		{
			stringBuilder.AppendLine(Loc.T("TIParticleWeaponTemplate.Defense.ReducedEffectiveness"));
		}
		stringBuilder.AppendLine(this.GetLocalizedMountType());
		stringBuilder.AppendLine(this.GetLocalizedMass(prospective ? null : shipTemplate));
		if (this.crew > 0)
		{
			stringBuilder.AppendLine(base.GetLocalizedCrew());
		}
		if (splitFireModes)
		{
			stringBuilder.AppendLine(this.GetLocalizedSplitFireModes());
		}
		else
		{
			stringBuilder.AppendLine(this.GetLocalizedFireModes());
		}
		stringBuilder.Append(this.SpecificDescriptionData());
		if (this.salvo_shots > 1)
		{
			stringBuilder.AppendLine(this.GetCombinedSalvoData());
		}
		if (this.targetingRange_km > 0f)
		{
			stringBuilder.AppendLine(this.GetLocalizedTargetingRange());
		}
		if (this.defenseMode && this.EffectiveRangeAgainstProjectiles_km() != this.targetingRange_km)
		{
			stringBuilder.AppendLine(this.GetLocalizedDefenseTargetingRange(shipTemplate ?? ((ship != null) ? ship.template : null) ?? null));
		}
		if (this.EnergyUsage_GJ(0f) > 0f)
		{
			stringBuilder.AppendLine(this.GetLocalizedEnergyUsage());
		}
		stringBuilder.AppendLine(this.GetLocalizedCost());
		if (this.hasMagazine())
		{
			stringBuilder.AppendLine(this.GetLocalizedMagazineMaxAmmoCount(prospective ? null : shipTemplate));
		}
		if (this.magazineRequiresResources())
		{
			stringBuilder.AppendLine(this.GetLocalizedMagazineCost(prospective ? null : shipTemplate));
		}
		stringBuilder.AppendLine(this.GetLocalizedBombardmentDetail());
		if (this.isMissileWeapon && this.ref_missileWeapon.AOEWeapon)
		{
			stringBuilder.AppendLine(Loc.T("TIMissileTemplate.NoSalvage"));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x0005A3F8 File Offset: 0x000585F8
	public string GetTruncatedDescriptionData(TISpaceShipState ship = null, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(this.GetLocalizedMountType());
		stringBuilder.AppendLine(this.GetLocalizedPowerAndDamageAtRange(500f));
		if (this.targetingRange_km > 0f)
		{
			stringBuilder.AppendLine(this.GetLocalizedTargetingRange());
		}
		if (this.isMissileWeapon)
		{
			if (!this.fighterOnlyWeapon)
			{
				stringBuilder.AppendLine(this.ref_missileWeapon.GetLocalizedDV());
			}
			if (this.ref_missileWeapon.warheadClass == WarheadClass.ShapedNuclear)
			{
				stringBuilder.AppendLine(this.ref_missileWeapon.GetLocalizedShapeChargeAngle());
			}
			if (this.ref_missileWeapon.warheadClass == WarheadClass.ShapedNuclear || this.ref_missileWeapon.warheadClass == WarheadClass.Nuclear || this.ref_missileWeapon.warheadClass == WarheadClass.Antimatter)
			{
				stringBuilder.AppendLine(this.ref_missileWeapon.GetLocalizedEffectiveAOE());
			}
			stringBuilder.AppendLine(this.ref_projectileWeapon.GetLocalizedMagazineMaxAmmoCount(null));
		}
		if (this.defenseMode && this.EffectiveRangeAgainstProjectiles_km() != this.targetingRange_km)
		{
			stringBuilder.AppendLine(this.GetLocalizedDefenseTargetingRange(shipTemplate ?? ((ship != null) ? ship.template : null) ?? null));
		}
		stringBuilder.AppendLine(this.GetLocalizedCost());
		return stringBuilder.ToString();
	}

	// Token: 0x06001308 RID: 4872 RVA: 0x0005A524 File Offset: 0x00058724
	public string GetLocalizedMountType()
	{
		string text = (this.multiSlot ? "UI.Fleets.WeaponMountDataMult" : "UI.Fleets.WeaponMountDataOne");
		string text2 = (this.noseWeapon ? Loc.T("UI.Fleets.Nose") : Loc.T("UI.Fleets.Hull"));
		return Loc.T(text, new object[]
		{
			text2,
			this.internalSize.ToString("N0")
		});
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x0005A58C File Offset: 0x0005878C
	public string GetLocalizedMass(TISpaceShipTemplate shipTemplate = null)
	{
		float num = this.buildMass_tons((shipTemplate != null) ? shipTemplate.magazineModuleMultiplier : 0f, 0f, 0f, 0f, false);
		return Loc.T("UI.Fleets.Mass", new object[] { TIUtilities.FormatBigOrSmallNumber(num, 1, 7, 0, false, false) });
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x0005A5E0 File Offset: 0x000587E0
	public string GetLocalizedFireModes()
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<FireMode> actualFireModes = this.GetActualFireModes(false);
		for (int i = 0; i < actualFireModes.Count; i++)
		{
			stringBuilder.Append(Loc.T("UI.Fleets." + actualFireModes[i].ToString()));
			if (i < actualFireModes.Count - 1)
			{
				stringBuilder.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
		}
		return Loc.T("UI.Fleets.FireModes", new object[] { stringBuilder.ToString() });
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x0005A66C File Offset: 0x0005886C
	public string GetLocalizedSplitFireModes()
	{
		List<FireMode> actualFireModes = this.GetActualFireModes(false);
		if (actualFireModes.Count < 4)
		{
			return this.GetLocalizedFireModes();
		}
		int num = (actualFireModes.Count + 1) / 2;
		StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Fleets.ModuleTable.FireModes")).Append(Loc.T("UI.Nation.RelationsFeedback", new object[] { string.Empty }).Trim());
		stringBuilder.Append("<line-height=0.01%>").Append(Environment.NewLine).Append("<align=\"right\">");
		for (int i = 0; i < num; i++)
		{
			stringBuilder.Append(Loc.T("UI.Fleets." + actualFireModes[i].ToString()));
			if (i < actualFireModes.Count - 1)
			{
				stringBuilder.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
		}
		stringBuilder.Append("</align></line-height>").Append(Environment.NewLine).Append("<align=\"right\">");
		for (int j = num; j < actualFireModes.Count; j++)
		{
			stringBuilder.Append(Loc.T("UI.Fleets." + actualFireModes[j].ToString()));
			if (j < actualFireModes.Count - 1)
			{
				stringBuilder.Append(Loc.T("UI.Global.SerialDividerWithSpace"));
			}
		}
		stringBuilder.Append("</align>");
		return stringBuilder.ToString();
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x0005A7D4 File Offset: 0x000589D4
	public virtual string GetLocalizedTargetingRange()
	{
		if (this.defenseMode && !this.attackMode)
		{
			return Loc.T("TIWeaponTemplate.DefenseTargetingRange", new object[] { this.targetingRange_km.ToString("N0") });
		}
		return Loc.T("TIWeaponTemplate.TargetingRange", new object[] { this.targetingRange_km.ToString("N0") });
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x0005A838 File Offset: 0x00058A38
	public virtual string GetLocalizedDefenseTargetingRange(TISpaceShipTemplate template = null)
	{
		return Loc.T("TIWeaponTemplate.DefenseTargetingRange", new object[] { this.EffectiveRangeAgainstProjectiles_km().ToString("N0") });
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x0005A86C File Offset: 0x00058A6C
	public string GetLocalizedEnergyUsage()
	{
		return Loc.T("TIWeaponTemplate.EnergyUsageGJ", new object[] { TIUtilities.FormatBigOrSmallNumber(this.EnergyUsage_GJ(0f), 1, 7, 0, false, false) });
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x0005A8A1 File Offset: 0x00058AA1
	public string GetLocalizedMagazineMaxAmmoCount(TISpaceShipTemplate shipTemplate = null)
	{
		return Loc.T("TIProjectileWeaponTemplate.Magazine", new object[] { this.ref_projectileWeapon.FullAmmoCount_Max(shipTemplate) });
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x0005A8C8 File Offset: 0x00058AC8
	public string GetLocalizedMagazineCost(TISpaceShipTemplate shipTemplate = null)
	{
		float num = ((shipTemplate != null) ? shipTemplate.magazineModuleMultiplier : 0f);
		TIResourcesCost tiresourcesCost = this.ref_projectileWeapon.magazineCost(num);
		return Loc.T("UI.Fleets.MagazineCost", new object[] { tiresourcesCost.ToString("Relevant", false, false, null, false, FactionResource.None) });
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x0005A918 File Offset: 0x00058B18
	public string GetLocalizedCooldown()
	{
		if (this.salvo_shots <= 1)
		{
			return Loc.T("TIWeaponTemplate.Cooldown", new object[] { TIUtilities.FormatSmallNumber(this.cooldown_s, 7, 0, true, false) });
		}
		return Loc.T("TIWeaponTemplate.CooldownBetweenSalvos", new object[] { TIUtilities.FormatSmallNumber(this.cooldown_s, 7, 0, true, false) });
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x0005A974 File Offset: 0x00058B74
	public string GetCombinedSalvoData()
	{
		return Loc.T("TIWeaponTemplate.CombinedSalvoData", new object[]
		{
			this.salvo_shots.ToString(),
			TIUtilities.FormatSmallNumber((float)(this.salvo_shots - 1) * this.intraSalvoCooldown_s, 7, 0, true, false)
		});
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x0005A9BB File Offset: 0x00058BBB
	public string GetLocalizedSalvoShotCount()
	{
		return Loc.T("TIWeaponTemplate.SalvoShotCount", new object[] { this.salvo_shots.ToString() });
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x0005A9DC File Offset: 0x00058BDC
	public string GetLocalizedSalvoCooldown()
	{
		return Loc.T("TIWeaponTemplate.SalvoCooldown", new object[] { TIUtilities.FormatSmallNumber(this.intraSalvoCooldown_s, 7, 0, true, false) });
	}

	// Token: 0x06001315 RID: 4885
	public abstract string GetLocalizedPowerAndDamageAtRange(float range);

	// Token: 0x06001316 RID: 4886 RVA: 0x0005AA0C File Offset: 0x00058C0C
	public string GetLocalizedBombardmentDetail()
	{
		if (this.bombardmentValue <= 0f)
		{
			return Loc.T("UI.Fleets.Bombardment", new object[] { Loc.T("UI.Fleets.Bombardment_No") });
		}
		if (this.canBombardThroughAtmosphere)
		{
			return Loc.T("UI.Fleets.Bombardment", new object[] { Loc.T("UI.Fleets.Bombardment_Yes") });
		}
		return Loc.T("UI.Fleets.Bombardment", new object[] { Loc.T("UI.Fleets.Bombardment_NoAtmo") });
	}

	// Token: 0x04001104 RID: 4356
	public Mount mount;

	// Token: 0x04001105 RID: 4357
	public bool attackMode;

	// Token: 0x04001106 RID: 4358
	public bool defenseMode;

	// Token: 0x04001107 RID: 4359
	public float baseWeaponMass_tons;

	// Token: 0x04001108 RID: 4360
	public float cooldown_s;

	// Token: 0x04001109 RID: 4361
	public int salvo_shots = 1;

	// Token: 0x0400110A RID: 4362
	public float intraSalvoCooldown_s;

	// Token: 0x0400110B RID: 4363
	public float efficiency;

	// Token: 0x0400110C RID: 4364
	public float bombardmentValue;

	// Token: 0x0400110D RID: 4365
	public float flatDamage_MJ;

	// Token: 0x0400110E RID: 4366
	public float targetingRange_km;

	// Token: 0x0400110F RID: 4367
	public float pivotRange_deg;

	// Token: 0x04001110 RID: 4368
	public bool isPointDefenseTargetable;

	// Token: 0x04001111 RID: 4369
	protected float _combatScore = -1f;

	// Token: 0x04001112 RID: 4370
	protected Dictionary<ShipRole, float> _combatScoresForRoles = new Dictionary<ShipRole, float>();

	// Token: 0x04001113 RID: 4371
	public string effectResource;

	// Token: 0x04001114 RID: 4372
	public string fireSoundFXResource;

	// Token: 0x04001115 RID: 4373
	protected const float MIN_PD_TARGETING_RANGE = 200f;
}
