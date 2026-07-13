using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200082C RID: 2092
	public class CouncilorRecruitListItemController : MonoBehaviour
	{
		// Token: 0x06004BA9 RID: 19369 RVA: 0x001FC05E File Offset: 0x001FA25E
		public void Init(CouncilGridController controller)
		{
			this.controller = controller;
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x001FC068 File Offset: 0x001FA268
		public void ItemSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.selectedCandidate = this.councilor;
			this.controller.confirmRecruitBox.SetActive(false);
			this.controller.UpdateCandidateDetail(this.councilor);
			this.controller.SelectCandidateListItem(this);
		}

		// Token: 0x06004BAB RID: 19371 RVA: 0x001FC0C0 File Offset: 0x001FA2C0
		public void UpdateListItem(TICouncilorState councilor, TIFactionState council)
		{
			this.councilor = councilor;
			this.council = council;
			this.candidateName.text = councilor.displayName;
			this.profession.text = councilor.typeTemplate.displayName;
			this.cost.text = councilor.GetRecruitCostString(council, true);
			this.persuasion.text = councilor.GetAttribute(CouncilorAttribute.Persuasion, false, true, true, false, false, false).ToString();
			this.investigation.text = councilor.GetAttribute(CouncilorAttribute.Investigation, false, true, true, false, false, false).ToString();
			this.espionage.text = councilor.GetAttribute(CouncilorAttribute.Espionage, false, true, true, false, false, false).ToString();
			this.command.text = councilor.GetAttribute(CouncilorAttribute.Command, false, true, true, false, false, false).ToString();
			this.administration.text = councilor.GetAttribute(CouncilorAttribute.Administration, false, true, true, false, false, false).ToString();
			this.science.text = councilor.GetAttribute(CouncilorAttribute.Science, false, true, true, false, false, false).ToString();
			this.security.text = councilor.GetAttribute(CouncilorAttribute.Security, false, true, true, false, false, false).ToString();
			this.loyalty.text = councilor.GetAttribute(CouncilorAttribute.ApparentLoyalty, false, true, true, false, false, false).ToString();
			this.persuasionTitle.SetText(Loc.T("UI.Global.PersuasionShort"));
			this.investigationTitle.SetText(Loc.T("UI.Global.InvestigationShort"));
			this.espionageTitle.SetText(Loc.T("UI.Global.EspionageShort"));
			this.commandTitle.SetText(Loc.T("UI.Global.CommandShort"));
			this.administrationTitle.SetText(Loc.T("UI.Global.AdministrationShort"));
			this.scienceTitle.SetText(Loc.T("UI.Global.ScienceShort"));
			this.securityTitle.SetText(Loc.T("UI.Global.SecurityShort"));
			this.loyaltyTitle.SetText(Loc.T("UI.Global.LoyaltyShort"));
			GameControl.assetLoader.LoadAssetForImageAssignment(councilor.portraitResource, this.portrait);
			this.nationalityFlag.sprite = councilor.homeNation.flag;
			this.jobTooltip.SetDelegate("BodyText", () => councilor.typeTemplate.description);
		}

		// Token: 0x06004BAC RID: 19372 RVA: 0x001FC359 File Offset: 0x001FA559
		public void SetSelected(bool selected)
		{
			if (selected)
			{
				this.backgroundImage.sprite = this.selectedBackground;
				return;
			}
			this.backgroundImage.sprite = this.defaultBackground;
		}

		// Token: 0x04002D32 RID: 11570
		private CouncilGridController controller;

		// Token: 0x04002D33 RID: 11571
		public TMP_Text candidateName;

		// Token: 0x04002D34 RID: 11572
		public TMP_Text profession;

		// Token: 0x04002D35 RID: 11573
		public TMP_Text cost;

		// Token: 0x04002D36 RID: 11574
		public TMP_Text persuasion;

		// Token: 0x04002D37 RID: 11575
		public TMP_Text investigation;

		// Token: 0x04002D38 RID: 11576
		public TMP_Text espionage;

		// Token: 0x04002D39 RID: 11577
		public TMP_Text command;

		// Token: 0x04002D3A RID: 11578
		public TMP_Text administration;

		// Token: 0x04002D3B RID: 11579
		public TMP_Text science;

		// Token: 0x04002D3C RID: 11580
		public TMP_Text security;

		// Token: 0x04002D3D RID: 11581
		public TMP_Text loyalty;

		// Token: 0x04002D3E RID: 11582
		public TMP_Text persuasionTitle;

		// Token: 0x04002D3F RID: 11583
		public TMP_Text investigationTitle;

		// Token: 0x04002D40 RID: 11584
		public TMP_Text espionageTitle;

		// Token: 0x04002D41 RID: 11585
		public TMP_Text commandTitle;

		// Token: 0x04002D42 RID: 11586
		public TMP_Text administrationTitle;

		// Token: 0x04002D43 RID: 11587
		public TMP_Text scienceTitle;

		// Token: 0x04002D44 RID: 11588
		public TMP_Text securityTitle;

		// Token: 0x04002D45 RID: 11589
		public TMP_Text loyaltyTitle;

		// Token: 0x04002D46 RID: 11590
		public TooltipTrigger jobTooltip;

		// Token: 0x04002D47 RID: 11591
		public Image portrait;

		// Token: 0x04002D48 RID: 11592
		public Image nationalityFlag;

		// Token: 0x04002D49 RID: 11593
		public TICouncilorState councilor;

		// Token: 0x04002D4A RID: 11594
		public TIFactionState council;

		// Token: 0x04002D4B RID: 11595
		public Image backgroundImage;

		// Token: 0x04002D4C RID: 11596
		public Sprite defaultBackground;

		// Token: 0x04002D4D RID: 11597
		public Sprite selectedBackground;
	}
}
