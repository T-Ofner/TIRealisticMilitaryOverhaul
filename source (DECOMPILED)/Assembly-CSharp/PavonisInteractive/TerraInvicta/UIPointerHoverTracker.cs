using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000869 RID: 2153
	public class UIPointerHoverTracker : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x06005086 RID: 20614 RVA: 0x002326A7 File Offset: 0x002308A7
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.IsPointerHovering = true;
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x002326B0 File Offset: 0x002308B0
		public void OnPointerExit(PointerEventData eventData)
		{
			this.IsPointerHovering = false;
		}

		// Token: 0x04003445 RID: 13381
		[HideInInspector]
		public bool IsPointerHovering;
	}
}
