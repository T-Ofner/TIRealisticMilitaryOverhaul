using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003C8 RID: 968
public class TIBatteryTemplate : TIUtilityModuleTemplate
{
	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06001273 RID: 4723 RVA: 0x00058440 File Offset: 0x00056640
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			return new List<ShipModuleSlotType> { ShipModuleSlotType.Utility };
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06001274 RID: 4724 RVA: 0x0005844E File Offset: 0x0005664E
	public override TIBatteryTemplate ref_battery
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x06001275 RID: 4725 RVA: 0x00058451 File Offset: 0x00056651
	public override bool isBattery
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x00058454 File Offset: 0x00056654
	public float GetTimeToFullCharge_minutes(bool fighterHull)
	{
		return this.GetCapacity(fighterHull) / this.rechargeRate_GJs / 60f;
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x0005846A File Offset: 0x0005666A
	public float GetCapacity(bool fighterHull)
	{
		return this.energyCapacity_GJ * (fighterHull ? 0.1f : 1f);
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x00058482 File Offset: 0x00056682
	public override float buildMass_tons(float value1 = 0f, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false)
	{
		return this.mass_tons * (bValue ? 0.1f : 1f);
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x0005849C File Offset: 0x0005669C
	public override string GetDescriptionData(TISpaceShipState ship, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag3;
		if (ship == null)
		{
			bool? flag;
			if (shipTemplate == null)
			{
				flag = null;
			}
			else
			{
				TIShipHullTemplate hullTemplate = shipTemplate.hullTemplate;
				flag = ((hullTemplate != null) ? new bool?(hullTemplate.noShipyardBuild) : null);
			}
			bool? flag2 = flag;
			flag3 = flag2.GetValueOrDefault();
		}
		else
		{
			flag3 = ship.template.hullTemplate.noShipyardBuild;
		}
		bool flag4 = flag3;
		stringBuilder.AppendLine(this.GetLocalizedMass());
		if (this.crew > 0)
		{
			stringBuilder.AppendLine(base.GetLocalizedCrew());
		}
		stringBuilder.AppendLine(this.GetLocalizedCapacity(flag4));
		stringBuilder.AppendLine(this.GetLocalizedRechargeRateInMinutes(flag4));
		stringBuilder.AppendLine(this.GetLocalizedCost());
		return stringBuilder.ToString();
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x0005854C File Offset: 0x0005674C
	public string GetLocalizedCapacity(bool fighterHull)
	{
		return Loc.T("TIBatteryTemplate.Capacity", new object[] { this.GetCapacity(fighterHull).ToString("N0") });
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x00058580 File Offset: 0x00056780
	public string GetLocalizedRechargeRateInMinutes(bool fighterHull)
	{
		return Loc.T("TIBatteryTemplate.RechargeRateMin", new object[] { this.GetTimeToFullCharge_minutes(fighterHull).ToString("N0") });
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x000585B4 File Offset: 0x000567B4
	public override float AIScoringValueForResearch()
	{
		return this.energyCapacity_GJ * this.rechargeRate_GJs * 100f / this.buildMass_tons(0f, 0f, 0f, 0f, false);
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x0600127D RID: 4733 RVA: 0x000585E5 File Offset: 0x000567E5
	public override bool exoFighterPart
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0400109F RID: 4255
	public const float fighterVariantSizeReduction = 0.1f;

	// Token: 0x040010A0 RID: 4256
	public float energyCapacity_GJ;

	// Token: 0x040010A1 RID: 4257
	public float rechargeRate_GJs;
}
