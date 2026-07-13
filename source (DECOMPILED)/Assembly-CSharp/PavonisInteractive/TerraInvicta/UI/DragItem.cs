using System;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x0200091A RID: 2330
	public class DragItem : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x060058EE RID: 22766 RVA: 0x0028BE75 File Offset: 0x0028A075
		protected bool singular
		{
			get
			{
				return this.dragItemType == DragItemType.ORG;
			}
		}

		// Token: 0x060058EF RID: 22767 RVA: 0x0028BE80 File Offset: 0x0028A080
		protected virtual void Awake()
		{
			this.canvasGroup = base.GetComponent<CanvasGroup>();
			base.gameObject.name = base.gameObject.name.Replace("(Clone)", "");
			if (this.canvasGroup != null)
			{
				this.canvasGroup.interactable = true;
				this.canvasGroup.blocksRaycasts = true;
			}
		}

		// Token: 0x060058F0 RID: 22768 RVA: 0x0028BEE4 File Offset: 0x0028A0E4
		public virtual void Drop(Transform parent)
		{
			base.transform.parent = (parent ? parent : this.startParent);
		}

		// Token: 0x060058F1 RID: 22769 RVA: 0x0028BF04 File Offset: 0x0028A104
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			if (!this.draggable)
			{
				return;
			}
			if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
			{
				return;
			}
			World.Active.GetExistingManager<GameTimeManager>().Pause();
			if (this.parentWhileDragging == null)
			{
				this.parentWhileDragging = base.GetComponentInParent<Canvas>().transform;
			}
			this.dragging = true;
			DragManager.currentItem = this;
			DragManager.currentDragItemType = this.dragItemType;
			this.startParent = base.transform.parent;
			this.listManager = this.startParent.GetComponent<ListManagerBase>();
			bool flag = false;
			if (this.startParent.childCount == 1 && this.singular && this.listManager != null)
			{
				flag = true;
				global::UnityEngine.Object.Instantiate<GameObject>(base.gameObject, this.startParent);
			}
			this.startSiblingIndex = base.transform.GetSiblingIndex();
			base.transform.SetParent(this.parentWhileDragging, false);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 0f);
			base.transform.localScale = Vector3.one;
			this.canvasGroup.blocksRaycasts = false;
			if (flag)
			{
				this.listManager.SetListSize<GameObject>(1, false, false);
				this.startParent.GetChild(0).gameObject.SetActive(false);
			}
		}

		// Token: 0x060058F2 RID: 22770 RVA: 0x0028C069 File Offset: 0x0028A269
		public virtual void OnDrag(PointerEventData eventData)
		{
			if (this.dragging)
			{
				base.transform.position = eventData.position;
				if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
				{
					this.EndDragCleanup();
				}
			}
		}

		// Token: 0x060058F3 RID: 22771 RVA: 0x0028C09F File Offset: 0x0028A29F
		public virtual void OnEndDrag(PointerEventData eventData)
		{
			this.EndDragCleanup();
		}

		// Token: 0x060058F4 RID: 22772 RVA: 0x0028C0A7 File Offset: 0x0028A2A7
		public void EndDragCleanup()
		{
			DragManager.canDropCurrentItem = false;
			if (base.gameObject.activeInHierarchy)
			{
				this.Reset();
			}
			this.dragging = false;
		}

		// Token: 0x060058F5 RID: 22773 RVA: 0x0028C0CC File Offset: 0x0028A2CC
		public void Reset()
		{
			if (this.startParent)
			{
				base.transform.SetParent(this.startParent, false);
				base.transform.localScale = Vector3.one;
				base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 0f);
				base.transform.SetSiblingIndex(this.startSiblingIndex);
			}
			base.gameObject.SetActive(true);
			DragManager.currentItem = null;
			this.canvasGroup.blocksRaycasts = true;
			this.startParent = null;
		}

		// Token: 0x04004000 RID: 16384
		[SerializeField]
		protected DragItemType dragItemType;

		// Token: 0x04004001 RID: 16385
		protected Transform parentWhileDragging;

		// Token: 0x04004002 RID: 16386
		protected CanvasGroup canvasGroup;

		// Token: 0x04004003 RID: 16387
		protected Transform startParent;

		// Token: 0x04004004 RID: 16388
		protected int startSiblingIndex;

		// Token: 0x04004005 RID: 16389
		protected ListManagerBase listManager;

		// Token: 0x04004006 RID: 16390
		protected bool pausingClock;

		// Token: 0x04004007 RID: 16391
		protected bool dragging;

		// Token: 0x04004008 RID: 16392
		[HideInInspector]
		public bool draggable = true;
	}
}
