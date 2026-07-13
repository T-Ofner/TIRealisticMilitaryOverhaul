using System;
using System.Text;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200076C RID: 1900
	public class TIMissionControlFacilityState : TIRegionSpaceFacilityState
	{
		// Token: 0x060039BA RID: 14778 RVA: 0x00154004 File Offset: 0x00152204
		public override string GetDisplayName(TIFactionState faction)
		{
			string dataName = base.region.template.dataName;
			string text = new StringBuilder("TIRegionTemplate.MissionControlName.").Append(dataName).ToString();
			if (GameControl.control.scenarioTemplate.scenarioPrefix != null && GameControl.control.scenarioTemplate.templatesToUseDefaultLocalization.Contains("TIRegionTemplate"))
			{
				string text2 = new StringBuilder("TIRegionTemplate.MissionControlName.").Append(dataName).ToString();
				if (Loc.T(text2) == text2)
				{
					text = text.Replace(GameControl.control.scenarioTemplate.scenarioPrefix, "");
				}
			}
			string text3 = Loc.T(text);
			if (text3 == string.Empty || text3 == text)
			{
				text3 = Loc.T("TIRegionTemplate.MissionControlName.Generic", new object[] { base.region.displayName });
			}
			return text3;
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x001540E0 File Offset: 0x001522E0
		public override float GetAIValuation()
		{
			return (float)base.region.missionControl;
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060039BC RID: 14780 RVA: 0x001540EE File Offset: 0x001522EE
		public override string descriptor
		{
			get
			{
				return Loc.T("UI.Nation.MissionControlFacility");
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060039BD RID: 14781 RVA: 0x001540FA File Offset: 0x001522FA
		public override string description
		{
			get
			{
				return Loc.T("UI.Nation.MissionControlDescription");
			}
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x00154106 File Offset: 0x00152306
		public override bool Extant()
		{
			return base.region.missionControl > 0;
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x00154116 File Offset: 0x00152316
		public override int GetSize()
		{
			if (base.region.missionControl >= 10)
			{
				return 3;
			}
			if (base.region.missionControl < 3)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x0015413C File Offset: 0x0015233C
		public override Sprite GetIcon(TIFactionState faction)
		{
			switch (this.GetSize())
			{
			case 1:
				return AssetCacheManager.missionControlFacilitySmallIcon;
			case 3:
				return AssetCacheManager.missionControlFacilityLargeIcon;
			}
			return AssetCacheManager.missionControlFacilityMediumIcon;
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x00154178 File Offset: 0x00152378
		public override string GetIconResourcePath(TIFactionState faction)
		{
			switch (this.GetSize())
			{
			case 1:
				return TemplateManager.global.pathGeoscapeMissionControl1;
			case 3:
				return TemplateManager.global.pathGeoscapeMissionControl3;
			}
			return TemplateManager.global.pathGeoscapeMissionControl2;
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x001541C4 File Offset: 0x001523C4
		public override string GetIllustrationPath(TIFactionState faction)
		{
			switch (this.GetSize())
			{
			default:
				return TemplateManager.global.illus_missionControlFacilitySmallPath;
			case 2:
				return TemplateManager.global.illus_missionControlFacilityMediumPath;
			case 3:
				return TemplateManager.global.illus_missionControlFacilityLargePath;
			}
		}
	}
}
