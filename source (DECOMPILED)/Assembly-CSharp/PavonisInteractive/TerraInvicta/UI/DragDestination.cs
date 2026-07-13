using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x02000918 RID: 2328
	public class DragDestination : MonoBehaviour, IDropHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x060058E8 RID: 22760 RVA: 0x0028BDBE File Offset: 0x00289FBE
		public virtual void SetControllerBase(CanvasControllerBase canvasControllerBase)
		{
		}

		// Token: 0x060058E9 RID: 22761 RVA: 0x0028BDC0 File Offset: 0x00289FC0
		public virtual void OnDrop(PointerEventData eventData)
		{
			if (base.gameObject.activeInHierarchy && DragManager.canDropCurrentItem)
			{
				DragManager.currentItem.Drop(this.dragTarget ? this.dragTarget : base.transform);
			}
		}

		// Token: 0x060058EA RID: 22762 RVA: 0x0028BDFB File Offset: 0x00289FFB
		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			if (base.gameObject.activeInHierarchy && DragManager.currentItem != null && this.CanDropItemHere())
			{
				DragManager.canDropCurrentItem = true;
			}
		}

		// Token: 0x060058EB RID: 22763 RVA: 0x0028BE25 File Offset: 0x0028A025
		public virtual void OnPointerExit(PointerEventData eventData)
		{
			if (base.gameObject.activeInHierarchy && DragManager.currentItem != null && this.CanDropItemHere())
			{
				DragManager.canDropCurrentItem = false;
			}
		}

		// Token: 0x060058EC RID: 22764 RVA: 0x0028BE4F File Offset: 0x0028A04F
		protected virtual bool CanDropItemHere()
		{
			return base.gameObject.activeSelf && DragManager.currentDragItemType == this.dragItemType;
		}

		// Token: 0x04003FF9 RID: 16377
		[SerializeField]
		protected DragItemType dragItemType;

		// Token: 0x04003FFA RID: 16378
		[SerializeField]
		protected Transform dragTarget;
	}
}
