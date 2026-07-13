using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000800 RID: 2048
	public class SkirmishAddShipListButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x060049FD RID: 18941 RVA: 0x001EF5A6 File Offset: 0x001ED7A6
		public void OnPointerClick(PointerEventData pointerEventData)
		{
			if (pointerEventData.button == PointerEventData.InputButton.Left)
			{
				this.listItemController.SetAddShipButtonDropdownTooltipDelegates();
			}
		}

		// Token: 0x04002AE8 RID: 10984
		public SkirmishShipListItemController listItemController;
	}
}
