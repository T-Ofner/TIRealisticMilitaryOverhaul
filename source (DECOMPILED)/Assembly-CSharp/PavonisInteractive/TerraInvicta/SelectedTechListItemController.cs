using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008BE RID: 2238
	public class SelectedTechListItemController : MonoBehaviour
	{
		// Token: 0x060055CF RID: 21967 RVA: 0x00272D14 File Offset: 0x00270F14
		public void UpdateData(TIGenericTechTemplate tech, ResearchScreenController controller, ChildTechGridItemController techTreeObjectLink)
		{
			TIFactionState activePlayer = GameControl.control.activePlayer;
			this.controller = controller;
			this.techTreeLink = techTreeObjectLink;
			if (tech.ShouldHide(activePlayer))
			{
				base.gameObject.SetActive(false);
				return;
			}
			base.gameObject.SetActive(true);
			this.techNameText.SetText(tech.displayName);
			this.techTooltip.SetDelegate("BodyText", () => activePlayer.GetCachedTechTooltipString(tech));
			float num = 1f;
			if (tech.ref_project != null)
			{
				num = activePlayer.GetProjectUnlockChance(tech.ref_project, activePlayer.TechContributionBonus(tech.ref_project)) / 100f;
				this.projectIcon.SetActive(true);
			}
			else
			{
				this.projectIcon.SetActive(false);
			}
			this.techUnlockChanceText.SetText(num.ToPercent("P0"));
			int techStatusAppearanceIndex = ResearchScreenController.GetTechStatusAppearanceIndex(tech, activePlayer);
			this.lockIcon.color = controller.techStatusIconColors[techStatusAppearanceIndex];
			this.xIcon.color = controller.techStatusIconColors[techStatusAppearanceIndex];
			this.checkIcon.color = controller.techStatusIconColors[techStatusAppearanceIndex];
			this.lockIcon.gameObject.SetActive(false);
			this.techUnlockChanceText.gameObject.SetActive(false);
			if (techStatusAppearanceIndex == 1)
			{
				this.techUnlockChanceText.gameObject.SetActive(true);
				TIProjectTemplate tiprojectTemplate = tech as TIProjectTemplate;
				if (tiprojectTemplate != null)
				{
					float projectProgressValueByTemplateFraction = activePlayer.GetProjectProgressValueByTemplateFraction(tiprojectTemplate);
					this.techUnlockChanceText.SetText(projectProgressValueByTemplateFraction.ToPercent("P0"));
				}
			}
			if (techStatusAppearanceIndex == 5)
			{
				this.techUnlockChanceText.gameObject.SetActive(true);
				float accumulatedResearchByTech = TIGlobalResearchState.GetAccumulatedResearchByTech(tech as TITechTemplate);
				this.techUnlockChanceText.SetText((accumulatedResearchByTech / tech.GetResearchCost(activePlayer)).ToPercent("P0"));
			}
			if (techStatusAppearanceIndex == 10 || techStatusAppearanceIndex == 11)
			{
				this.lockIcon.gameObject.SetActive(true);
				this.techUnlockChanceText.gameObject.SetActive(true);
				this.techUnlockChanceText.SetText(num.ToPercent("P0"));
			}
			if (techStatusAppearanceIndex == 2 || techStatusAppearanceIndex == 6 || techStatusAppearanceIndex == 9 || techStatusAppearanceIndex == 7)
			{
				this.lockIcon.gameObject.SetActive(true);
			}
			if (techStatusAppearanceIndex == 0 || techStatusAppearanceIndex == 4 || techStatusAppearanceIndex == 8)
			{
				this.checkIcon.gameObject.SetActive(true);
				this.techUnlockChanceText.gameObject.SetActive(true);
			}
			else
			{
				this.checkIcon.gameObject.SetActive(false);
			}
			this.backgroundGradient.sprite = controller.techStatusGradient[techStatusAppearanceIndex];
			this.xIcon.gameObject.SetActive(techStatusAppearanceIndex == 3 || techStatusAppearanceIndex == 7);
		}

		// Token: 0x060055D0 RID: 21968 RVA: 0x00273017 File Offset: 0x00271217
		public void OnClickItem()
		{
			if (this.techTreeLink != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
				this.controller.GotoSearchItem(this.techTreeLink, this.controller.currentTechTreeViewed);
			}
		}

		// Token: 0x04003CB5 RID: 15541
		public TMP_Text techNameText;

		// Token: 0x04003CB6 RID: 15542
		public TMP_Text techUnlockChanceText;

		// Token: 0x04003CB7 RID: 15543
		public Image lockIcon;

		// Token: 0x04003CB8 RID: 15544
		public Image xIcon;

		// Token: 0x04003CB9 RID: 15545
		public Image checkIcon;

		// Token: 0x04003CBA RID: 15546
		public GameObject projectIcon;

		// Token: 0x04003CBB RID: 15547
		public Image backgroundGradient;

		// Token: 0x04003CBC RID: 15548
		public TooltipTrigger techTooltip;

		// Token: 0x04003CBD RID: 15549
		private ResearchScreenController controller;

		// Token: 0x04003CBE RID: 15550
		private ChildTechGridItemController techTreeLink;
	}
}
