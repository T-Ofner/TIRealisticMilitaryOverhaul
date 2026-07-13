using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008EA RID: 2282
	public class UIDropdownFeedback : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
	{
		// Token: 0x06005775 RID: 22389 RVA: 0x0028099F File Offset: 0x0027EB9F
		private void Awake()
		{
			this.attachedDropDown = base.GetComponent<TMP_Dropdown>();
		}

		// Token: 0x06005776 RID: 22390 RVA: 0x002809B0 File Offset: 0x0027EBB0
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.attachedDropDown != null && this.attachedDropDown.enabled && this.attachedDropDown.interactable)
			{
				switch (this.hoverSoundVariant)
				{
				case UIDropdownFeedback.HoverSoundVariant.HoverButton:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverButton", false, false);
					return;
				case UIDropdownFeedback.HoverSoundVariant.HoverButtonList:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverListButton", false, false);
					return;
				case UIDropdownFeedback.HoverSoundVariant.HoverNonButton:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverNonButton", false, false);
					return;
				default:
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverButton", false, false);
					break;
				}
			}
		}

		// Token: 0x04003EE3 RID: 16099
		private TMP_Dropdown attachedDropDown;

		// Token: 0x04003EE4 RID: 16100
		public UIDropdownFeedback.HoverSoundVariant hoverSoundVariant;

		// Token: 0x020011CA RID: 4554
		public enum HoverSoundVariant
		{
			// Token: 0x04006778 RID: 26488
			HoverButton,
			// Token: 0x04006779 RID: 26489
			HoverButtonList,
			// Token: 0x0400677A RID: 26490
			HoverNonButton
		}
	}
}
