using System;
using PavonisInteractive.TerraInvicta.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F0 RID: 2288
	public class UIToggleFeedback : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
	{
		// Token: 0x06005780 RID: 22400 RVA: 0x00280BF1 File Offset: 0x0027EDF1
		private void Awake()
		{
			this.attachedToggle = base.GetComponent<Toggle>();
		}

		// Token: 0x06005781 RID: 22401 RVA: 0x00280C00 File Offset: 0x0027EE00
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.attachedToggle != null && this.attachedToggle.enabled && this.attachedToggle.interactable)
			{
				switch (this.hoverSoundVariant)
				{
				case UIToggleFeedback.ButtonSoundVariant.HoverButton:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverButton", false, false);
					return;
				case UIToggleFeedback.ButtonSoundVariant.HoverButtonList:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverListButton", false, false);
					return;
				case UIToggleFeedback.ButtonSoundVariant.HoverNonButton:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverNonButton", false, false);
					return;
				default:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverButton", false, false);
					break;
				}
			}
		}

		// Token: 0x04003EE8 RID: 16104
		private Toggle attachedToggle;

		// Token: 0x04003EE9 RID: 16105
		public UIToggleFeedback.ButtonSoundVariant hoverSoundVariant;

		// Token: 0x020011CC RID: 4556
		public enum ButtonSoundVariant
		{
			// Token: 0x04006781 RID: 26497
			HoverButton,
			// Token: 0x04006782 RID: 26498
			HoverButtonList,
			// Token: 0x04006783 RID: 26499
			HoverNonButton
		}
	}
}
