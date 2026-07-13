using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000064 RID: 100
	[AddComponentMenu("Event/Event Trigger")]
	public class EventTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IScrollHandler, IUpdateSelectedHandler, ISelectHandler, IDeselectHandler, IMoveHandler, ISubmitHandler, ICancelHandler
	{
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00017D4C File Offset: 0x00015F4C
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00017D54 File Offset: 0x00015F54
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Please use triggers instead (UnityUpgradable) -> triggers", true)]
		public List<EventTrigger.Entry> delegates
		{
			get
			{
				return this.triggers;
			}
			set
			{
				this.triggers = value;
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00017D5D File Offset: 0x00015F5D
		protected EventTrigger()
		{
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00017D65 File Offset: 0x00015F65
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x00017D80 File Offset: 0x00015F80
		public List<EventTrigger.Entry> triggers
		{
			get
			{
				if (this.m_Delegates == null)
				{
					this.m_Delegates = new List<EventTrigger.Entry>();
				}
				return this.m_Delegates;
			}
			set
			{
				this.m_Delegates = value;
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00017D8C File Offset: 0x00015F8C
		private void Execute(EventTriggerType id, BaseEventData eventData)
		{
			int count = this.triggers.Count;
			int i = 0;
			int count2 = this.triggers.Count;
			while (i < count2)
			{
				EventTrigger.Entry entry = this.triggers[i];
				if (entry.eventID == id && entry.callback != null)
				{
					entry.callback.Invoke(eventData);
				}
				i++;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00017DE7 File Offset: 0x00015FE7
		public virtual void OnPointerEnter(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerEnter, eventData);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00017DF1 File Offset: 0x00015FF1
		public virtual void OnPointerExit(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerExit, eventData);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00017DFB File Offset: 0x00015FFB
		public virtual void OnDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Drag, eventData);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00017E05 File Offset: 0x00016005
		public virtual void OnDrop(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Drop, eventData);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00017E0F File Offset: 0x0001600F
		public virtual void OnPointerDown(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerDown, eventData);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00017E19 File Offset: 0x00016019
		public virtual void OnPointerUp(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerUp, eventData);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00017E23 File Offset: 0x00016023
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.PointerClick, eventData);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00017E2D File Offset: 0x0001602D
		public virtual void OnSelect(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Select, eventData);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00017E38 File Offset: 0x00016038
		public virtual void OnDeselect(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Deselect, eventData);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00017E43 File Offset: 0x00016043
		public virtual void OnScroll(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.Scroll, eventData);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00017E4D File Offset: 0x0001604D
		public virtual void OnMove(AxisEventData eventData)
		{
			this.Execute(EventTriggerType.Move, eventData);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00017E58 File Offset: 0x00016058
		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.UpdateSelected, eventData);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00017E62 File Offset: 0x00016062
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.InitializePotentialDrag, eventData);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00017E6D File Offset: 0x0001606D
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.BeginDrag, eventData);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00017E78 File Offset: 0x00016078
		public virtual void OnEndDrag(PointerEventData eventData)
		{
			this.Execute(EventTriggerType.EndDrag, eventData);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00017E83 File Offset: 0x00016083
		public virtual void OnSubmit(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Submit, eventData);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00017E8E File Offset: 0x0001608E
		public virtual void OnCancel(BaseEventData eventData)
		{
			this.Execute(EventTriggerType.Cancel, eventData);
		}

		// Token: 0x040001D1 RID: 465
		[FormerlySerializedAs("delegates")]
		[SerializeField]
		private List<EventTrigger.Entry> m_Delegates;

		// Token: 0x020000BB RID: 187
		[Serializable]
		public class TriggerEvent : UnityEvent<BaseEventData>
		{
		}

		// Token: 0x020000BC RID: 188
		[Serializable]
		public class Entry
		{
			// Token: 0x0400031C RID: 796
			public EventTriggerType eventID = EventTriggerType.PointerClick;

			// Token: 0x0400031D RID: 797
			public EventTrigger.TriggerEvent callback = new EventTrigger.TriggerEvent();
		}
	}
}
