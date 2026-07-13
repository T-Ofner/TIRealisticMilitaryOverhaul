using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000357 RID: 855
public class TIDriveTemplate : TIShipPartTemplate
{
	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06000F11 RID: 3857 RVA: 0x0004CC77 File Offset: 0x0004AE77
	public override TIDriveTemplate ref_drive
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06000F12 RID: 3858 RVA: 0x0004CC7A File Offset: 0x0004AE7A
	public override bool isDrive
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0004CC7D File Offset: 0x0004AE7D
	public override int internalSize
	{
		get
		{
			return this.thrusters;
		}
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x0004CC88 File Offset: 0x0004AE88
	public string combatUIPath_OK(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_").Append(this.nozzleStr).Append("x")
			.Append(this.thrusters.ToString())
			.Append("_A")
			.ToString();
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x0004CCE0 File Offset: 0x0004AEE0
	public string combatUIPath_Damaged(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_").Append(this.nozzleStr).Append("x")
			.Append(this.thrusters.ToString())
			.Append("_B")
			.ToString();
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x0004CD38 File Offset: 0x0004AF38
	public string combatUIPath_Destroyed(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_").Append(this.nozzleStr).Append("x")
			.Append(this.thrusters.ToString())
			.Append("_C")
			.ToString();
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x0004CD90 File Offset: 0x0004AF90
	public string largeCombatUIPath(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_").Append(this.nozzleStr).Append("x")
			.Append(this.thrusters.ToString())
			.ToString();
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x0004CDE0 File Offset: 0x0004AFE0
	public string driveUIResourcePath(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("/drives/").Append(hull.path2[idx]).Append("_mini_")
			.Append(this.nozzleStr)
			.Append("x")
			.Append(this.thrusters.ToString())
			.Append("_A")
			.ToString();
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x0004CE50 File Offset: 0x0004B050
	public new string modelResource(TIShipHullTemplate hull, int appearanceIndex = 0)
	{
		string text;
		if (hull.alien)
		{
			text = new StringBuilder("ships/Thruster_").Append(hull.dataName).Append("x").Append(this.thrusters.ToString())
				.ToString();
		}
		else if (appearanceIndex == 0)
		{
			text = new StringBuilder("ships/Earth_").Append(hull.dataName).Append("_").Append(this.nozzleStr)
				.Append("x")
				.Append(this.thrusters.ToString())
				.ToString();
		}
		else if (appearanceIndex == 1)
		{
			text = new StringBuilder("ships/Earth_").Append(hull.path1[appearanceIndex].Replace("earth_", "").ToUpper().Replace("/", "")).Append("_").Append(this.nozzleStr)
				.Append("x")
				.Append(this.thrusters.ToString())
				.ToString();
		}
		else
		{
			text = new StringBuilder("ships_prm/Earth_").Append(hull.path1[appearanceIndex].Replace("earth_", "").ToUpper().Replace("/", "")).Append("_").Append(this.nozzleStr)
				.Append("x")
				.Append(this.thrusters.ToString())
				.ToString();
		}
		return text;
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0004CFD6 File Offset: 0x0004B1D6
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			return new List<ShipModuleSlotType> { ShipModuleSlotType.Drive };
		}
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0004CFE4 File Offset: 0x0004B1E4
	public float thrustPower_GW
	{
		get
		{
			return this.thrust_N * this.EV_kps * 0.5f / 1000000f;
		}
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x0004CFFF File Offset: 0x0004B1FF
	public static string propellantStr(Propellant propellant)
	{
		return Loc.T(new StringBuilder("TIDriveTemplate.").Append(propellant.ToString()).ToString());
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x0004D028 File Offset: 0x0004B228
	public string MainThrusterFXResource(bool alien)
	{
		if (alien)
		{
			return "ships/HumanThrusterBasic";
		}
		Nozzle nozzle = this.nozzle;
		if (nozzle > Nozzle.Magnetic && nozzle == Nozzle.Pulsed)
		{
			return "ships/NuclearThruster";
		}
		switch (this.driveClassification)
		{
		case DriveClassification.Chemical:
			return "ships/HumanThruster_Chemical";
		case DriveClassification.Electromagnetic:
			if (this.specificPower_kgMW > 0f)
			{
				return "ships/HumanThruster_MassDriver";
			}
			break;
		case DriveClassification.Fission_Thermal:
			if (this.perTankPropellantMaterials.metals > 0f || this.perTankPropellantMaterials.nobleMetals > 0f)
			{
				return "ships/HumanThruster_Fission";
			}
			if (this.propellant == Propellant.ReactionProducts)
			{
				return "ships/HumanThruster_FissionFrag";
			}
			break;
		case DriveClassification.NuclearSaltWater:
			return "ships/HumanThruster_NuclearSalt";
		case DriveClassification.Fusion_Thermal:
			if (this.propellant == Propellant.ReactionProducts)
			{
				if (this.requiredPowerPlant == PowerPlantRequirement.Inertial_Confinement_Fusion)
				{
					return "ships/HumanThruster_PCT";
				}
				return "ships/HumanThruster_ReactionProducts";
			}
			break;
		case DriveClassification.Antimatter:
			if (this.propellant == Propellant.ReactionProducts)
			{
				return "ships/HumanThruster_FissionFrag";
			}
			break;
		}
		Propellant propellant = this.propellant;
		if (propellant == Propellant.Hydrogen)
		{
			return "ships/HumanThruster_Hydrogen";
		}
		if (propellant == Propellant.NobleGases)
		{
			return "ships/HumanThruster_Noble";
		}
		Log.Info("Default thruster hit: " + this.displayName, Array.Empty<object>());
		return "ships/AlienThruster";
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0004D14C File Offset: 0x0004B34C
	public string nozzleStr
	{
		get
		{
			switch (this.nozzle)
			{
			default:
				return "DeLaval";
			case Nozzle.Magnetic:
				return "Magnetic";
			case Nozzle.Pulsed:
				return "Pulse";
			}
		}
	}

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x06000F1F RID: 3871 RVA: 0x0004D184 File Offset: 0x0004B384
	public bool selfPowered
	{
		get
		{
			DriveClassification driveClassification = this.driveClassification;
			return driveClassification == DriveClassification.Chemical || driveClassification - DriveClassification.Fission_Pulse <= 1 || driveClassification == DriveClassification.Fusion_Pulse;
		}
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x0004D1A8 File Offset: 0x0004B3A8
	public string VectorThrusterFXResource(bool alien)
	{
		if (alien)
		{
			return TemplateManager.global.pathAlienThrusterVFX;
		}
		if (this.nozzle != Nozzle.Magnetic)
		{
			return TemplateManager.global.pathHumanThrusterBasicVFX;
		}
		return TemplateManager.global.pathHumanThrusterAdvancedVFX;
	}

	// Token: 0x06000F21 RID: 3873 RVA: 0x0004D1D6 File Offset: 0x0004B3D6
	public override float buildMass_tons(float value1 = 0f, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false)
	{
		return this.flatMass_tons + this.thrustPower_GW * this.specificPower_kgMW;
	}

	// Token: 0x06000F22 RID: 3874 RVA: 0x0004D1EC File Offset: 0x0004B3EC
	public override TIResourcesCost buildCost(float value = 0f, float value2 = 0f)
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		tiresourcesCost.SumCosts_NoDuration(this.weightedBuildMaterials.ToResourcesCost(this.buildMass_tons(value, value2, 0f, 0f, false) * TemplateManager.global.spaceResourceToTons));
		return tiresourcesCost;
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0004D22D File Offset: 0x0004B42D
	public float powerRequirement_GW
	{
		get
		{
			if (!this.selfPowered)
			{
				return this.thrustPower_GW / this.efficiency;
			}
			return 0f;
		}
	}

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x06000F24 RID: 3876 RVA: 0x0004D24A File Offset: 0x0004B44A
	public Nozzle nozzle
	{
		get
		{
			if (this.pulsedDrive)
			{
				return Nozzle.Pulsed;
			}
			if (this.singleThrusterTemplate.thrustPower_GW < 1f || (double)this.EV_kps < 87.5 || !this.singleThrusterTemplate.antimatterOrNuclearDrive)
			{
				return Nozzle.DeLaval;
			}
			return Nozzle.Magnetic;
		}
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x06000F25 RID: 3877 RVA: 0x0004D28A File Offset: 0x0004B48A
	public float massFlow_kgs
	{
		get
		{
			return this.thrust_N / (this.EV_kps * 1000f);
		}
	}

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x06000F26 RID: 3878 RVA: 0x0004D29F File Offset: 0x0004B49F
	public bool openCycleCooling
	{
		get
		{
			return this.cooling == CoolingCycle.Open || (this.cooling == CoolingCycle.Calc && (this.pulsedDrive || this.singleThrusterTemplate.massFlow_kgs >= 3f));
		}
	}

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x06000F27 RID: 3879 RVA: 0x0004D2D5 File Offset: 0x0004B4D5
	public TIDriveTemplate singleThrusterTemplate
	{
		get
		{
			if (this.thrusters <= 1)
			{
				return this;
			}
			return TemplateManager.Find<TIDriveTemplate>(this.singleThrusterTemplateName, false);
		}
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x06000F28 RID: 3880 RVA: 0x0004D2EE File Offset: 0x0004B4EE
	public string singleThrusterTemplateName
	{
		get
		{
			if (this.thrusters != 1)
			{
				StringBuilder stringBuilder = new StringBuilder(base.dataName);
				stringBuilder[base.dataName.Length - 1] = '1';
				return stringBuilder.ToString();
			}
			return base.dataName;
		}
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x06000F29 RID: 3881 RVA: 0x0004D328 File Offset: 0x0004B528
	public string maxThrustersTemplateName
	{
		get
		{
			string text = this.singleThrusterTemplateName;
			for (int i = 2; i <= 6; i++)
			{
				StringBuilder stringBuilder = new StringBuilder(base.dataName);
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append(i.ToString());
				if (TemplateManager.Find<TIDriveTemplate>(stringBuilder.ToString(), false) == null)
				{
					break;
				}
				text = stringBuilder.ToString();
			}
			return text;
		}
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0004D388 File Offset: 0x0004B588
	public override bool exoFighterPart
	{
		get
		{
			return (this.driveClassification == DriveClassification.Chemical || this.requiredPowerPlant == PowerPlantRequirement.Solid_Core_Fission) && this.thrusters == 1;
		}
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
	public string GetMaterialPath(TIFactionState faction, int hullAppearanceIndex)
	{
		StringBuilder stringBuilder = new StringBuilder(faction.template.GetShipMaterialBundlePath(hullAppearanceIndex)).Append("/MAT_");
		switch (this.nozzle)
		{
		case Nozzle.DeLaval:
			stringBuilder.Append("EngineDeLavalx");
			break;
		case Nozzle.Magnetic:
			stringBuilder.Append("Magneticx");
			break;
		case Nozzle.Pulsed:
			stringBuilder.Append("Pulsex");
			break;
		}
		string text = "";
		if (hullAppearanceIndex == 1)
		{
			text = "_ALT1";
		}
		else if (hullAppearanceIndex == 2 || hullAppearanceIndex == 3)
		{
			text = TIUtilities.ContentBundleShipAbbreviation(hullAppearanceIndex).ToUpperInvariant();
		}
		stringBuilder.Append(this.thrusters.ToString()).Append(text).Append(TIFactionTemplate.GetShipMaterialSuffix(faction));
		return stringBuilder.ToString();
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x06000F2C RID: 3884 RVA: 0x0004D463 File Offset: 0x0004B663
	public string driveTypeName
	{
		get
		{
			return base.dataName.Substring(0, base.dataName.Length - 2);
		}
	}

	// Token: 0x06000F2D RID: 3885 RVA: 0x0004D480 File Offset: 0x0004B680
	public TIDriveTemplate GetVariation(int thrusterCount)
	{
		if (thrusterCount < 1 || thrusterCount > 6)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(base.dataName);
		stringBuilder[base.dataName.Length - 1] = thrusterCount.ToString()[0];
		return TemplateManager.Find<TIDriveTemplate>(stringBuilder.ToString(), false);
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06000F2E RID: 3886 RVA: 0x0004D4CD File Offset: 0x0004B6CD
	public IEnumerable<TIDriveTemplate> Variations
	{
		get
		{
			return from x in 6.Range()
				select this.GetVariation(x + 1) into x
				where x != null
				select x;
		}
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x0004D50C File Offset: 0x0004B70C
	public TIDriveTemplate AddThruster(TISpaceShipTemplate ship, int amount = 1)
	{
		TIDriveTemplate variation = this.GetVariation(this.thrusters + amount);
		if (variation == null || !ship.validDriveForShipsPowerPlant(variation))
		{
			return null;
		}
		return variation;
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x0004D538 File Offset: 0x0004B738
	public TIDriveTemplate RemoveThruster(TISpaceShipTemplate ship, int amount = 1)
	{
		if (this.thrusters == 1)
		{
			return this;
		}
		TIDriveTemplate variation = this.GetVariation(this.thrusters - amount);
		if (variation == null || !ship.validDriveForShipsPowerPlant(variation))
		{
			return null;
		}
		return variation;
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06000F31 RID: 3889 RVA: 0x0004D56E File Offset: 0x0004B76E
	public float thrustRating
	{
		get
		{
			if (this._thrustRating == -1f)
			{
				this._thrustRating = 1f + Mathf.Log(this.thrust_N) / 0.6931472f - this.log1000 / 0.6931472f;
			}
			return this._thrustRating;
		}
	}

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0004D5AD File Offset: 0x0004B7AD
	public float EVRating
	{
		get
		{
			if (this._EVRating == -1f)
			{
				this._EVRating = Mathf.Log(this.EV_kps) / 0.6931472f;
			}
			return this._EVRating;
		}
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x06000F33 RID: 3891 RVA: 0x0004D5DC File Offset: 0x0004B7DC
	public bool nuclearThermalDrive
	{
		get
		{
			PowerPlantRequirement powerPlantRequirement = this.requiredPowerPlant;
			return powerPlantRequirement - PowerPlantRequirement.Solid_Core_Fission <= 10;
		}
	}

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x06000F34 RID: 3892 RVA: 0x0004D5FC File Offset: 0x0004B7FC
	public bool antimatterOrNuclearDrive
	{
		get
		{
			PowerPlantRequirement powerPlantRequirement = this.requiredPowerPlant;
			return powerPlantRequirement - PowerPlantRequirement.Solid_Core_Fission <= 14 || this.driveClassification == DriveClassification.NuclearSaltWater;
		}
	}

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x06000F35 RID: 3893 RVA: 0x0004D624 File Offset: 0x0004B824
	public bool fissionDrive
	{
		get
		{
			PowerPlantRequirement powerPlantRequirement = this.requiredPowerPlant;
			return powerPlantRequirement - PowerPlantRequirement.Solid_Core_Fission <= 3;
		}
	}

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0004D644 File Offset: 0x0004B844
	public bool fusionDrive
	{
		get
		{
			PowerPlantRequirement powerPlantRequirement = this.requiredPowerPlant;
			return powerPlantRequirement - PowerPlantRequirement.Z_Pinch_Fusion <= 6;
		}
	}

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x06000F37 RID: 3895 RVA: 0x0004D664 File Offset: 0x0004B864
	public bool magneticFusionDrive
	{
		get
		{
			PowerPlantRequirement powerPlantRequirement = this.requiredPowerPlant;
			return powerPlantRequirement == PowerPlantRequirement.Any_Magnetic_Confinement_Fusion || powerPlantRequirement - PowerPlantRequirement.Hybrid_Confinement_Fusion <= 2;
		}
	}

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0004D688 File Offset: 0x0004B888
	public bool pulsedDrive
	{
		get
		{
			DriveClassification driveClassification = this.driveClassification;
			return driveClassification == DriveClassification.Fission_Pulse || driveClassification == DriveClassification.Fusion_Pulse;
		}
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x0004D6A8 File Offset: 0x0004B8A8
	public bool IsCompatible(TIPowerPlantTemplate powerPlant)
	{
		bool flag = this.requiredPowerPlant == PowerPlantRequirement.Any_General || this.requiredPowerPlant == powerPlant.powerPlantClass || (this.requiredPowerPlant == PowerPlantRequirement.Any_Magnetic_Confinement_Fusion && powerPlant.magneticFusionPlant) || (powerPlant.powerPlantClass == PowerPlantRequirement.Molten_Salt_Core_Fission && (this.requiredPowerPlant == PowerPlantRequirement.Solid_Core_Fission || this.requiredPowerPlant == PowerPlantRequirement.Liquid_Core_Fission));
		bool flag2 = powerPlant.maxOutput_GW >= this.powerRequirement_GW;
		return flag && flag2;
	}

	// Token: 0x06000F3A RID: 3898 RVA: 0x0004D714 File Offset: 0x0004B914
	public bool IsValidRefitPart(TISpaceShipTemplate oldShipTemplate)
	{
		return this.driveClassification == oldShipTemplate.driveTemplate.driveClassification && this.requiredPowerPlant == oldShipTemplate.driveTemplate.requiredPowerPlant && this.propellant == oldShipTemplate.driveTemplate.propellant;
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x0004D751 File Offset: 0x0004B951
	public bool IsSameDriveWithDifferentThrusterCount(TIDriveTemplate other)
	{
		return base.dataName.Substring(0, base.dataName.Length - 1) == other.dataName.Substring(0, other.dataName.Length - 1);
	}

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06000F3C RID: 3900 RVA: 0x0004D78A File Offset: 0x0004B98A
	public override string description
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description.").Append(this.singleThrusterTemplateName).ToString());
		}
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x0004D7BC File Offset: 0x0004B9BC
	public override string GetDescriptionData(TISpaceShipState ship, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(this.GetLocalizedClassification());
		if (this.requiredPowerPlant != PowerPlantRequirement.Any_General)
		{
			stringBuilder.AppendLine(this.GetLocalizedRequiredPowerPlant());
		}
		stringBuilder.AppendLine(this.GetLocalizedRequiredPower());
		if (this.buildMass_tons(0f, 0f, 0f, 0f, false) > 0f)
		{
			stringBuilder.AppendLine(this.GetLocalizedMass());
		}
		if (this.crew > 0)
		{
			stringBuilder.AppendLine(base.GetLocalizedCrew());
		}
		stringBuilder.AppendLine(this.GetLocalizedThrust());
		stringBuilder.AppendLine(this.GetLocalizedCombatThrust(ship));
		stringBuilder.AppendLine(this.GetLocalizedExhaustVelocity());
		stringBuilder.AppendLine(this.GetLocalizedEfficiency());
		stringBuilder.AppendLine(this.GetLocalizedShipPowerRule());
		stringBuilder.AppendLine(this.GetLocalizedPropellantType());
		stringBuilder.AppendLine(this.GetLocalizedPropellantMaterials((shipTemplate != null) ? shipTemplate.designingFaction : null));
		stringBuilder.AppendLine(Loc.T(this.openCycleCooling ? "TIDriveTemplate.OpenCycle" : "TIDriveTemplate.ClosedCycle"));
		if (this.freeISRU)
		{
			stringBuilder.AppendLine(Loc.T("TIDriveTemplate.ISRU"));
		}
		if (this.helium3Fuel)
		{
			stringBuilder.AppendLine(Loc.T("TIDriveTemplate.UsesHelium3"));
		}
		if (!GameStateManager.GlobalValues().scenarioCustomizations.cinematicCombatRealismDV && (this.driveClassification == DriveClassification.Fission_Pulse || this.driveClassification == DriveClassification.Fusion_Pulse))
		{
			stringBuilder.AppendLine(Loc.T("TIDriveTemplate.NoEVPenalty"));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x0004D938 File Offset: 0x0004BB38
	public string GetLocalizedRequiredPowerPlant()
	{
		string text = Loc.T("TIPowerPlantTemplate.PowerPlantRequirement." + this.requiredPowerPlant.ToString());
		return Loc.T("TIDriveTemplate.RequiredPowerPlant", new object[] { text });
	}

	// Token: 0x06000F3F RID: 3903 RVA: 0x0004D97A File Offset: 0x0004BB7A
	public string GetLocalizedRequiredPower()
	{
		return TIUtilities.LocalizeGW("UI.Fleets.RequiredPowerGW", this.powerRequirement_GW);
	}

	// Token: 0x06000F40 RID: 3904 RVA: 0x0004D98C File Offset: 0x0004BB8C
	public string GetLocalizedThrust()
	{
		return Loc.T("TIDriveTemplate.Thrust", new object[]
		{
			this.thrust_N.ToString("N0"),
			this.thrustRating.ToString("N1")
		});
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x0004D9D4 File Offset: 0x0004BBD4
	public string GetLocalizedCombatThrust(TISpaceShipState ship)
	{
		return Loc.T("TIDriveTemplate.CombatThrust", new object[]
		{
			TIUtilities.FormatBigOrSmallNumber((ship == null) ? this.thrustCap : ship.modifiedThrustCap, 1, 7, 0, false, false),
			TIUtilities.FormatBigOrSmallNumber(this.thrust_N * ((ship == null) ? this.thrustCap : ship.modifiedThrustCap), 1, 7, 0, false, false).ToString()
		});
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x0004DA48 File Offset: 0x0004BC48
	public string GetLocalizedExhaustVelocity()
	{
		return Loc.T("TIDriveTemplate.EV", new object[]
		{
			TIUtilities.FormatBigOrSmallNumber(this.EV_kps, 1, 7, 1, false, false),
			this.EVRating.ToString("N1")
		});
	}

	// Token: 0x06000F43 RID: 3907 RVA: 0x0004DA8E File Offset: 0x0004BC8E
	public string GetLocalizedEfficiency()
	{
		return Loc.T("TIDriveTemplate.Efficiency", new object[] { this.efficiency.ToPercent("P1") });
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x0004DAB3 File Offset: 0x0004BCB3
	public string GetLocalizedShipPowerRule()
	{
		return Loc.T("TIDriveTemplate.PowerGeneration", new object[] { Loc.T(new StringBuilder("TIDriveTemplate.PowerGenerationType.").Append(this.powerGen.ToString()).ToString()) });
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x0004DAF2 File Offset: 0x0004BCF2
	public string GetLocalizedPropellantType()
	{
		return Loc.T("UI.Fleets.PropellantType", new object[] { TIDriveTemplate.propellantStr(this.propellant) });
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x0004DB12 File Offset: 0x0004BD12
	public string GetLocalizedPropellantMaterials(TIFactionState faction)
	{
		return Loc.T("UI.Fleets.PropellantMaterials", new object[] { this.PropellantIcons(false, faction) });
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x0004DB2F File Offset: 0x0004BD2F
	public string GetLocalizedClassification()
	{
		return Loc.T("UI.Fleets.Drive.Classification", new object[] { Loc.T(new StringBuilder("TIDriveTemplate.Class.").Append(this.driveClassification).ToString()) });
	}

	// Token: 0x06000F48 RID: 3912 RVA: 0x0004DB68 File Offset: 0x0004BD68
	public string PropellantIcons(bool iconsOnly, TIFactionState faction)
	{
		return this.GetPerTankPropellantMaterials(faction).ToResourcesCost(100f * TemplateManager.global.spaceResourceToTons).ToString("Relevant", false, false, null, iconsOnly, FactionResource.None);
	}

	// Token: 0x06000F49 RID: 3913 RVA: 0x0004DBA4 File Offset: 0x0004BDA4
	public ResourceCostBuilder GetPerTankPropellantMaterials(TIFactionState faction)
	{
		if (this.helium3Fuel && faction != null && faction.He3Access)
		{
			ResourceCostBuilder resourceCostBuilder = this.perTankPropellantMaterials;
			resourceCostBuilder.water += resourceCostBuilder.fissiles;
			resourceCostBuilder.fissiles = 0f;
			return resourceCostBuilder;
		}
		return this.perTankPropellantMaterials;
	}

	// Token: 0x04000EEA RID: 3818
	public int thrusters;

	// Token: 0x04000EEB RID: 3819
	public DriveClassification driveClassification;

	// Token: 0x04000EEC RID: 3820
	public float thrust_N;

	// Token: 0x04000EED RID: 3821
	public float EV_kps;

	// Token: 0x04000EEE RID: 3822
	public float specificPower_kgMW;

	// Token: 0x04000EEF RID: 3823
	public float flatMass_tons;

	// Token: 0x04000EF0 RID: 3824
	public float thrustCap;

	// Token: 0x04000EF1 RID: 3825
	public float efficiency;

	// Token: 0x04000EF2 RID: 3826
	public PowerPlantRequirement requiredPowerPlant;

	// Token: 0x04000EF3 RID: 3827
	public Propellant propellant;

	// Token: 0x04000EF4 RID: 3828
	public bool freeISRU;

	// Token: 0x04000EF5 RID: 3829
	public bool helium3Fuel;

	// Token: 0x04000EF6 RID: 3830
	public string notes;

	// Token: 0x04000EF7 RID: 3831
	public ResourceCostBuilder perTankPropellantMaterials;

	// Token: 0x04000EF8 RID: 3832
	public CoolingCycle cooling;

	// Token: 0x04000EF9 RID: 3833
	public PowerGenerationType powerGen;

	// Token: 0x04000EFA RID: 3834
	private float _thrustRating = -1f;

	// Token: 0x04000EFB RID: 3835
	private float _EVRating = -1f;

	// Token: 0x04000EFC RID: 3836
	private float log1000 = 3f;
}
