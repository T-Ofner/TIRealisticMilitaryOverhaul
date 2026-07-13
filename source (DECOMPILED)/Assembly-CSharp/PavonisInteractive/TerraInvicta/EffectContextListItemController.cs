using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B8 RID: 2232
	internal class EffectContextListItemController : MonoBehaviour
	{
		// Token: 0x06005525 RID: 21797 RVA: 0x0026A524 File Offset: 0x00268724
		public void SetListItem(Context context, ResearchScreenController controller)
		{
			this.effectContext = context;
			this.controller = controller;
			this.selectContextButtonText.SetText(ResearchScreenController.EffectContextToString(this.effectContext));
		}

		// Token: 0x06005526 RID: 21798 RVA: 0x0026A54A File Offset: 0x0026874A
		public void OnContextButtonPressed()
		{
			this.controller.OnEffectContextButtonPressed(this.effectContext);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ListLineSelect", false, false);
		}

		// Token: 0x06005527 RID: 21799 RVA: 0x0026A569 File Offset: 0x00268769
		public void SetSelected(bool selected)
		{
			this.backgroundImage.sprite = (selected ? this.selectedBackground : this.defaultBackground);
		}

		// Token: 0x04003B7C RID: 15228
		private ResearchScreenController controller;

		// Token: 0x04003B7D RID: 15229
		public Button selectContextButton;

		// Token: 0x04003B7E RID: 15230
		public TMP_Text selectContextButtonText;

		// Token: 0x04003B7F RID: 15231
		[HideInInspector]
		public Context effectContext;

		// Token: 0x04003B80 RID: 15232
		public Image backgroundImage;

		// Token: 0x04003B81 RID: 15233
		public Sprite defaultBackground;

		// Token: 0x04003B82 RID: 15234
		public Sprite selectedBackground;
	}
}
