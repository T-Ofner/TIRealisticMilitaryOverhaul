using System;
using System.Collections.Generic;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200006F RID: 111
	public abstract class BaseRaycaster : UIBehaviour
	{
		// Token: 0x06000620 RID: 1568
		public abstract void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList);

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000621 RID: 1569
		public abstract Camera eventCamera { get; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001A189 File Offset: 0x00018389
		[Obsolete("Please use sortOrderPriority and renderOrderPriority", false)]
		public virtual int priority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0001A18C File Offset: 0x0001838C
		public virtual int sortOrderPriority
		{
			get
			{
				return int.MinValue;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0001A193 File Offset: 0x00018393
		public virtual int renderOrderPriority
		{
			get
			{
				return int.MinValue;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001A19C File Offset: 0x0001839C
		public BaseRaycaster rootRaycaster
		{
			get
			{
				if (this.m_RootRaycaster == null)
				{
					BaseRaycaster[] componentsInParent = base.GetComponentsInParent<BaseRaycaster>();
					if (componentsInParent.Length != 0)
					{
						this.m_RootRaycaster = componentsInParent[componentsInParent.Length - 1];
					}
				}
				return this.m_RootRaycaster;
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001A1D8 File Offset: 0x000183D8
		public override string ToString()
		{
			string[] array = new string[8];
			array[0] = "Name: ";
			int num = 1;
			GameObject gameObject = base.gameObject;
			array[num] = ((gameObject != null) ? gameObject.ToString() : null);
			array[2] = "\neventCamera: ";
			int num2 = 3;
			Camera eventCamera = this.eventCamera;
			array[num2] = ((eventCamera != null) ? eventCamera.ToString() : null);
			array[4] = "\nsortOrderPriority: ";
			array[5] = this.sortOrderPriority.ToString();
			array[6] = "\nrenderOrderPriority: ";
			array[7] = this.renderOrderPriority.ToString();
			return string.Concat(array);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001A25C File Offset: 0x0001845C
		protected override void OnEnable()
		{
			base.OnEnable();
			RaycasterManager.AddRaycaster(this);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001A26A File Offset: 0x0001846A
		protected override void OnDisable()
		{
			RaycasterManager.RemoveRaycasters(this);
			base.OnDisable();
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001A278 File Offset: 0x00018478
		protected override void OnCanvasHierarchyChanged()
		{
			base.OnCanvasHierarchyChanged();
			this.m_RootRaycaster = null;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001A287 File Offset: 0x00018487
		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			this.m_RootRaycaster = null;
		}

		// Token: 0x04000229 RID: 553
		private BaseRaycaster m_RootRaycaster;
	}
}
