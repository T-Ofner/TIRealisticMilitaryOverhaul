using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003CB RID: 971
public class TIUtilityModuleTemplate : TIShipModuleTemplate
{
	// Token: 0x1700023C RID: 572
	// (get) Token: 0x060012A3 RID: 4771 RVA: 0x00058B24 File Offset: 0x00056D24
	public float marineOpsValue
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.Assault && this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.MarineOpsDefenseOnly)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x060012A4 RID: 4772 RVA: 0x00058B4F File Offset: 0x00056D4F
	public float ECMValue
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.ECM)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x060012A5 RID: 4773 RVA: 0x00058B6C File Offset: 0x00056D6C
	public float targetingValue
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.TargetingComputer)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00058B89 File Offset: 0x00056D89
	public float fleetMCValue
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.ReduceFleetMCConsumption)
			{
				return 1f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x060012A7 RID: 4775 RVA: 0x00058BA6 File Offset: 0x00056DA6
	public float thrustMultiplier
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.ThrustMultiplier)
			{
				return 1f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00058BC2 File Offset: 0x00056DC2
	public float EVMultiplier
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.EVMultiplier)
			{
				return 1f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x060012A9 RID: 4777 RVA: 0x00058BDE File Offset: 0x00056DDE
	public float laserPowerBonus_MW
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.LaserPowerBonus)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x060012AA RID: 4778 RVA: 0x00058BFA File Offset: 0x00056DFA
	public float shipSpaceScienceModuleResearchBonus
	{
		get
		{
			if (!this.specialModuleRules.Contains(SpecialModuleRule.GenerateSpaceScienceBonus))
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x060012AB RID: 4779 RVA: 0x00058C17 File Offset: 0x00056E17
	public float salvageBonus
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.SalvageBonus)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x060012AC RID: 4780 RVA: 0x00058C34 File Offset: 0x00056E34
	public float armorMaxBonus
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.ArmorStruts)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x060012AD RID: 4781 RVA: 0x00058C51 File Offset: 0x00056E51
	public float componentArmorValue
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.ComponentArmor)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x060012AE RID: 4782 RVA: 0x00058C6E File Offset: 0x00056E6E
	public float vectorThrustBonus
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.RotationalThrust)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x060012AF RID: 4783 RVA: 0x00058C8B File Offset: 0x00056E8B
	public float particleBeamPowerBonus_MW
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.ParticleBeamPowerBonus)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x060012B0 RID: 4784 RVA: 0x00058CA8 File Offset: 0x00056EA8
	public float magazineAmmoBonus
	{
		get
		{
			if (this.specialModuleRules.FirstOrDefault<SpecialModuleRule>() != SpecialModuleRule.Magazine)
			{
				return 0f;
			}
			return this.specialModuleValue;
		}
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x060012B1 RID: 4785 RVA: 0x00058CC5 File Offset: 0x00056EC5
	public bool requiresHydrogenPropellant
	{
		get
		{
			return this.specialModuleRules.Contains(SpecialModuleRule.RequiresHydrogenPropellant);
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x060012B2 RID: 4786 RVA: 0x00058CD4 File Offset: 0x00056ED4
	public bool requiresNuclearDrive
	{
		get
		{
			return this.specialModuleRules.Contains(SpecialModuleRule.RequiresNuclearDrive);
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x060012B3 RID: 4787 RVA: 0x00058CE3 File Offset: 0x00056EE3
	public bool requiresFissionDrive
	{
		get
		{
			return this.specialModuleRules.Contains(SpecialModuleRule.RequiresFissionDrive);
		}
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00058CF2 File Offset: 0x00056EF2
	public bool requiresFusionDrive
	{
		get
		{
			return this.specialModuleRules.Contains(SpecialModuleRule.RequiresFusionDrive);
		}
	}

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x060012B5 RID: 4789 RVA: 0x00058D01 File Offset: 0x00056F01
	public bool requiresNonISRUDrive
	{
		get
		{
			return this.specialModuleRules.Contains(SpecialModuleRule.RequiresNonISRUDrive);
		}
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x060012B6 RID: 4790 RVA: 0x00058D10 File Offset: 0x00056F10
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			return new List<ShipModuleSlotType> { ShipModuleSlotType.Utility };
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x060012B7 RID: 4791 RVA: 0x00058D1E File Offset: 0x00056F1E
	public override TIUtilityModuleTemplate ref_utilityModule
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x060012B8 RID: 4792 RVA: 0x00058D21 File Offset: 0x00056F21
	public override bool isUtilityModule
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x060012B9 RID: 4793 RVA: 0x00058D24 File Offset: 0x00056F24
	public override string description
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description.").Append(base.dataName).ToString(), new object[]
			{
				this.laserPowerBonus_MW.ToString(),
				(this.thrustMultiplier - 1f).ToPercent("P0"),
				(this.EVMultiplier - 1f).ToPercent("P0"),
				this.marineOpsValue.ToString(),
				this.powerRequirement_MW.ToString(),
				this.shipSpaceScienceModuleResearchBonus.ToPercent("P0"),
				this.ECMValue.ToPercent("P0"),
				(1f - this.fleetMCValue).ToPercent("P0"),
				this.salvageBonus.ToPercent("P0"),
				this.targetingValue.ToPercent("P0"),
				(1f - this.componentArmorValue).ToPercent("P0"),
				this.armorMaxBonus.ToPercent("P0"),
				TIUtilities.FormatBigNumber((double)this.vectorThrustBonus, 1, false),
				this.particleBeamPowerBonus_MW.ToString(),
				this.magazineAmmoBonus.ToPercent("P0")
			});
		}
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x00058E95 File Offset: 0x00057095
	public override float buildMass_tons(float value1 = 0f, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false)
	{
		return this.mass_tons;
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x00058EA0 File Offset: 0x000570A0
	public override string GetDescriptionData(TISpaceShipState ship, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(this.GetLocalizedMass());
		if (this.crew > 0)
		{
			stringBuilder.AppendLine(base.GetLocalizedCrew());
		}
		stringBuilder.AppendLine(this.GetLocalizedCost());
		if (this.requiresHydrogenPropellant)
		{
			stringBuilder.AppendLine(Loc.T("TIUtilityModuleTemplate.description.RequiresHydrogenPropellant"));
		}
		if (this.requiresFusionDrive)
		{
			stringBuilder.AppendLine(Loc.T("TIUtilityModuleTemplate.description.RequiresFusionDrive"));
		}
		else if (this.requiresFissionDrive)
		{
			stringBuilder.AppendLine(Loc.T("TIUtilityModuleTemplate.description.RequiresFissionDrive"));
		}
		else if (this.requiresNuclearDrive)
		{
			stringBuilder.AppendLine(Loc.T("TIUtilityModuleTemplate.description.RequiresNuclearDrive"));
		}
		if (this.requiresNonISRUDrive)
		{
			stringBuilder.AppendLine(Loc.T("TIUtilityModuleTemplate.description.RequiresNonISRUDrive"));
		}
		if (this.minConsTier > 1)
		{
			stringBuilder.AppendLine(Loc.T("TIUtilityModuleTemplate.description.ConsTier"));
		}
		if (this.specialModuleRules.Contains(SpecialModuleRule.ImmuneToDamage))
		{
			stringBuilder.AppendLine(Loc.T("TIUtilityModuleTemplate.description.ImmuneToDamage"));
		}
		if (this.specialModuleRules.Contains(SpecialModuleRule.FullRepairCost))
		{
			stringBuilder.AppendLine(Loc.T("TIUtilityModuleTemplate.description.FullRepairCost", new object[] { TemplateManager.global.shipPartRepairBaseCostMultiplier.ToPercent("P0") }));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x060012BC RID: 4796 RVA: 0x00058FE1 File Offset: 0x000571E1
	public override float repairCostMultipler
	{
		get
		{
			if (!this.specialModuleRules.Contains(SpecialModuleRule.FullRepairCost))
			{
				return TemplateManager.global.shipPartRepairBaseCostMultiplier;
			}
			return 1f;
		}
	}

	// Token: 0x040010A9 RID: 4265
	public int grouping = -1;

	// Token: 0x040010AA RID: 4266
	public float powerRequirement_MW;

	// Token: 0x040010AB RID: 4267
	public float specialModuleValue;

	// Token: 0x040010AC RID: 4268
	public int minConsTier;

	// Token: 0x040010AD RID: 4269
	public List<SpecialModuleRule> specialModuleRules = new List<SpecialModuleRule>();
}
