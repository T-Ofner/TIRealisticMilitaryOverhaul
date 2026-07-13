using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x0200091B RID: 2331
	public static class DragManager
	{
		// Token: 0x060058F7 RID: 22775 RVA: 0x0028C182 File Offset: 0x0028A382
		public static void ResetCurrentItem()
		{
			if (DragManager.currentItem != null)
			{
				DragManager.currentItem.Reset();
				DragManager.currentItem = null;
			}
			DragManager.canDropCurrentItem = false;
			DragManager.currentDragItemType = DragItemType.NONE;
		}

		// Token: 0x060058F8 RID: 22776 RVA: 0x0028C1AD File Offset: 0x0028A3AD
		public static void DestroyCurrentItem()
		{
			if (DragManager.currentItem != null)
			{
				global::UnityEngine.Object.Destroy(DragManager.currentItem.gameObject, 1f);
				DragManager.currentItem = null;
			}
			DragManager.canDropCurrentItem = false;
			DragManager.currentDragItemType = DragItemType.NONE;
		}

		// Token: 0x04004009 RID: 16393
		public static DragItem currentItem;

		// Token: 0x0400400A RID: 16394
		public static bool canDropCurrentItem;

		// Token: 0x0400400B RID: 16395
		public static DragItemType currentDragItemType;
	}
}
