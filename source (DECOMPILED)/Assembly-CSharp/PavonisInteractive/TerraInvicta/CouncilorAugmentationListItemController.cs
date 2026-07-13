using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200082A RID: 2090
	public class CouncilorAugmentationListItemController : MonoBehaviour
	{
		// Token: 0x06004B95 RID: 19349 RVA: 0x001FB18D File Offset: 0x001F938D
		public void Init(CouncilGridController controller, TICouncilorState councilor, CouncilorAugmentationOption option)
		{
			this.controller = controller;
			this.option = option;
			this.councilor = councilor;
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x001FB1A4 File Offset: 0x001F93A4
		public void UpdateListItem()
		{
			string text;
			string text2;
			string text3;
			string text4;
			this.option.SetAugmentationStrings(out text, out text2, out text3, out text4);
			this.augmentationName.SetText(text2);
			this.augmentationDescription.SetText(text);
			this.augmentationCost.SetText(text4);
			this.augmentationDetails.SetText("BodyText", text3);
			this.selectButton.interactable = this.option.CouncilorCanAfford(this.councilor);
		}

		// Token: 0x06004B97 RID: 19351 RVA: 0x001FB215 File Offset: 0x001F9415
		public void OnAugmentButtonPressed()
		{
			this.controller.OnAugmentationSelected(this.option, this);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
		}

		// Token: 0x06004B98 RID: 19352 RVA: 0x001FB235 File Offset: 0x001F9435
		public void SetSelected(bool selected)
		{
			if (selected)
			{
				this.backgroundImage.sprite = this.selectedBackground;
				return;
			}
			this.backgroundImage.sprite = this.defaultBackground;
		}

		// Token: 0x04002CED RID: 11501
		private CouncilorAugmentationOption option;

		// Token: 0x04002CEE RID: 11502
		private TICouncilorState councilor;

		// Token: 0x04002CEF RID: 11503
		private CouncilGridController controller;

		// Token: 0x04002CF0 RID: 11504
		public Button selectButton;

		// Token: 0x04002CF1 RID: 11505
		public TMP_Text augmentationName;

		// Token: 0x04002CF2 RID: 11506
		public TMP_Text augmentationDescription;

		// Token: 0x04002CF3 RID: 11507
		public TMP_Text augmentationCost;

		// Token: 0x04002CF4 RID: 11508
		public TooltipTrigger augmentationDetails;

		// Token: 0x04002CF5 RID: 11509
		public Image backgroundImage;

		// Token: 0x04002CF6 RID: 11510
		public Sprite defaultBackground;

		// Token: 0x04002CF7 RID: 11511
		public Sprite selectedBackground;
	}
}
