using System;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008E9 RID: 2281
	public class UIButtonFeedback : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
	{
		// Token: 0x06005772 RID: 22386 RVA: 0x00280906 File Offset: 0x0027EB06
		private void Awake()
		{
			this.attachedButton = base.GetComponent<Button>();
		}

		// Token: 0x06005773 RID: 22387 RVA: 0x00280914 File Offset: 0x0027EB14
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.attachedButton != null && this.attachedButton.enabled && this.attachedButton.interactable)
			{
				switch (this.buttonSoundVariant)
				{
				case UIButtonFeedback.ButtonSoundVariant.HoverButton:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverButton", false, false);
					return;
				case UIButtonFeedback.ButtonSoundVariant.HoverButtonList:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverListButton", false, false);
					return;
				case UIButtonFeedback.ButtonSoundVariant.HoverNonButton:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverNonButton", false, false);
					return;
				default:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverButton", false, false);
					break;
				}
			}
		}

		// Token: 0x04003EE1 RID: 16097
		private Button attachedButton;

		// Token: 0x04003EE2 RID: 16098
		public UIButtonFeedback.ButtonSoundVariant buttonSoundVariant;

		// Token: 0x020011C9 RID: 4553
		public enum ButtonSoundVariant
		{
			// Token: 0x04006774 RID: 26484
			HoverButton,
			// Token: 0x04006775 RID: 26485
			HoverButtonList,
			// Token: 0x04006776 RID: 26486
			HoverNonButton
		}
	}
}
