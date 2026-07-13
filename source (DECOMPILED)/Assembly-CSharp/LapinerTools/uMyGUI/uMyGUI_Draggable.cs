using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LapinerTools.uMyGUI
{
	// Token: 0x0200051B RID: 1307
	public class uMyGUI_Draggable : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x000A7915 File Offset: 0x000A5B15
		// (set) Token: 0x06002045 RID: 8261 RVA: 0x000A791D File Offset: 0x000A5B1D
		public bool IsResetRotationWhenDragged
		{
			get
			{
				return this.m_isResetRotationWhenDragged;
			}
			set
			{
				this.m_isResetRotationWhenDragged = value;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x000A7926 File Offset: 0x000A5B26
		// (set) Token: 0x06002047 RID: 8263 RVA: 0x000A792E File Offset: 0x000A5B2E
		public bool IsSnapBackOnEndDrag
		{
			get
			{
				return this.m_isSnapBackOnEndDrag;
			}
			set
			{
				this.m_isSnapBackOnEndDrag = value;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x000A7937 File Offset: 0x000A5B37
		// (set) Token: 0x06002049 RID: 8265 RVA: 0x000A793F File Offset: 0x000A5B3F
		public bool IsTopInHierarchyWhenDragged
		{
			get
			{
				return this.m_isTopInHierarchyWhenDragged;
			}
			set
			{
				this.m_isTopInHierarchyWhenDragged = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600204A RID: 8266 RVA: 0x000A7948 File Offset: 0x000A5B48
		// (set) Token: 0x0600204B RID: 8267 RVA: 0x000A7950 File Offset: 0x000A5B50
		public CanvasGroup DisableBlocksRaycastsOnDrag
		{
			get
			{
				return this.m_disableBlocksRaycastsOnDrag;
			}
			set
			{
				this.m_disableBlocksRaycastsOnDrag = value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600204C RID: 8268 RVA: 0x000A7959 File Offset: 0x000A5B59
		public bool IsDragged
		{
			get
			{
				return this.m_isDragged;
			}
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000A7964 File Offset: 0x000A5B64
		public void OnBeginDrag(PointerEventData p_event)
		{
			this.m_isDragged = true;
			this.m_initialParentTransform = this.m_transform.parent as RectTransform;
			this.m_initialPosition = this.m_transform.position;
			this.m_initialRotation = this.m_transform.rotation;
			Vector3 vector;
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(this.m_canvasTransform, p_event.position, p_event.pressEventCamera, out vector))
			{
				this.m_dragOffset = this.m_transform.position - vector;
			}
			else
			{
				this.m_dragOffset = Vector3.zero;
			}
			if (this.m_isResetRotationWhenDragged)
			{
				this.m_transform.rotation = Quaternion.identity;
			}
			if (this.m_isTopInHierarchyWhenDragged)
			{
				this.m_initialSiblingIndex = this.m_transform.GetSiblingIndex();
				this.m_transform.SetParent(this.m_canvasTransform, true);
				this.m_transform.SetAsLastSibling();
			}
			if (this.m_disableBlocksRaycastsOnDrag != null)
			{
				this.m_disableBlocksRaycastsOnDrag.blocksRaycasts = false;
			}
			if (this.m_onBeginDrag != null)
			{
				this.m_onBeginDrag(this, new uMyGUI_Draggable.DragEvent(p_event));
			}
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000A7A74 File Offset: 0x000A5C74
		public void OnDrag(PointerEventData p_event)
		{
			Vector3 vector;
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(this.m_canvasTransform, p_event.position, p_event.pressEventCamera, out vector))
			{
				this.m_transform.position = vector + this.m_dragOffset;
			}
			if (this.m_onDrag != null)
			{
				this.m_onDrag(this, new uMyGUI_Draggable.DragEvent(p_event));
			}
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000A7AD0 File Offset: 0x000A5CD0
		public void OnEndDrag(PointerEventData p_event)
		{
			if (this.m_isDragged)
			{
				this.m_isDragged = false;
				if (this.m_isSnapBackOnEndDrag)
				{
					this.m_transform.position = this.m_initialPosition;
					this.m_transform.rotation = this.m_initialRotation;
				}
				if (this.m_isTopInHierarchyWhenDragged)
				{
					this.m_transform.SetParent(this.m_initialParentTransform, true);
					this.m_transform.SetSiblingIndex(this.m_initialSiblingIndex);
				}
				if (this.m_disableBlocksRaycastsOnDrag != null)
				{
					this.m_disableBlocksRaycastsOnDrag.blocksRaycasts = true;
				}
				if (this.m_onEndDrag != null)
				{
					this.m_onEndDrag(this, new uMyGUI_Draggable.DragEvent(p_event));
				}
			}
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x000A7B78 File Offset: 0x000A5D78
		private void Start()
		{
			Canvas componentInParent = base.GetComponentInParent<Canvas>();
			if (componentInParent != null)
			{
				this.m_canvasTransform = componentInParent.GetComponent<RectTransform>();
			}
			else
			{
				Debug.LogError("uMyGUI_Draggable: no Canvas component was found in parent!");
				base.enabled = false;
			}
			this.m_transform = base.GetComponent<RectTransform>();
		}

		// Token: 0x040018A9 RID: 6313
		[SerializeField]
		private bool m_isResetRotationWhenDragged;

		// Token: 0x040018AA RID: 6314
		[SerializeField]
		private bool m_isSnapBackOnEndDrag;

		// Token: 0x040018AB RID: 6315
		[SerializeField]
		private bool m_isTopInHierarchyWhenDragged = true;

		// Token: 0x040018AC RID: 6316
		[SerializeField]
		private CanvasGroup m_disableBlocksRaycastsOnDrag;

		// Token: 0x040018AD RID: 6317
		private bool m_isDragged;

		// Token: 0x040018AE RID: 6318
		public EventHandler<uMyGUI_Draggable.DragEvent> m_onBeginDrag;

		// Token: 0x040018AF RID: 6319
		public EventHandler<uMyGUI_Draggable.DragEvent> m_onDrag;

		// Token: 0x040018B0 RID: 6320
		public EventHandler<uMyGUI_Draggable.DragEvent> m_onEndDrag;

		// Token: 0x040018B1 RID: 6321
		private RectTransform m_initialParentTransform;

		// Token: 0x040018B2 RID: 6322
		private RectTransform m_canvasTransform;

		// Token: 0x040018B3 RID: 6323
		private RectTransform m_transform;

		// Token: 0x040018B4 RID: 6324
		private int m_initialSiblingIndex;

		// Token: 0x040018B5 RID: 6325
		private Vector3 m_initialPosition;

		// Token: 0x040018B6 RID: 6326
		private Quaternion m_initialRotation;

		// Token: 0x040018B7 RID: 6327
		private Vector3 m_dragOffset = Vector3.zero;

		// Token: 0x02000C81 RID: 3201
		public class DragEvent : EventArgs
		{
			// Token: 0x06006C97 RID: 27799 RVA: 0x002FEBDA File Offset: 0x002FCDDA
			public DragEvent(PointerEventData p_event)
			{
				this.m_event = p_event;
			}

			// Token: 0x04004E48 RID: 20040
			public readonly PointerEventData m_event;
		}
	}
}
