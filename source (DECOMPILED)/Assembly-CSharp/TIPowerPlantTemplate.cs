using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020003C7 RID: 967
public class TIPowerPlantTemplate : TIShipPartTemplate
{
	// Token: 0x17000227 RID: 551
	// (get) Token: 0x0600125B RID: 4699 RVA: 0x00058091 File Offset: 0x00056291
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			return new List<ShipModuleSlotType> { ShipModuleSlotType.PowerPlant };
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x0600125C RID: 4700 RVA: 0x0005809F File Offset: 0x0005629F
	public override TIPowerPlantTemplate ref_powerPlant
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x0600125D RID: 4701 RVA: 0x000580A2 File Offset: 0x000562A2
	public override bool isPowerPlant
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x0600125E RID: 4702 RVA: 0x000580A5 File Offset: 0x000562A5
	public string PowerPlantClassStr
	{
		get
		{
			return Loc.T(new StringBuilder("TIPowerPlantTemplate.PowerPlantRequirement.").Append(this.powerPlantClass.ToString()).ToString());
		}
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x000580D1 File Offset: 0x000562D1
	public override float buildMass_tons(float power_GW, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false)
	{
		if (!bValue)
		{
			return Mathf.Max(1f, this.specificPower_tGW * power_GW);
		}
		return this.specificPower_tGW * power_GW;
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x000580F4 File Offset: 0x000562F4
	public override TIResourcesCost buildCost(float power_GW, float value2 = 0f)
	{
		float num = this.buildMass_tons(power_GW, value2, 0f, 0f, false);
		return this.weightedBuildMaterials.ToResourcesCost(num * TemplateManager.global.spaceResourceToTons);
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x0005812C File Offset: 0x0005632C
	public float WasteHeat_GW(bool openCycleDriveCooling, float drivePowerRequirement_GW, float systemsAndWeaponsRequirement_GW)
	{
		float num;
		if (openCycleDriveCooling)
		{
			num = systemsAndWeaponsRequirement_GW;
		}
		else
		{
			num = drivePowerRequirement_GW + systemsAndWeaponsRequirement_GW;
		}
		return num * (1f - this.efficiency);
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x06001262 RID: 4706 RVA: 0x00058154 File Offset: 0x00056354
	public bool fissionPlant
	{
		get
		{
			PowerPlantRequirement powerPlantRequirement = this.powerPlantClass;
			return powerPlantRequirement - PowerPlantRequirement.Solid_Core_Fission <= 3;
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x06001263 RID: 4707 RVA: 0x00058174 File Offset: 0x00056374
	public bool magneticFusionPlant
	{
		get
		{
			PowerPlantRequirement powerPlantRequirement = this.powerPlantClass;
			return powerPlantRequirement == PowerPlantRequirement.Any_Magnetic_Confinement_Fusion || powerPlantRequirement - PowerPlantRequirement.Hybrid_Confinement_Fusion <= 2;
		}
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x00058196 File Offset: 0x00056396
	public bool IsCompatible(TIDriveTemplate drive)
	{
		return drive.IsCompatible(this);
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x0005819F File Offset: 0x0005639F
	public bool IsValidRefitPart(TISpaceShipTemplate originalShipTemplate)
	{
		return this.powerPlantClass == originalShipTemplate.powerPlantTemplate.powerPlantClass;
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x000581B4 File Offset: 0x000563B4
	public override string GetDescriptionData(TISpaceShipState ship, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(this.GetLocalizedPowerPlantType());
		if (!prospective && shipTemplate != null && shipTemplate.powerPlantMass_tons != 0f)
		{
			stringBuilder.AppendLine(this.GetLocalizedOutput(shipTemplate));
			stringBuilder.AppendLine(this.GetLocalizedMass(shipTemplate));
			if (shipTemplate.driveTemplate != null)
			{
				stringBuilder.AppendLine(this.GetLocalizedWasteHeat(shipTemplate));
			}
		}
		if (this.crew > 0)
		{
			stringBuilder.AppendLine(base.GetLocalizedCrew());
		}
		stringBuilder.AppendLine(this.GetLocalizedEfficiency());
		stringBuilder.AppendLine(this.GetLocalizedSpecificPower());
		stringBuilder.AppendLine(this.GetLocalizedMaximumOutput());
		if (!prospective && shipTemplate != null && shipTemplate.powerPlantMass_tons != 0f)
		{
			stringBuilder.AppendLine(this.GetLocalizedCost(shipTemplate));
		}
		else
		{
			stringBuilder.AppendLine(this.GetLocalizedCostPerGW());
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x0005828C File Offset: 0x0005648C
	public override float AIScoringValueForResearch()
	{
		return 1f / this.specificPower_tGW;
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06001268 RID: 4712 RVA: 0x0005829A File Offset: 0x0005649A
	public override bool exoFighterPart
	{
		get
		{
			return this.powerPlantClass == PowerPlantRequirement.Fuel_Cell || (this.powerPlantClass == PowerPlantRequirement.Solid_Core_Fission && this.specificPower_tGW <= 6f);
		}
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x000582C2 File Offset: 0x000564C2
	public string GetLocalizedPowerPlantType()
	{
		return Loc.T("TIPowerPlantTemplate.PowerPlantType", new object[] { this.PowerPlantClassStr });
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x000582DD File Offset: 0x000564DD
	public string GetLocalizedOutput(TISpaceShipTemplate shipTemplate)
	{
		return TIUtilities.LocalizeGW("TIPowerPlantTemplate.OutputGW", shipTemplate.shipPowerProductionRequirement_GW);
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x000582F0 File Offset: 0x000564F0
	public string GetLocalizedMass(TISpaceShipTemplate shipTemplate)
	{
		return Loc.T("UI.Fleets.Mass", new object[] { shipTemplate.powerPlantMass_tons.ToString("N0") });
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x00058323 File Offset: 0x00056523
	public string GetLocalizedWasteHeat(TISpaceShipTemplate shipTemplate)
	{
		return TIUtilities.LocalizeGW("TIPowerPlantTemplate.WasteHeatGW", shipTemplate.wasteHeat_GW);
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x00058335 File Offset: 0x00056535
	public string GetLocalizedEfficiency()
	{
		return Loc.T("TIPowerPlantTemplate.Efficiency", new object[] { this.efficiency.ToPercent("P1") });
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x0005835A File Offset: 0x0005655A
	public string GetLocalizedSpecificPower()
	{
		return Loc.T("TIPowerPlantTemplate.SpecificPower", new object[] { this.specificPower_tGW.ToString(TIUtilities.DecimalPlaces((double)this.specificPower_tGW, 7, 0)) });
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x00058388 File Offset: 0x00056588
	public string GetLocalizedMaximumOutput()
	{
		return TIUtilities.LocalizeGW("TIPowerPlantTemplate.MaximumOutputGW", this.maxOutput_GW);
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x0005839C File Offset: 0x0005659C
	public string GetLocalizedCost(TISpaceShipTemplate shipTemplate)
	{
		return Loc.T("UI.Fleets.Cost", new object[] { shipTemplate.powerPlantBuildCost.ToString("Relevant", false, false, null, false, FactionResource.None) });
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x000583D4 File Offset: 0x000565D4
	public string GetLocalizedCostPerGW()
	{
		float num = this.buildMass_tons(1f, 0f, 0f, 0f, true);
		TIResourcesCost tiresourcesCost = this.weightedBuildMaterials.ToResourcesCost(num * TemplateManager.global.spaceResourceToTons);
		return Loc.T("TIPowerPlantTemplate.SpecificResources", new object[] { tiresourcesCost.ToString("Relevant", false, false, null, false, FactionResource.None) });
	}

	// Token: 0x0400109B RID: 4251
	public float maxOutput_GW;

	// Token: 0x0400109C RID: 4252
	public float specificPower_tGW;

	// Token: 0x0400109D RID: 4253
	public PowerPlantRequirement powerPlantClass;

	// Token: 0x0400109E RID: 4254
	public float efficiency;
}
