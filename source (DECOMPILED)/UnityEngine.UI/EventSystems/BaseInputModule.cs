using System;
using System.Collections.Generic;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000068 RID: 104
	[RequireComponent(typeof(EventSystem))]
	public abstract class BaseInputModule : UIBehaviour
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00018480 File Offset: 0x00016680
		public BaseInput input
		{
			get
			{
				if (this.m_InputOverride != null)
				{
					return this.m_InputOverride;
				}
				if (this.m_DefaultInput == null)
				{
					foreach (BaseInput baseInput in base.GetComponents<BaseInput>())
					{
						if (baseInput != null && baseInput.GetType() == typeof(BaseInput))
						{
							this.m_DefaultInput = baseInput;
							break;
						}
					}
					if (this.m_DefaultInput == null)
					{
						this.m_DefaultInput = base.gameObject.AddComponent<BaseInput>();
					}
				}
				return this.m_DefaultInput;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00018517 File Offset: 0x00016717
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0001851F File Offset: 0x0001671F
		public BaseInput inputOverride
		{
			get
			{
				return this.m_InputOverride;
			}
			set
			{
				this.m_InputOverride = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00018528 File Offset: 0x00016728
		protected EventSystem eventSystem
		{
			get
			{
				return this.m_EventSystem;
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00018530 File Offset: 0x00016730
		protected override void OnEnable()
		{
			base.OnEnable();
			this.m_EventSystem = base.GetComponent<EventSystem>();
			this.m_EventSystem.UpdateModules();
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001854F File Offset: 0x0001674F
		protected override void OnDisable()
		{
			this.m_EventSystem.UpdateModules();
			base.OnDisable();
		}

		// Token: 0x060005C4 RID: 1476
		public abstract void Process();

		// Token: 0x060005C5 RID: 1477 RVA: 0x00018564 File Offset: 0x00016764
		protected static RaycastResult FindFirstRaycast(List<RaycastResult> candidates)
		{
			int count = candidates.Count;
			for (int i = 0; i < count; i++)
			{
				if (!(candidates[i].gameObject == null))
				{
					return candidates[i];
				}
			}
			return default(RaycastResult);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x000185AC File Offset: 0x000167AC
		protected static MoveDirection DetermineMoveDirection(float x, float y)
		{
			return BaseInputModule.DetermineMoveDirection(x, y, 0.6f);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000185BC File Offset: 0x000167BC
		protected static MoveDirection DetermineMoveDirection(float x, float y, float deadZone)
		{
			if (new Vector2(x, y).sqrMagnitude < deadZone * deadZone)
			{
				return MoveDirection.None;
			}
			if (Mathf.Abs(x) > Mathf.Abs(y))
			{
				if (x <= 0f)
				{
					return MoveDirection.Left;
				}
				return MoveDirection.Right;
			}
			else
			{
				if (y <= 0f)
				{
					return MoveDirection.Down;
				}
				return MoveDirection.Up;
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00018604 File Offset: 0x00016804
		protected static GameObject FindCommonRoot(GameObject g1, GameObject g2)
		{
			if (g1 == null || g2 == null)
			{
				return null;
			}
			Transform transform = g1.transform;
			while (transform != null)
			{
				Transform transform2 = g2.transform;
				while (transform2 != null)
				{
					if (transform == transform2)
					{
						return transform.gameObject;
					}
					transform2 = transform2.parent;
				}
				transform = transform.parent;
			}
			return null;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00018668 File Offset: 0x00016868
		protected void HandlePointerExitAndEnter(PointerEventData currentPointerData, GameObject newEnterTarget)
		{
			if (newEnterTarget == null || currentPointerData.pointerEnter == null)
			{
				int count = currentPointerData.hovered.Count;
				for (int i = 0; i < count; i++)
				{
					ExecuteEvents.Execute<IPointerExitHandler>(currentPointerData.hovered[i], currentPointerData, ExecuteEvents.pointerExitHandler);
				}
				currentPointerData.hovered.Clear();
				if (newEnterTarget == null)
				{
					currentPointerData.pointerEnter = null;
					return;
				}
			}
			if (currentPointerData.pointerEnter == newEnterTarget && newEnterTarget)
			{
				return;
			}
			GameObject gameObject = BaseInputModule.FindCommonRoot(currentPointerData.pointerEnter, newEnterTarget);
			if (currentPointerData.pointerEnter != null)
			{
				Transform transform = currentPointerData.pointerEnter.transform;
				while (transform != null && (!(gameObject != null) || !(gameObject.transform == transform)))
				{
					ExecuteEvents.Execute<IPointerExitHandler>(transform.gameObject, currentPointerData, ExecuteEvents.pointerExitHandler);
					currentPointerData.hovered.Remove(transform.gameObject);
					transform = transform.parent;
				}
			}
			currentPointerData.pointerEnter = newEnterTarget;
			if (newEnterTarget != null)
			{
				Transform transform2 = newEnterTarget.transform;
				while (transform2 != null && transform2.gameObject != gameObject)
				{
					ExecuteEvents.Execute<IPointerEnterHandler>(transform2.gameObject, currentPointerData, ExecuteEvents.pointerEnterHandler);
					currentPointerData.hovered.Add(transform2.gameObject);
					transform2 = transform2.parent;
				}
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000187C4 File Offset: 0x000169C4
		protected virtual AxisEventData GetAxisEventData(float x, float y, float moveDeadZone)
		{
			if (this.m_AxisEventData == null)
			{
				this.m_AxisEventData = new AxisEventData(this.eventSystem);
			}
			this.m_AxisEventData.Reset();
			this.m_AxisEventData.moveVector = new Vector2(x, y);
			this.m_AxisEventData.moveDir = BaseInputModule.DetermineMoveDirection(x, y, moveDeadZone);
			return this.m_AxisEventData;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00018820 File Offset: 0x00016A20
		protected virtual BaseEventData GetBaseEventData()
		{
			if (this.m_BaseEventData == null)
			{
				this.m_BaseEventData = new BaseEventData(this.eventSystem);
			}
			this.m_BaseEventData.Reset();
			return this.m_BaseEventData;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001884C File Offset: 0x00016A4C
		public virtual bool IsPointerOverGameObject(int pointerId)
		{
			return false;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001884F File Offset: 0x00016A4F
		public virtual bool ShouldActivateModule()
		{
			return base.enabled && base.gameObject.activeInHierarchy;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00018866 File Offset: 0x00016A66
		public virtual void DeactivateModule()
		{
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00018868 File Offset: 0x00016A68
		public virtual void ActivateModule()
		{
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001886A File Offset: 0x00016A6A
		public virtual void UpdateModule()
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001886C File Offset: 0x00016A6C
		public virtual bool IsModuleSupported()
		{
			return true;
		}

		// Token: 0x040001F7 RID: 503
		[NonSerialized]
		protected List<RaycastResult> m_RaycastResultCache = new List<RaycastResult>();

		// Token: 0x040001F8 RID: 504
		private AxisEventData m_AxisEventData;

		// Token: 0x040001F9 RID: 505
		private EventSystem m_EventSystem;

		// Token: 0x040001FA RID: 506
		private BaseEventData m_BaseEventData;

		// Token: 0x040001FB RID: 507
		protected BaseInput m_InputOverride;

		// Token: 0x040001FC RID: 508
		private BaseInput m_DefaultInput;
	}
}
