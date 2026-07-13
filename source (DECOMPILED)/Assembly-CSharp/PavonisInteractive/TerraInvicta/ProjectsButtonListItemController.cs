using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008BB RID: 2235
	public class ProjectsButtonListItemController : MonoBehaviour
	{
		// Token: 0x0600552E RID: 21806 RVA: 0x0026A786 File Offset: 0x00268986
		public void Init(ResearchScreenController controller)
		{
			this.controller = controller;
			this.obsoleteTooltip.SetText("BodyText", Loc.T("UI.Science.ObsoleteTooltip"));
			this.favoriteTooltip.SetText("BodyText", Loc.T("UI.Science.FavoriteTooltip"));
		}

		// Token: 0x0600552F RID: 21807 RVA: 0x0026A7C4 File Offset: 0x002689C4
		public void UpdateListItem(TIProjectTemplate template, TIFactionState faction)
		{
			float projectProgressValueByTemplate = faction.GetProjectProgressValueByTemplate(template);
			this.SelectProjectButtonText.SetText(Loc.T("UI.Science.SelectProjectListText", new object[]
			{
				template.displayName,
				projectProgressValueByTemplate.ToString("N0"),
				template.GetResearchCost(faction).ToString("N0"),
				TemplateManager.global.researchInlineSpritePath
			}));
			GameControl.assetLoader.LoadAssetForImageAssignment(template.GetCategoryIconPath(), this.SelectProjectButtonImage);
			this.heldDataName = template.dataName;
			this.projectTemplate = template;
			this.obsoleteToggle.gameObject.SetActive(template.FulfillsObjective(faction, true) == null);
			this.categorySortWeight = (float)(this.projectTemplate.techCategory * (TechCategory)1000);
			this.categorySortWeight -= this.projectTemplate.GetResearchCost(this.controller.activePlayer) / 1000f;
		}

		// Token: 0x06005530 RID: 21808 RVA: 0x0026A8B8 File Offset: 0x00268AB8
		public void UpdateToggles(TIProjectTemplate template, TIFactionState faction)
		{
			if (faction.hiddenProjects.Contains(template.dataName))
			{
				this.obsoleteToggle.SetIsOnWithoutNotify(true);
				this.obsoleteIcon.sprite = this.obsolete_on;
			}
			else
			{
				this.obsoleteToggle.SetIsOnWithoutNotify(false);
				this.obsoleteIcon.sprite = this.obsolete_off;
			}
			if (faction.favoredProjects.Contains(template.dataName))
			{
				this.favoriteToggle.SetIsOnWithoutNotify(true);
				this.favoriteIcon.sprite = this.favorite_on;
				return;
			}
			this.favoriteToggle.SetIsOnWithoutNotify(false);
			this.favoriteIcon.sprite = this.favorite_off;
		}

		// Token: 0x06005531 RID: 21809 RVA: 0x0026A962 File Offset: 0x00268B62
		public void OnLineClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
			this.controller.SetSelectedProjectEntry(this.heldDataName);
		}

		// Token: 0x06005532 RID: 21810 RVA: 0x0026A984 File Offset: 0x00268B84
		public void OnObsoleteToggle()
		{
			if (this.obsoleteToggle.isOn)
			{
				this.obsoleteIcon.sprite = this.obsolete_on;
			}
			else
			{
				this.obsoleteIcon.sprite = this.obsolete_off;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.OnProjectObsoleteToggle(this.obsoleteToggle.isOn, this.heldDataName);
		}

		// Token: 0x06005533 RID: 21811 RVA: 0x0026A9EC File Offset: 0x00268BEC
		public void OnFavoriteToggle()
		{
			if (this.favoriteToggle.isOn)
			{
				this.favoriteIcon.sprite = this.favorite_on;
			}
			else
			{
				this.favoriteIcon.sprite = this.favorite_off;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.OnProjectFavoriteToggle(this.favoriteToggle.isOn, this.heldDataName);
		}

		// Token: 0x06005534 RID: 21812 RVA: 0x0026AA52 File Offset: 0x00268C52
		public void SetSelected(bool selected)
		{
			this.backgroundImage.sprite = (selected ? this.selectedBackground : this.defaultBackground);
		}

		// Token: 0x04003B8C RID: 15244
		private ResearchScreenController controller;

		// Token: 0x04003B8D RID: 15245
		public Button SelectProjectButton;

		// Token: 0x04003B8E RID: 15246
		public Image SelectProjectButtonImage;

		// Token: 0x04003B8F RID: 15247
		public TMP_Text SelectProjectButtonText;

		// Token: 0x04003B90 RID: 15248
		public TIProjectTemplate projectTemplate;

		// Token: 0x04003B91 RID: 15249
		public float categorySortWeight;

		// Token: 0x04003B92 RID: 15250
		public Toggle obsoleteToggle;

		// Token: 0x04003B93 RID: 15251
		public Toggle favoriteToggle;

		// Token: 0x04003B94 RID: 15252
		public Image obsoleteIcon;

		// Token: 0x04003B95 RID: 15253
		public Image favoriteIcon;

		// Token: 0x04003B96 RID: 15254
		[Header("Tooltips")]
		public TooltipTrigger obsoleteTooltip;

		// Token: 0x04003B97 RID: 15255
		public TooltipTrigger favoriteTooltip;

		// Token: 0x04003B98 RID: 15256
		[Header("Sprites")]
		public Sprite favorite_on;

		// Token: 0x04003B99 RID: 15257
		public Sprite favorite_off;

		// Token: 0x04003B9A RID: 15258
		public Sprite obsolete_on;

		// Token: 0x04003B9B RID: 15259
		public Sprite obsolete_off;

		// Token: 0x04003B9C RID: 15260
		[Header("Selection")]
		public Image backgroundImage;

		// Token: 0x04003B9D RID: 15261
		public Sprite defaultBackground;

		// Token: 0x04003B9E RID: 15262
		public Sprite selectedBackground;

		// Token: 0x04003B9F RID: 15263
		[HideInInspector]
		public string heldDataName;
	}
}
