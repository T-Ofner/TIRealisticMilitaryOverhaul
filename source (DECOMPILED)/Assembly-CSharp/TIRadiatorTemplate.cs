using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003C9 RID: 969
public class TIRadiatorTemplate : TIShipPartTemplate
{
	// Token: 0x17000232 RID: 562
	// (get) Token: 0x0600127F RID: 4735 RVA: 0x000585F0 File Offset: 0x000567F0
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			return new List<ShipModuleSlotType> { ShipModuleSlotType.Radiator };
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x06001280 RID: 4736 RVA: 0x000585FE File Offset: 0x000567FE
	public override TIRadiatorTemplate ref_radiator
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x06001281 RID: 4737 RVA: 0x00058601 File Offset: 0x00056801
	public override bool isRadiator
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x06001282 RID: 4738 RVA: 0x00058604 File Offset: 0x00056804
	public override bool hasModel
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x00058607 File Offset: 0x00056807
	public string combatUIPath_On_OK(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_").Append(this.combatUIpath).Append("_ON_A")
			.ToString();
	}

	// Token: 0x06001284 RID: 4740 RVA: 0x0005863A File Offset: 0x0005683A
	public string combatUIPath_Off_OK(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_radiator_OFF_A").ToString();
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x00058658 File Offset: 0x00056858
	public string combatUIPath_On_Damaged(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_").Append(this.combatUIpath).Append("_ON_B")
			.ToString();
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x0005868B File Offset: 0x0005688B
	public string combatUIPath_Off_Damaged(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_radiator_OFF_B").ToString();
	}

	// Token: 0x06001287 RID: 4743 RVA: 0x000586A9 File Offset: 0x000568A9
	public string combatUIPath_On_Destroyed(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_").Append(this.combatUIpath).Append("_ON_C")
			.ToString();
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x000586DC File Offset: 0x000568DC
	public string combatUIPath_Off_Destroyed(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_mini_radiator_OFF_C").ToString();
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x000586FA File Offset: 0x000568FA
	public string largecombatUI_On(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_").Append(this.combatUIpath).Append("_ON")
			.ToString();
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x0005872D File Offset: 0x0005692D
	public string largecombatUI_Off(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("_radiator_OFF").ToString();
	}

	// Token: 0x0600128B RID: 4747 RVA: 0x0005874C File Offset: 0x0005694C
	public string radiatorUIResourcePath(TIShipHullTemplate hull, int idx)
	{
		return new StringBuilder(hull.combatUIpath[idx]).Append("/radiators/").Append(hull.path2[idx]).Append("_mini_")
			.Append(this.combatUIpath)
			.Append("_ON_A")
			.ToString();
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x000587A1 File Offset: 0x000569A1
	public float radiatorSurfaceArea_m2(float wasteHeat_GW)
	{
		return this.buildMass_kg(wasteHeat_GW) / this.specificMass_2s_kgm2;
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x000587B1 File Offset: 0x000569B1
	public float radiatorArea_m2(float wasteHeat_GW)
	{
		return this.radiatorSurfaceArea_m2(wasteHeat_GW) / 2f;
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x0600128E RID: 4750 RVA: 0x000587C0 File Offset: 0x000569C0
	public float specificMass_tonsm2
	{
		get
		{
			return this.specificMass_2s_kgm2 / 1000f;
		}
	}

	// Token: 0x0600128F RID: 4751 RVA: 0x000587CE File Offset: 0x000569CE
	public float buildMass_kg(float wasteHeat_GW)
	{
		return wasteHeat_GW * 1000000f / this.specificPower_2s_KWkg;
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x000587DE File Offset: 0x000569DE
	public override float buildMass_tons(float wasteHeat_GW, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false)
	{
		return this.buildMass_kg(wasteHeat_GW) / 1000f;
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x06001291 RID: 4753 RVA: 0x000587ED File Offset: 0x000569ED
	public float tonsPerGW
	{
		get
		{
			return this.buildMass_tons(1f, 0f, 0f, 0f, false);
		}
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06001292 RID: 4754 RVA: 0x0005880A File Offset: 0x00056A0A
	public override bool exoFighterPart
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x00058810 File Offset: 0x00056A10
	public override TIResourcesCost buildCost(float wasteHeat_GW, float value2 = 0f)
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		tiresourcesCost.SumCosts_NoDuration(this.weightedBuildMaterials.ToResourcesCost(this.buildMass_tons(wasteHeat_GW, value2, 0f, 0f, false) * TemplateManager.global.spaceResourceToTons));
		return tiresourcesCost;
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x00058854 File Offset: 0x00056A54
	public override string GetDescriptionData(TISpaceShipState ship, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!prospective && shipTemplate.radiatorMass_tons != 0f)
		{
			stringBuilder.AppendLine(this.GetLocalizedMass(shipTemplate));
			stringBuilder.AppendLine(this.GetLocalizedCost(shipTemplate));
		}
		if (this.crew > 0)
		{
			stringBuilder.AppendLine(base.GetLocalizedCrew());
		}
		stringBuilder.AppendLine(this.GetLocalizedVulnerability());
		stringBuilder.AppendLine(this.GetLocalizedTonsPerGW());
		stringBuilder.AppendLine(this.GetLocalizedCostPerGW());
		return stringBuilder.ToString();
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x000588D6 File Offset: 0x00056AD6
	public override float AIScoringValueForResearch()
	{
		return 10f * (this.specificPower_2s_KWkg * this.specificPower_2s_KWkg * this.specificPower_2s_KWkg) / (float)this.vulnerability;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x000588FC File Offset: 0x00056AFC
	public string GetLocalizedMass(TISpaceShipTemplate shipTemplate)
	{
		return Loc.T("UI.Fleets.Mass", new object[] { TIUtilities.FormatBigOrSmallNumber(shipTemplate.radiatorMass_tons, 1, 7, 0, false, false) });
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x0005892C File Offset: 0x00056B2C
	public string GetLocalizedCost(TISpaceShipTemplate shipTemplate)
	{
		return Loc.T("UI.Fleets.Cost", new object[] { shipTemplate.radiatorsBuildCost.ToString("Relevant", false, false, null, false, FactionResource.None) });
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x00058964 File Offset: 0x00056B64
	public string GetLocalizedVulnerability()
	{
		int num = this.vulnerability;
		string text;
		if (num <= 1)
		{
			text = Loc.T("TIRadiatorTemplate.VeryLow");
		}
		else
		{
			int num2 = num;
			if (num2 >= 2 && num2 <= 4)
			{
				text = Loc.T("TIRadiatorTemplate.Low");
			}
			else
			{
				int num3 = num;
				if (num3 >= 5 && num3 <= 10)
				{
					text = Loc.T("TIRadiatorTemplate.Moderate");
				}
				else
				{
					int num4 = num;
					if (num4 >= 11 && num4 <= 20)
					{
						text = Loc.T("TIRadiatorTemplate.High");
					}
					else
					{
						text = Loc.T("TIRadiatorTemplate.VeryHigh");
					}
				}
			}
		}
		return Loc.T("TIRadiatorTemplate.CombatVulnerability", new object[] { text });
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x000589F4 File Offset: 0x00056BF4
	public string GetLocalizedTonsPerGW()
	{
		return Loc.T("TIRadiatorTemplate.TonsPerGW", new object[] { this.tonsPerGW.ToString(TIUtilities.DecimalPlaces((double)this.tonsPerGW, 7, 0)) });
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x00058A30 File Offset: 0x00056C30
	public string GetLocalizedCostPerGW()
	{
		return Loc.T("TIRadiatorTemplate.CostPerGW", new object[] { this.buildCost(1f, 0f).ToString("Relevant", false, false, null, false, FactionResource.None) });
	}

	// Token: 0x040010A2 RID: 4258
	public RadiatorType radiatorType;

	// Token: 0x040010A3 RID: 4259
	public float operatingTemp_K;

	// Token: 0x040010A4 RID: 4260
	public float specificMass_2s_kgm2;

	// Token: 0x040010A5 RID: 4261
	public float specificPower_2s_KWkg;

	// Token: 0x040010A6 RID: 4262
	public int vulnerability;

	// Token: 0x040010A7 RID: 4263
	public bool collector;
}
