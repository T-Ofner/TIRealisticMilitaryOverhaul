using System;
using System.Collections.Generic;
using ModelShark;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200089B RID: 2203
	public class MissionTargetListItemController : MonoBehaviour
	{
		// Token: 0x06005305 RID: 21253 RVA: 0x00251E44 File Offset: 0x00250044
		public void Init(NotificationScreenController controller)
		{
			this.controller = controller;
		}

		// Token: 0x06005306 RID: 21254 RVA: 0x00251E50 File Offset: 0x00250050
		public void SetListItem(TIOrgState org)
		{
			this.targetIcon.sprite = org.icon;
			this.targetText.SetText(org.displayName);
			if (org.requiresNationInterest)
			{
				this.orgFlag.sprite = org.requiredNationInterest.flag;
				this.orgFlag.enabled = true;
			}
			else
			{
				this.orgFlag.enabled = false;
			}
			this.orgTier.text = org.tierStarsInline;
			this.targetTooltip.SetText("BodyText", org.description(true, GameControl.control.activePlayer, false, false));
			this.org = org;
			this.orgListItem = true;
			if (org.requiresNationInterest)
			{
				this.orgNationFlag.sprite = org.requiredNationInterest.flag;
				this.orgNationFlag.enabled = true;
			}
			else
			{
				this.orgNationFlag.enabled = false;
			}
			this.summaryDescription.SetText(org.QuickDescription(false));
			if (org.hasCouncilor)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(org.assignedCouncilor.iconResource, this.assignedCouncilorIcon);
			}
			else
			{
				this.assignedCouncilorIcon.sprite = org.factionOrbit.factionIcon64;
			}
			int num = 0;
			foreach (TIMissionTemplate timissionTemplate in org.missionsGranted)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(timissionTemplate.missionIconImagePath_Off, this.missionImages[num++]);
			}
			for (int i = 0; i < 8; i++)
			{
				this.missionImages[i].enabled = i < num;
			}
			this.orgDetailObject.SetActive(true);
		}

		// Token: 0x06005307 RID: 21255 RVA: 0x0025200C File Offset: 0x0025020C
		public void SetListItem(TIProjectTemplate project)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(project.IconResource, this.targetIcon);
			this.targetText.SetText(project.displayName);
			this.targetTooltip.SetText("BodyText", project.GetFullDescription(GameControl.control.activePlayer, TechBenefitsContext.Prospective, null, false));
			this.orgFlag.enabled = false;
			this.orgTier.text = "";
			this.project = project;
			this.orgListItem = false;
			this.orgDetailObject.SetActive(false);
		}

		// Token: 0x06005308 RID: 21256 RVA: 0x0025209C File Offset: 0x0025029C
		public void SetListItem(TIFactionState faction, ProjectProgress projectProgress)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(projectProgress.projectTemplate.IconResource, this.targetIcon);
			this.targetTooltip.SetText("BodyText", projectProgress.projectTemplate.GetFullDescription(GameControl.control.activePlayer, TechBenefitsContext.Prospective, null, false));
			this.project = projectProgress.projectTemplate;
			float accumulatedResearch = projectProgress.accumulatedResearch;
			float researchCost = this.project.GetResearchCost(faction);
			this.targetText.SetText(Loc.T("UI.Science.SelectProjectListText", new object[]
			{
				this.project.displayName,
				accumulatedResearch.ToString("N0"),
				researchCost.ToString("N0"),
				TemplateManager.global.researchInlineSpritePath
			}));
			this.orgFlag.enabled = false;
			this.orgTier.text = "";
			this.orgListItem = false;
			this.orgDetailObject.SetActive(false);
		}

		// Token: 0x06005309 RID: 21257 RVA: 0x0025218F File Offset: 0x0025038F
		public void OnClicked()
		{
			if (this.orgListItem)
			{
				this.controller.MissionTargetSelected(this.org);
				return;
			}
			this.controller.MissionTargetSelected(this.project);
		}

		// Token: 0x040038BD RID: 14525
		public Image targetIcon;

		// Token: 0x040038BE RID: 14526
		public Image orgFlag;

		// Token: 0x040038BF RID: 14527
		public TMP_Text orgTier;

		// Token: 0x040038C0 RID: 14528
		public TooltipTrigger targetTooltip;

		// Token: 0x040038C1 RID: 14529
		public TMP_Text targetText;

		// Token: 0x040038C2 RID: 14530
		private NotificationScreenController controller;

		// Token: 0x040038C3 RID: 14531
		private TIProjectTemplate project;

		// Token: 0x040038C4 RID: 14532
		private TIOrgState org;

		// Token: 0x040038C5 RID: 14533
		private bool orgListItem;

		// Token: 0x040038C6 RID: 14534
		public GameObject orgDetailObject;

		// Token: 0x040038C7 RID: 14535
		public Image orgNationFlag;

		// Token: 0x040038C8 RID: 14536
		public Image assignedCouncilorIcon;

		// Token: 0x040038C9 RID: 14537
		public TMP_Text summaryDescription;

		// Token: 0x040038CA RID: 14538
		public List<Image> missionImages;
	}
}
