using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008E2 RID: 2274
	public class RightClickHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x06005741 RID: 22337 RVA: 0x0027FE08 File Offset: 0x0027E008
		public void Awake()
		{
			this.associatedButton = base.gameObject.GetComponent<Button>();
		}

		// Token: 0x06005742 RID: 22338 RVA: 0x0027FE1C File Offset: 0x0027E01C
		public void OnPointerClick(PointerEventData eventData)
		{
			if (this.associatedButton == null || this.associatedButton.IsInteractable())
			{
				if (eventData.button == PointerEventData.InputButton.Right)
				{
					this.rightClick.Invoke();
					return;
				}
				if (eventData.button == PointerEventData.InputButton.Left)
				{
					this.leftClick.Invoke();
					return;
				}
				if (eventData.button == PointerEventData.InputButton.Middle)
				{
					this.middleClick.Invoke();
				}
			}
		}

		// Token: 0x06005743 RID: 22339 RVA: 0x0027FE81 File Offset: 0x0027E081
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.associatedButton == null || this.associatedButton.IsInteractable())
			{
				this.pointerEnter.Invoke();
			}
		}

		// Token: 0x06005744 RID: 22340 RVA: 0x0027FEA9 File Offset: 0x0027E0A9
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.associatedButton == null || this.associatedButton.IsInteractable())
			{
				this.pointerExit.Invoke();
			}
		}

		// Token: 0x04003EC0 RID: 16064
		public UnityEvent leftClick;

		// Token: 0x04003EC1 RID: 16065
		public UnityEvent middleClick;

		// Token: 0x04003EC2 RID: 16066
		public UnityEvent rightClick;

		// Token: 0x04003EC3 RID: 16067
		public UnityEvent pointerEnter;

		// Token: 0x04003EC4 RID: 16068
		public UnityEvent pointerExit;

		// Token: 0x04003EC5 RID: 16069
		private Button associatedButton;
	}
}
