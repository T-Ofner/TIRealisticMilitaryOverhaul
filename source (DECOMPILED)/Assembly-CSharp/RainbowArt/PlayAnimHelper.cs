using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RainbowArt
{
	// Token: 0x02000542 RID: 1346
	public class PlayAnimHelper : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x06002284 RID: 8836 RVA: 0x000B31DA File Offset: 0x000B13DA
		private void Start()
		{
			this.mAnimator = base.GetComponent<Animator>();
			if (this.triggerAnimType == TriggerAnimType.Auto)
			{
				this.mAnimator.ResetTrigger("Stop");
				this.mAnimator.Play("Start");
			}
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000B3214 File Offset: 0x000B1414
		public void OnPointerClick(PointerEventData eventData)
		{
			if (this.triggerAnimType == TriggerAnimType.Click)
			{
				if (!this.mAnimStarted)
				{
					this.mAnimStarted = true;
					this.mAnimator.ResetTrigger("Stop");
					this.mAnimator.Play("Start");
					return;
				}
				this.mAnimStarted = false;
				this.mAnimator.SetTrigger("Stop");
			}
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000B3271 File Offset: 0x000B1471
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.triggerAnimType == TriggerAnimType.Hover)
			{
				this.mAnimator.ResetTrigger("Stop");
				this.mAnimator.Play("Start");
			}
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x000B329B File Offset: 0x000B149B
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.triggerAnimType == TriggerAnimType.Hover)
			{
				this.mAnimator.SetTrigger("Stop");
			}
		}

		// Token: 0x040019E4 RID: 6628
		public TriggerAnimType triggerAnimType;

		// Token: 0x040019E5 RID: 6629
		private Animator mAnimator;

		// Token: 0x040019E6 RID: 6630
		private bool mAnimStarted;
	}
}
