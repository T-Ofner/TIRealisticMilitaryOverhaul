using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003C5 RID: 965
public abstract class TIShipPartTemplate : TIDataTemplate
{
	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06001222 RID: 4642 RVA: 0x00057ABC File Offset: 0x00055CBC
	public virtual List<ShipModuleSlotType> allowedSlots { get; }

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06001223 RID: 4643 RVA: 0x00057AC4 File Offset: 0x00055CC4
	public virtual int internalSize
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x06001224 RID: 4644 RVA: 0x00057AC7 File Offset: 0x00055CC7
	public virtual bool hasModel
	{
		get
		{
			return this.modelResource != null;
		}
	}

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06001225 RID: 4645 RVA: 0x00057AD4 File Offset: 0x00055CD4
	public float hitPoints
	{
		get
		{
			float? num = this.hp;
			if (num == null)
			{
				return (float)(3 * this.internalSize);
			}
			return num.GetValueOrDefault();
		}
	}

	// Token: 0x06001226 RID: 4646
	public abstract float buildMass_tons(float value1 = 0f, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false);

	// Token: 0x06001227 RID: 4647
	public abstract TIResourcesCost buildCost(float value = 0f, float value2 = 0f);

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06001228 RID: 4648 RVA: 0x00057B02 File Offset: 0x00055D02
	public virtual TIDriveTemplate ref_drive
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x06001229 RID: 4649 RVA: 0x00057B05 File Offset: 0x00055D05
	public virtual TIPowerPlantTemplate ref_powerPlant
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000205 RID: 517
	// (get) Token: 0x0600122A RID: 4650 RVA: 0x00057B08 File Offset: 0x00055D08
	public virtual TIBatteryTemplate ref_battery
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x0600122B RID: 4651 RVA: 0x00057B0B File Offset: 0x00055D0B
	public virtual TIRadiatorTemplate ref_radiator
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x0600122C RID: 4652 RVA: 0x00057B0E File Offset: 0x00055D0E
	public virtual TIHeatSinkTemplate ref_heatSink
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x0600122D RID: 4653 RVA: 0x00057B11 File Offset: 0x00055D11
	public virtual TIUtilityModuleTemplate ref_utilityModule
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x0600122E RID: 4654 RVA: 0x00057B14 File Offset: 0x00055D14
	public virtual TIShipArmorTemplate ref_armor
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x0600122F RID: 4655 RVA: 0x00057B17 File Offset: 0x00055D17
	public virtual TIShipWeaponTemplate ref_weapon
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06001230 RID: 4656 RVA: 0x00057B1A File Offset: 0x00055D1A
	public virtual TIBeamWeaponTemplate ref_beamWeapon
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x06001231 RID: 4657 RVA: 0x00057B1D File Offset: 0x00055D1D
	public virtual TILaserWeaponTemplate ref_laserWeapon
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700020D RID: 525
	// (get) Token: 0x06001232 RID: 4658 RVA: 0x00057B20 File Offset: 0x00055D20
	public virtual TIParticleWeaponTemplate ref_particleWeapon
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x06001233 RID: 4659 RVA: 0x00057B23 File Offset: 0x00055D23
	public virtual TIMissileTemplate ref_missileWeapon
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x06001234 RID: 4660 RVA: 0x00057B26 File Offset: 0x00055D26
	public virtual TIProjectileWeaponTemplate ref_projectileWeapon
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x06001235 RID: 4661 RVA: 0x00057B29 File Offset: 0x00055D29
	public virtual TIGunTypeWeaponTemplate ref_gunWeapon
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000211 RID: 529
	// (get) Token: 0x06001236 RID: 4662 RVA: 0x00057B2C File Offset: 0x00055D2C
	public bool isAlien
	{
		get
		{
			return this.requiredProjectName == TemplateManager.global.alienMasterProject || this.requiredProjectName == TemplateManager.global.alienAdvancedMasterProject;
		}
	}

	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06001237 RID: 4663 RVA: 0x00057B5C File Offset: 0x00055D5C
	public virtual bool isDrive
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06001238 RID: 4664 RVA: 0x00057B5F File Offset: 0x00055D5F
	public virtual bool isPowerPlant
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x06001239 RID: 4665 RVA: 0x00057B62 File Offset: 0x00055D62
	public virtual bool isBattery
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x0600123A RID: 4666 RVA: 0x00057B65 File Offset: 0x00055D65
	public virtual bool isRadiator
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x0600123B RID: 4667 RVA: 0x00057B68 File Offset: 0x00055D68
	public virtual bool isHeatSink
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x0600123C RID: 4668 RVA: 0x00057B6B File Offset: 0x00055D6B
	public virtual bool isUtilityModule
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x0600123D RID: 4669 RVA: 0x00057B6E File Offset: 0x00055D6E
	public virtual bool isArmor
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x0600123E RID: 4670 RVA: 0x00057B71 File Offset: 0x00055D71
	public virtual bool isWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x0600123F RID: 4671 RVA: 0x00057B74 File Offset: 0x00055D74
	public virtual bool isBeamWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x06001240 RID: 4672 RVA: 0x00057B77 File Offset: 0x00055D77
	public virtual bool isLaserWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06001241 RID: 4673 RVA: 0x00057B7A File Offset: 0x00055D7A
	public virtual bool isParticleWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06001242 RID: 4674 RVA: 0x00057B7D File Offset: 0x00055D7D
	public virtual bool isMissileWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06001243 RID: 4675 RVA: 0x00057B80 File Offset: 0x00055D80
	public virtual bool isProjectileWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06001244 RID: 4676 RVA: 0x00057B83 File Offset: 0x00055D83
	public virtual bool isGunTypeWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06001245 RID: 4677 RVA: 0x00057B86 File Offset: 0x00055D86
	public virtual bool isNavalGunWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06001246 RID: 4678 RVA: 0x00057B89 File Offset: 0x00055D89
	public virtual bool isMagneticGunWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06001247 RID: 4679 RVA: 0x00057B8C File Offset: 0x00055D8C
	public virtual bool isPlasmaWeapon
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06001248 RID: 4680 RVA: 0x00057B8F File Offset: 0x00055D8F
	public virtual string description
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description.").Append(base.dataName).ToString());
		}
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x00057BC0 File Offset: 0x00055DC0
	public virtual float AIScoringValueForResearch()
	{
		return 1f;
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x0600124A RID: 4682 RVA: 0x00057BC7 File Offset: 0x00055DC7
	public virtual bool exoFighterPart
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x0600124B RID: 4683 RVA: 0x00057BCA File Offset: 0x00055DCA
	public virtual float repairCostMultipler
	{
		get
		{
			return TemplateManager.global.shipPartRepairBaseCostMultiplier;
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x0600124C RID: 4684 RVA: 0x00057BD8 File Offset: 0x00055DD8
	public TIProjectTemplate requiredProject
	{
		get
		{
			if (!string.IsNullOrEmpty(this.requiredProjectName))
			{
				if (this._cachedRequiredProject == null)
				{
					this._cachedRequiredProject = TemplateManager.Find<TIProjectTemplate>(this.requiredProjectName, false);
					if (this._cachedRequiredProject == null)
					{
						Log.Error("Bad requiredProjectName: " + this.requiredProjectName + " for ship part " + base.dataName, Array.Empty<object>());
					}
				}
				return this._cachedRequiredProject;
			}
			return null;
		}
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x00057C41 File Offset: 0x00055E41
	public bool FactionCanBuild(TIFactionState faction)
	{
		return (!faction.IsAlienFaction && this.requiredProject == null) || faction.completedProjects.Contains(this.requiredProject);
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00057C68 File Offset: 0x00055E68
	public string GetFullDescription(TISpaceShipState ship = null, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder(this.description).AppendLine().Append(this.GetDescriptionData(ship, shipTemplate, prospective, slot, splitFireModes));
		if (this.Explosive())
		{
			stringBuilder.AppendLine(Loc.T("UI.Fleets.Explosive"));
		}
		return stringBuilder.ToString().TrimEnd(Array.Empty<char>());
	}

	// Token: 0x0600124F RID: 4687
	public abstract string GetDescriptionData(TISpaceShipState ship = null, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false);

	// Token: 0x06001250 RID: 4688 RVA: 0x00057CC4 File Offset: 0x00055EC4
	public virtual string GetLocalizedMass()
	{
		return Loc.T("UI.Fleets.Mass", new object[] { TIUtilities.FormatBigOrSmallNumber(this.buildMass_tons(0f, 0f, 0f, 0f, false), 1, 7, 0, false, false) });
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00057D0C File Offset: 0x00055F0C
	public virtual string GetLocalizedCost()
	{
		return Loc.T("UI.Fleets.Cost", new object[] { this.buildCost(0f, 0f).ToString("Relevant", false, false, null, false, FactionResource.None) });
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00057D4B File Offset: 0x00055F4B
	public string GetLocalizedCrew()
	{
		return Loc.T("UI.Fleets.Crew", new object[] { this.crew.ToString("N0") });
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x00057D70 File Offset: 0x00055F70
	public bool Explosive(TISpaceShipState ship, ModuleDataEntry moduleData)
	{
		if (ship == null)
		{
			return this.Explosive();
		}
		return (this.isMissileWeapon && ship.ammo[moduleData] > 0) || this.isPowerPlant || (this.isDrive && ship.currentDeltaV_kps > 0f && (this.ref_drive.GetPerTankPropellantMaterials(ship.faction).antimatter > 0f || (this.ref_drive.GetPerTankPropellantMaterials(ship.faction).fissiles >= 0.2f && this.ref_drive.thrust_N > 10000000f))) || (this.isHeatSink && ship.heatFraction > 0.01f) || (this.isUtilityModule && (this.ref_utilityModule.weightedBuildMaterials.antimatter > 0f || this.ref_utilityModule.specialModuleRules.Contains(SpecialModuleRule.Magazine)));
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x00057E60 File Offset: 0x00056060
	public bool Explosive()
	{
		return this.isMissileWeapon || this.isPowerPlant || this.isHeatSink || (this.isDrive && (this.ref_drive.perTankPropellantMaterials.antimatter > 0f || (this.ref_drive.perTankPropellantMaterials.fissiles >= 0.2f && this.ref_drive.thrust_N > 10000000f))) || (this.isUtilityModule && (this.ref_utilityModule.weightedBuildMaterials.antimatter > 0f || this.ref_utilityModule.specialModuleRules.Contains(SpecialModuleRule.Magazine)));
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x00057F0C File Offset: 0x0005610C
	public bool HighlyExplosive(TISpaceShipState ship)
	{
		return (this.isMissileWeapon && this.ref_missileWeapon.ammoMaterials.antimatter > 0f) || (this.isDrive && (this.ref_drive.GetPerTankPropellantMaterials(ship.faction).antimatter > 0f || (this.ref_drive.GetPerTankPropellantMaterials(ship.faction).fissiles >= 0.2f && this.ref_drive.thrust_N > 10000000f))) || (this.isPowerPlant && this.ref_powerPlant.weightedBuildMaterials.antimatter > 0f) || (this.isUtilityModule && (this.ref_utilityModule.weightedBuildMaterials.antimatter > 0f || (this.ref_utilityModule.specialModuleRules.Contains(SpecialModuleRule.Magazine) && ship.AllWeaponModuleData().Any<ModuleDataEntry>((ModuleDataEntry x) => x.moduleTemplate.isMissileWeapon && x.moduleTemplate.weightedBuildMaterials.antimatter > 0f && ship.ammo[x] > 0))));
	}

	// Token: 0x04001090 RID: 4240
	public string requiredProjectName;

	// Token: 0x04001091 RID: 4241
	public ResourceCostBuilder weightedBuildMaterials;

	// Token: 0x04001092 RID: 4242
	public int crew;

	// Token: 0x04001093 RID: 4243
	public string iconResource;

	// Token: 0x04001094 RID: 4244
	public string modelResource;

	// Token: 0x04001095 RID: 4245
	public string combatUIpath;

	// Token: 0x04001096 RID: 4246
	public bool noCombatRepair;

	// Token: 0x04001097 RID: 4247
	public float? hp;

	// Token: 0x04001098 RID: 4248
	private TIProjectTemplate _cachedRequiredProject;

	// Token: 0x04001099 RID: 4249
	public static readonly SpecialModuleRule[] PrimaryRoleModules = new SpecialModuleRule[]
	{
		SpecialModuleRule.Crashdown,
		SpecialModuleRule.LandHydra,
		SpecialModuleRule.LandArmy,
		SpecialModuleRule.Surveillance,
		SpecialModuleRule.FoundFissionOutpost,
		SpecialModuleRule.FoundFissionPlatform,
		SpecialModuleRule.FoundFusionOutpost,
		SpecialModuleRule.FoundFusionPlatform,
		SpecialModuleRule.FoundSolarOutpost,
		SpecialModuleRule.FoundSolarPlatform,
		SpecialModuleRule.FoundAutomatedFissionOutpost,
		SpecialModuleRule.FoundAutomatedFissionPlatform,
		SpecialModuleRule.FoundAutomatedSolarOutpost,
		SpecialModuleRule.FoundAutomatedSolarPlatform,
		SpecialModuleRule.FoundSurveillancePlatform,
		SpecialModuleRule.FoundSurveillanceOrbital,
		SpecialModuleRule.FoundSurveillanceRing
	};
}
