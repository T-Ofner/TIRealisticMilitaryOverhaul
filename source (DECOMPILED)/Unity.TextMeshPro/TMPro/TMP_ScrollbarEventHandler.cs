using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro
{
	// Token: 0x02000043 RID: 67
	public class TMP_ScrollbarEventHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, ISelectHandler, IDeselectHandler
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00011AAB File Offset: 0x0000FCAB
		public void OnPointerClick(PointerEventData eventData)
		{
			Debug.Log("Scrollbar click...");
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00011AB7 File Offset: 0x0000FCB7
		public void OnSelect(BaseEventData eventData)
		{
			Debug.Log("Scrollbar selected");
			this.isSelected = true;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00011ACA File Offset: 0x0000FCCA
		public void OnDeselect(BaseEventData eventData)
		{
			Debug.Log("Scrollbar De-Selected");
			this.isSelected = false;
		}

		// Token: 0x04000289 RID: 649
		public bool isSelected;
	}
}
