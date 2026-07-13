using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008C4 RID: 2244
	public class MouseHoverZoomLockComponent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x060055E9 RID: 21993 RVA: 0x002734C2 File Offset: 0x002716C2
		public void OnPointerEnter(PointerEventData eventData)
		{
			TIInputManager.blockCombatZoom = true;
		}

		// Token: 0x060055EA RID: 21994 RVA: 0x002734CA File Offset: 0x002716CA
		public void OnPointerExit(PointerEventData eventData)
		{
			TIInputManager.blockCombatZoom = false;
		}
	}
}
