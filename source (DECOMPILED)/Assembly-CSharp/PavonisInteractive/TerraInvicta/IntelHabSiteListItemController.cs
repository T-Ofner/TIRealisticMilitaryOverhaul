using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000873 RID: 2163
	public class IntelHabSiteListItemController : MonoBehaviour
	{
		// Token: 0x060050BA RID: 20666 RVA: 0x00233BB8 File Offset: 0x00231DB8
		public void Initialize(IntelScreenHabSiteListItem_Data data)
		{
			this.site = data.habSiteState;
			this.habSiteName.SetText(data.habsiteName);
			this.spaceBodyName.SetText(data.spaceBodyName);
			this.siteDescription.SetText(data.siteDescription);
			this.spaceBodyIcon.sprite = this.site.ref_spaceBody.icon;
			this.controller = data.controller;
			this.habSiteHohmannTip.SetDelegate("BodyText", () => SpaceObjectDetailController.SetTimePenaltyTip(this.site.parentBody));
			if (!data.hasLaunchWindow)
			{
				this.earthLaunchWindow.SetText(string.Empty);
			}
			else
			{
				this.earthLaunchWindow.SetText(Loc.T("UI.Intel.LaunchWindowText", new object[]
				{
					TemplateManager.global.orbitInlineSpritePath,
					data.launchWindowPenalty,
					data.launchWindowCloserToPrior ? TemplateManager.global.upRedArrowInlineSpritePath : TemplateManager.global.downGreenArrowInlineSpritePath
				}));
			}
			this.SetPlanetTag();
			this.Refresh();
		}

		// Token: 0x060050BB RID: 20667 RVA: 0x00233CC0 File Offset: 0x00231EC0
		public void Refresh()
		{
			if (this.site.hasPlannedOrOperatingBase)
			{
				this.habImage.sprite = this.site.hab.icon;
				this.habImage.enabled = true;
				this.mineImage.enabled = this.site.hab.HasMine;
				this.habName.SetText(this.site.hab.GetDisplayName(GameControl.control.activePlayer));
			}
			else
			{
				this.habImage.enabled = false;
				this.mineImage.enabled = false;
				this.habName.SetText("");
			}
			this.water.SetText(TIUtilities.FormatSmallNumber(this.site.GetMonthlyProduction(FactionResource.Water), 7, 0, true, false));
			this.volatiles.SetText(TIUtilities.FormatSmallNumber(this.site.GetMonthlyProduction(FactionResource.Volatiles), 7, 0, true, false));
			this.metals.SetText(TIUtilities.FormatSmallNumber(this.site.GetMonthlyProduction(FactionResource.Metals), 7, 0, true, false));
			this.nobles.SetText(TIUtilities.FormatSmallNumber(this.site.GetMonthlyProduction(FactionResource.NobleMetals), 7, 0, true, false));
			this.fissiles.SetText(TIUtilities.FormatSmallNumber(this.site.GetMonthlyProduction(FactionResource.Fissiles), 7, 0, true, false));
		}

		// Token: 0x060050BC RID: 20668 RVA: 0x00233E0F File Offset: 0x0023200F
		public void OnClickSort(int sort)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.OnChangeHabSiteSort(sort);
		}

		// Token: 0x060050BD RID: 20669 RVA: 0x00233E29 File Offset: 0x00232029
		public void OnClickGoto()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
			TIGameState tigameState = this.site;
			this.controller.Close();
			TIUtilities.GotoGameState(tigameState, true, true, true, true, true, -1f);
		}

		// Token: 0x060050BE RID: 20670 RVA: 0x00233E58 File Offset: 0x00232058
		public void OnClickPlanetTag()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			PlayerTag[] array = (PlayerTag[])Enum.GetValues(typeof(PlayerTag));
			int num = (int)((this.site.ref_spaceBody.playerTag + 1) % (PlayerTag)array.Length);
			this.controller.activePlayer.playerControl.StartAction(new SetPlanetTagAction(this.site.ref_spaceBody, array[num]));
			this.controller.UpdateHabSiteListModelData();
			this.controller.UpdateHabSiteListSortTag();
		}

		// Token: 0x060050BF RID: 20671 RVA: 0x00233EDC File Offset: 0x002320DC
		private void SetPlanetTag()
		{
			switch (this.site.ref_spaceBody.playerTag)
			{
			case PlayerTag.Red:
				this.playerTagButtonImage.color = SpaceObjectSymbolController.PlanetTagRed;
				return;
			case PlayerTag.Green:
				this.playerTagButtonImage.color = SpaceObjectSymbolController.PlanetTagGreen;
				return;
			}
			this.playerTagButtonImage.color = Color.white;
		}

		// Token: 0x040034A9 RID: 13481
		public TIHabSiteState site;

		// Token: 0x040034AA RID: 13482
		public Image habImage;

		// Token: 0x040034AB RID: 13483
		public Image mineImage;

		// Token: 0x040034AC RID: 13484
		public TMP_Text habSiteName;

		// Token: 0x040034AD RID: 13485
		public TMP_Text habName;

		// Token: 0x040034AE RID: 13486
		public Image spaceBodyIcon;

		// Token: 0x040034AF RID: 13487
		public TMP_Text spaceBodyName;

		// Token: 0x040034B0 RID: 13488
		public TMP_Text water;

		// Token: 0x040034B1 RID: 13489
		public TMP_Text volatiles;

		// Token: 0x040034B2 RID: 13490
		public TMP_Text metals;

		// Token: 0x040034B3 RID: 13491
		public TMP_Text nobles;

		// Token: 0x040034B4 RID: 13492
		public TMP_Text fissiles;

		// Token: 0x040034B5 RID: 13493
		public TMP_Text siteDescription;

		// Token: 0x040034B6 RID: 13494
		public TMP_Text earthLaunchWindow;

		// Token: 0x040034B7 RID: 13495
		public Image playerTagButtonImage;

		// Token: 0x040034B8 RID: 13496
		private IntelScreenController controller;

		// Token: 0x040034B9 RID: 13497
		public TooltipTrigger habSiteHohmannTip;

		// Token: 0x040034BA RID: 13498
		public PlayerTag planetTag;

		// Token: 0x040034BB RID: 13499
		public double launchWindowPenalty;

		// Token: 0x040034BC RID: 13500
		public double orbitValue;
	}
}
