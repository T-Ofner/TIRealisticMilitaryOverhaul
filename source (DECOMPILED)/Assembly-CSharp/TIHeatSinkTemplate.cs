using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003CA RID: 970
public class TIHeatSinkTemplate : TIShipModuleTemplate
{
	// Token: 0x17000239 RID: 569
	// (get) Token: 0x0600129C RID: 4764 RVA: 0x00058A77 File Offset: 0x00056C77
	public override List<ShipModuleSlotType> allowedSlots
	{
		get
		{
			return new List<ShipModuleSlotType> { ShipModuleSlotType.Utility };
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x0600129D RID: 4765 RVA: 0x00058A85 File Offset: 0x00056C85
	public override TIHeatSinkTemplate ref_heatSink
	{
		get
		{
			return this;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x0600129E RID: 4766 RVA: 0x00058A88 File Offset: 0x00056C88
	public override bool isHeatSink
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x00058A8C File Offset: 0x00056C8C
	public override string GetDescriptionData(TISpaceShipState ship, TISpaceShipTemplate shipTemplate = null, bool prospective = false, ShipModuleSlotType slot = ShipModuleSlotType.None, bool splitFireModes = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(this.GetLocalizedMass());
		if (this.crew > 0)
		{
			stringBuilder.AppendLine(base.GetLocalizedCrew());
		}
		stringBuilder.AppendLine(this.GetLocalizedCapacity());
		stringBuilder.AppendLine(this.GetLocalizedCost());
		return stringBuilder.ToString();
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x00058AE2 File Offset: 0x00056CE2
	public string GetLocalizedCapacity()
	{
		return Loc.T("TIHeatSinkTemplate.Capacity", new object[] { this.heatCapacity_GJ.ToString("N0") });
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x00058B07 File Offset: 0x00056D07
	public override float AIScoringValueForResearch()
	{
		return this.heatCapacity_GJ * 2f / this.mass_tons;
	}

	// Token: 0x040010A8 RID: 4264
	public float heatCapacity_GJ;
}
