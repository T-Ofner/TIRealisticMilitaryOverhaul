using System;
using System.Text;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200076B RID: 1899
	public class TILaunchFacilityState : TIRegionSpaceFacilityState
	{
		// Token: 0x060039B0 RID: 14768 RVA: 0x00153DDE File Offset: 0x00151FDE
		public override float GetAIValuation()
		{
			return base.region.boostPerYear_dekatons + (float)base.region.numSTOFighters;
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x00153DF8 File Offset: 0x00151FF8
		public override string GetDisplayName(TIFactionState faction)
		{
			string dataName = base.region.template.dataName;
			string text = new StringBuilder("TIRegionTemplate.BoostFacilityName.").Append(dataName).ToString();
			if (GameControl.control.scenarioTemplate.scenarioPrefix != null && GameControl.control.scenarioTemplate.templatesToUseDefaultLocalization.Contains("TIRegionTemplate"))
			{
				string text2 = new StringBuilder("TIRegionTemplate.BoostFacilityName.").Append(dataName).ToString();
				if (Loc.T(text2) == text2)
				{
					text = text.Replace(GameControl.control.scenarioTemplate.scenarioPrefix, "");
				}
			}
			string text3 = Loc.T(text);
			if (text3 == string.Empty || text3 == text)
			{
				text3 = Loc.T("TIRegionTemplate.BoostFacilityName.Generic", new object[] { base.region.displayName });
			}
			return text3;
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x060039B2 RID: 14770 RVA: 0x00153ED4 File Offset: 0x001520D4
		public override string descriptor
		{
			get
			{
				return Loc.T("UI.Nation.LaunchFacility");
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060039B3 RID: 14771 RVA: 0x00153EE0 File Offset: 0x001520E0
		public override string description
		{
			get
			{
				return Loc.T("UI.Nation.LaunchDescription");
			}
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x00153EEC File Offset: 0x001520EC
		public override bool Extant()
		{
			return base.region.boostPerYear_dekatons > 0f;
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x00153F00 File Offset: 0x00152100
		public override int GetSize()
		{
			if (base.region.boostPerYear_dekatons >= 100f)
			{
				return 3;
			}
			if (base.region.boostPerYear_dekatons < 50f)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x00153F2C File Offset: 0x0015212C
		public override Sprite GetIcon(TIFactionState faction)
		{
			switch (this.GetSize())
			{
			case 1:
				return AssetCacheManager.launchFacilitySmallIcon;
			case 3:
				return AssetCacheManager.launchFacilityLargeIcon;
			}
			return AssetCacheManager.launchFacilityMediumIcon;
		}

		// Token: 0x060039B7 RID: 14775 RVA: 0x00153F68 File Offset: 0x00152168
		public override string GetIconResourcePath(TIFactionState faction)
		{
			switch (this.GetSize())
			{
			case 1:
				return TemplateManager.global.pathGeoscapeLaunchSite1;
			case 3:
				return TemplateManager.global.pathGeoscapeLaunchSite3;
			}
			return TemplateManager.global.pathGeoscapeLaunchSite2;
		}

		// Token: 0x060039B8 RID: 14776 RVA: 0x00153FB4 File Offset: 0x001521B4
		public override string GetIllustrationPath(TIFactionState faction)
		{
			switch (this.GetSize())
			{
			default:
				return TemplateManager.global.illus_launchFacilitySmallPath;
			case 2:
				return TemplateManager.global.illus_launchFacilityMediumPath;
			case 3:
				return TemplateManager.global.illus_launchFacilityLargePath;
			}
		}
	}
}
