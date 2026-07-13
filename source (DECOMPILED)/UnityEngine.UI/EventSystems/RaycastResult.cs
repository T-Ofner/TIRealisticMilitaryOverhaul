using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200006D RID: 109
	public struct RaycastResult
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00019F2C File Offset: 0x0001812C
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x00019F34 File Offset: 0x00018134
		public GameObject gameObject
		{
			get
			{
				return this.m_GameObject;
			}
			set
			{
				this.m_GameObject = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00019F3D File Offset: 0x0001813D
		public bool isValid
		{
			get
			{
				return this.module != null && this.gameObject != null;
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00019F5C File Offset: 0x0001815C
		public void Clear()
		{
			this.gameObject = null;
			this.module = null;
			this.distance = 0f;
			this.index = 0f;
			this.depth = 0;
			this.sortingLayer = 0;
			this.sortingOrder = 0;
			this.worldNormal = Vector3.up;
			this.worldPosition = Vector3.zero;
			this.screenPosition = Vector3.zero;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00019FC8 File Offset: 0x000181C8
		public override string ToString()
		{
			if (!this.isValid)
			{
				return "";
			}
			string[] array = new string[24];
			array[0] = "Name: ";
			int num = 1;
			GameObject gameObject = this.gameObject;
			array[num] = ((gameObject != null) ? gameObject.ToString() : null);
			array[2] = "\nmodule: ";
			int num2 = 3;
			BaseRaycaster baseRaycaster = this.module;
			array[num2] = ((baseRaycaster != null) ? baseRaycaster.ToString() : null);
			array[4] = "\ndistance: ";
			array[5] = this.distance.ToString();
			array[6] = "\nindex: ";
			array[7] = this.index.ToString();
			array[8] = "\ndepth: ";
			array[9] = this.depth.ToString();
			array[10] = "\nworldNormal: ";
			int num3 = 11;
			Vector3 vector = this.worldNormal;
			array[num3] = vector.ToString();
			array[12] = "\nworldPosition: ";
			int num4 = 13;
			vector = this.worldPosition;
			array[num4] = vector.ToString();
			array[14] = "\nscreenPosition: ";
			int num5 = 15;
			Vector2 vector2 = this.screenPosition;
			array[num5] = vector2.ToString();
			array[16] = "\nmodule.sortOrderPriority: ";
			array[17] = this.module.sortOrderPriority.ToString();
			array[18] = "\nmodule.renderOrderPriority: ";
			array[19] = this.module.renderOrderPriority.ToString();
			array[20] = "\nsortingLayer: ";
			array[21] = this.sortingLayer.ToString();
			array[22] = "\nsortingOrder: ";
			array[23] = this.sortingOrder.ToString();
			return string.Concat(array);
		}

		// Token: 0x0400021B RID: 539
		private GameObject m_GameObject;

		// Token: 0x0400021C RID: 540
		public BaseRaycaster module;

		// Token: 0x0400021D RID: 541
		public float distance;

		// Token: 0x0400021E RID: 542
		public float index;

		// Token: 0x0400021F RID: 543
		public int depth;

		// Token: 0x04000220 RID: 544
		public int sortingGroupID;

		// Token: 0x04000221 RID: 545
		public int sortingGroupOrder;

		// Token: 0x04000222 RID: 546
		public int sortingLayer;

		// Token: 0x04000223 RID: 547
		public int sortingOrder;

		// Token: 0x04000224 RID: 548
		public Vector3 worldPosition;

		// Token: 0x04000225 RID: 549
		public Vector3 worldNormal;

		// Token: 0x04000226 RID: 550
		public Vector2 screenPosition;

		// Token: 0x04000227 RID: 551
		public int displayIndex;
	}
}
