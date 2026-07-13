using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003CC RID: 972
public class TIShipArmorTemplate : TIShipPartTemplate
{
	// Token: 0x17000254 RID: 596
	// (get) Token: 0x060012BE RID: 4798 RVA: 0x0005901C File Offset: 0x0005721C
	public override TIShipArmorTemplate ref_armor
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x060012BF RID: 4799 RVA: 0x0005901F File Offset: 0x0005721F
	public override bool isArmor
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x060012C0 RID: 4800 RVA: 0x00059022 File Offset: 0x00057222
	public override bool exoFighterPart
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x060012C1 RID: 4801 RVA: 0x00059025 File Offset: 0x00057225
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			return new List<ShipModuleSlotType>
			{
				ShipModuleSlotType.NoseArmor,
				ShipModuleSlotType.LateralArmor,
				ShipModuleSlotType.TailArmor
			};
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x060012C2 RID: 4802 RVA: 0x00059041 File Offset: 0x00057241
	public float mass_damagePoint_kg
	{
		get
		{
			return 20f / this.heatofVaporization_MJkg;
		}
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x060012C3 RID: 4803 RVA: 0x0005904F File Offset: 0x0005724F
	public float volume_damagePoint_m3
	{
		get
		{
			return this.mass_damagePoint_kg / this.density_kgm3;
		}
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x060012C4 RID: 4804 RVA: 0x0005905E File Offset: 0x0005725E
	public float plate_thickness_m
	{
		get
		{
			return this.volume_damagePoint_m3 / 0.005f;
		}
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x0005906C File Offset: 0x0005726C
	public float armor_section_thickness_m(float armorPoints)
	{
		return this.plate_thickness_m * armorPoints;
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x060012C6 RID: 4806 RVA: 0x00059076 File Offset: 0x00057276
	public float single_armor_point_mass_tons
	{
		get
		{
			return this.armor_section_thickness_m(1f) * this.density_kgm3 / 1000f;
		}
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x00059090 File Offset: 0x00057290
	public float armor_section_volume(float armorPoints, float hullLength_m, float hullWidth_m, float lateralArmorDepth_m, bool lateral)
	{
		float num = 3.1415927f * ((hullWidth_m + lateralArmorDepth_m + lateralArmorDepth_m) / 2f) * ((hullWidth_m + lateralArmorDepth_m + lateralArmorDepth_m) / 2f);
		TIGlobalValuesState globalValues = TIGlobalValuesState.GlobalValues;
		bool? flag;
		if (globalValues == null)
		{
			flag = null;
		}
		else
		{
			ScenarioCustomizations scenarioCustomizations = globalValues.scenarioCustomizations;
			flag = ((scenarioCustomizations != null) ? new bool?(scenarioCustomizations.cinematicCombatRealismScale) : null);
		}
		if (flag ?? StartMenuController.CinematicScalingMode)
		{
			if (lateral)
			{
				float num2 = 3.1415927f * (hullWidth_m / 2f) * (hullWidth_m / 2f) * hullLength_m;
				return (num * hullLength_m - num2) * 0.75f;
			}
			return this.armor_section_thickness_m(armorPoints) * num;
		}
		else
		{
			if (lateral)
			{
				float num3 = 3.1415927f * (hullWidth_m / 2f) * (hullWidth_m / 2f) * hullLength_m;
				return (num * hullLength_m - num3) / 2f;
			}
			return this.armor_section_thickness_m(armorPoints) * num * 3f;
		}
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x00059178 File Offset: 0x00057378
	public float GetSpecialtyModifiers(ArmorSpecialty specialty)
	{
		float num = 1f;
		foreach (ArmorSpecialties armorSpecialties in this.specialties)
		{
			if (armorSpecialties.armorSpecialty == specialty)
			{
				num *= armorSpecialties.value;
			}
		}
		return num;
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x000591E0 File Offset: 0x000573E0
	public override float buildMass_tons(float shipLateralArmorDepth_m, float armorPoints, float hullLength_m, float hullWidth_m, bool lateral)
	{
		if (lateral && shipLateralArmorDepth_m == -1f)
		{
			shipLateralArmorDepth_m = this.armor_section_thickness_m(armorPoints);
		}
		return this.armor_section_volume(armorPoints, hullLength_m, hullWidth_m, shipLateralArmorDepth_m, lateral) * this.density_kgm3 / 1000f;
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x00059211 File Offset: 0x00057411
	public override TIResourcesCost buildCost(float armor_facing_mass_tons, float value2 = 0f)
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		tiresourcesCost.SumCosts_NoDuration(this.weightedBuildMaterials.ToResourcesCost(armor_facing_mass_tons * TemplateManager.global.spaceResourceToTons));
		return tiresourcesCost;
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x00059238 File Offset: 0x00057438
	public override string GetDescriptionData(TISpaceShipState ship, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!prospective)
		{
			stringBuilder.AppendLine(this.GetLocalizedMass(shipTemplate, slot));
			string localizedCost = this.GetLocalizedCost(shipTemplate, slot);
			if (localizedCost != string.Empty)
			{
				stringBuilder.AppendLine(Loc.T("UI.Fleets.Cost", new object[] { localizedCost }));
			}
		}
		stringBuilder.Append(this.GetLocalizedSpecialties());
		if (shipTemplate != null)
		{
			stringBuilder.AppendLine(this.GetLocalizedFrontBackTonsPerPoint(shipTemplate));
			stringBuilder.AppendLine(this.GetLocalizedLateralTonsPerPoint(shipTemplate));
		}
		stringBuilder.AppendLine(this.GetLocalizedDepth());
		if (shipTemplate != null)
		{
			if (!prospective)
			{
				if (shipTemplate.noseArmorTemplate == this)
				{
					stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.NoseArmor, false));
				}
				if (shipTemplate.lateralArmorTemplate == this)
				{
					stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.LateralArmor, false));
				}
				if (shipTemplate.tailArmorTemplate == this)
				{
					stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.TailArmor, false));
				}
			}
			else
			{
				stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.NoseArmor, true));
				stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.LateralArmor, true));
				stringBuilder.AppendLine(this.GetLocalizedMaximums(shipTemplate, ShipModuleSlotType.TailArmor, true));
			}
		}
		stringBuilder.AppendLine(this.GetLocalizedXRayValue());
		stringBuilder.AppendLine(this.GetLocalizedBaryonicValue());
		stringBuilder.AppendLine(this.GetLocalizeCostPerTon());
		return stringBuilder.ToString();
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x0005937C File Offset: 0x0005757C
	public override float AIScoringValueForResearch()
	{
		return 1f / this.mass_damagePoint_kg;
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x0005938C File Offset: 0x0005758C
	public string GetLocalizedMaximums(TISpaceShipTemplate ship, ShipModuleSlotType slot, bool prospective = false)
	{
		if (((ship != null) ? ship.hullTemplate : null) != null)
		{
			switch (slot)
			{
			case ShipModuleSlotType.NoseArmor:
			{
				float num;
				return Loc.T("TIShipArmorTemplate.MaxArmorPoints_Nose", new object[] { ship.GetMaxAllowedArmorBySlot(slot, out num, prospective ? this : null) });
			}
			case ShipModuleSlotType.LateralArmor:
			{
				float num;
				return Loc.T("TIShipArmorTemplate.MaxArmorPoints_Lateral", new object[] { ship.GetMaxAllowedArmorBySlot(slot, out num, prospective ? this : null) });
			}
			case ShipModuleSlotType.TailArmor:
			{
				float num;
				return Loc.T("TIShipArmorTemplate.MaxArmorPoints_Tail", new object[] { ship.GetMaxAllowedArmorBySlot(slot, out num, prospective ? this : null) });
			}
			}
		}
		return string.Empty;
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x00059440 File Offset: 0x00057640
	public string GetLocalizedMass(TISpaceShipTemplate shipTemplate, ShipModuleSlotType slot)
	{
		string text = "";
		switch (slot)
		{
		case ShipModuleSlotType.NoseArmor:
			text = shipTemplate.noseArmorMass_tons.ToString("N0");
			break;
		case ShipModuleSlotType.LateralArmor:
			text = shipTemplate.lateralArmorMass_tons.ToString("N0");
			break;
		case ShipModuleSlotType.TailArmor:
			text = shipTemplate.tailArmorMass_tons.ToString("N0");
			break;
		}
		return Loc.T("UI.Fleets.Mass", new object[] { text });
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x000594C0 File Offset: 0x000576C0
	public string GetLocalizedDepth()
	{
		return Loc.T("TIShipArmorTemplate.ThicknessPerPoint", new object[] { (this.plate_thickness_m * 100f).ToString("N2") });
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x000594FC File Offset: 0x000576FC
	public string GetLocalizedCost(TISpaceShipTemplate shipTemplate, ShipModuleSlotType slot)
	{
		switch (slot)
		{
		case ShipModuleSlotType.NoseArmor:
			if (shipTemplate.noseArmorValue != 0)
			{
				return shipTemplate.noseArmorBuildCost.ToString("Relevant", false, false, null, false, FactionResource.None);
			}
			return "";
		case ShipModuleSlotType.LateralArmor:
			if (shipTemplate.lateralArmorValue != 0)
			{
				return shipTemplate.lateralArmorBuildCost.ToString("Relevant", false, false, null, false, FactionResource.None);
			}
			return "";
		case ShipModuleSlotType.TailArmor:
			if (shipTemplate.tailArmorValue != 0)
			{
				return shipTemplate.tailArmorBuildCost.ToString("Relevant", false, false, null, false, FactionResource.None);
			}
			return "";
		default:
			return "";
		}
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x00059590 File Offset: 0x00057790
	public string GetLocalizedSpecialties()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ArmorSpecialties armorSpecialties in this.specialties)
		{
			if (armorSpecialties.armorSpecialty != ArmorSpecialty.None && armorSpecialties.value != 1f)
			{
				switch (armorSpecialties.armorSpecialty)
				{
				case ArmorSpecialty.KineticsResistance:
					stringBuilder.AppendLine((armorSpecialties.value <= 1f) ? Loc.T("TIShipArmorTemplate.KineticsResistance", new object[] { (1f - armorSpecialties.value).ToPercent("P0") }) : Loc.T("TIShipArmorTemplate.KineticsVulnerability", new object[] { (armorSpecialties.value - 1f).ToPercent("P0") }));
					break;
				case ArmorSpecialty.LaserResistance:
					stringBuilder.AppendLine((armorSpecialties.value <= 1f) ? Loc.T("TIShipArmorTemplate.LaserResistance", new object[] { (1f - armorSpecialties.value).ToPercent("P0") }) : Loc.T("TIShipArmorTemplate.LaserVulnerability", new object[] { (armorSpecialties.value - 1f).ToPercent("P0") }));
					break;
				case ArmorSpecialty.ChippingResistance:
					stringBuilder.AppendLine((armorSpecialties.value <= 1f) ? Loc.T("TIShipArmorTemplate.ChippingResistance", new object[] { (1f - armorSpecialties.value).ToPercent("P0") }) : Loc.T("TIShipArmorTemplate.ChippingVulnerability", new object[] { (armorSpecialties.value - 1f).ToPercent("P0") }));
					break;
				}
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x00059774 File Offset: 0x00057974
	public string GetLocalizedXRayValue()
	{
		ArmorSpecialties armorSpecialties = this.specialties.FirstOrDefault<ArmorSpecialties>((ArmorSpecialties x) => x.armorSpecialty == ArmorSpecialty.XRayResistance);
		if (armorSpecialties.armorSpecialty == ArmorSpecialty.XRayResistance)
		{
			return Loc.T("TIShipArmorTemplate.XRayResistance", new object[] { armorSpecialties.value.ToString("N2") });
		}
		return string.Empty;
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x000597E0 File Offset: 0x000579E0
	public string GetLocalizedBaryonicValue()
	{
		ArmorSpecialties armorSpecialties = this.specialties.FirstOrDefault<ArmorSpecialties>((ArmorSpecialties x) => x.armorSpecialty == ArmorSpecialty.BaryonicResistance);
		if (armorSpecialties.armorSpecialty == ArmorSpecialty.BaryonicResistance)
		{
			return Loc.T("TIShipArmorTemplate.BaryonicResistance", new object[] { armorSpecialties.value.ToString("N2") });
		}
		return string.Empty;
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x0005984C File Offset: 0x00057A4C
	public string GetLocalizedFrontBackTonsPerPoint(TISpaceShipTemplate shipTemplate)
	{
		float num = this.buildMass_tons(shipTemplate.lateralArmorThickness_m, 1f, shipTemplate.hullTemplate.length_m, shipTemplate.hullTemplate.width_m, false);
		return Loc.T("TIShipArmorTemplate.NoseTailTonsPerPoint", new object[] { num.ToString(TIUtilities.DecimalPlaces((double)num, 7, 0)) });
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x000598A8 File Offset: 0x00057AA8
	public string GetLocalizedLateralTonsPerPoint(TISpaceShipTemplate shipTemplate)
	{
		float num = this.buildMass_tons(this.armor_section_thickness_m(1f), 1f, shipTemplate.hullTemplate.length_m, shipTemplate.hullTemplate.width_m, true);
		return Loc.T("TIShipArmorTemplate.LateralTonsPerPoint", new object[] { num.ToString(TIUtilities.DecimalPlaces((double)num, 7, 0)) });
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x00059908 File Offset: 0x00057B08
	public string GetLocalizedTonsPerSquareMeterPerPoint()
	{
		float single_armor_point_mass_tons = this.single_armor_point_mass_tons;
		return Loc.T("UI.Fleets.Tons", new object[] { single_armor_point_mass_tons.ToString(TIUtilities.DecimalPlaces((double)single_armor_point_mass_tons, 7, 0)) });
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x00059940 File Offset: 0x00057B40
	public string GetLocalizeCostPerTon()
	{
		return Loc.T("TIShipArmorTemplate.ResourcesPerTon", new object[] { this.buildCost(1f, 0f).ToString("Relevant", false, false, null, false, FactionResource.None) });
	}

	// Token: 0x040010AE RID: 4270
	public const float plateArea_m2 = 0.005f;

	// Token: 0x040010AF RID: 4271
	public const float damagePoint_MJ = 20f;

	// Token: 0x040010B0 RID: 4272
	public float density_kgm3;

	// Token: 0x040010B1 RID: 4273
	public float heatofVaporization_MJkg;

	// Token: 0x040010B2 RID: 4274
	public float xRayHalfValue_cm;

	// Token: 0x040010B3 RID: 4275
	public float baryonicHalfValue_cm;

	// Token: 0x040010B4 RID: 4276
	public List<ArmorSpecialties> specialties = new List<ArmorSpecialties>();

	// Token: 0x040010B5 RID: 4277
	public const float CINEMATIC_LATERAL_ARMOR_VOLUME_SCALING = 0.75f;

	// Token: 0x040010B6 RID: 4278
	public const float REALISTIC_CAP_ARMOR_ANGLE_MULTIPLIER = 2f;

	// Token: 0x040010B7 RID: 4279
	public const float REALISTIC_CAP_ARMOR_ANGLE_VOLUME_MULTIPLIER = 3f;
}
