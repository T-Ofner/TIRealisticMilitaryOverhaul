using System;
using System.Collections.Generic;
using UnityEngine.UI;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000071 RID: 113
	[AddComponentMenu("Event/Physics Raycaster")]
	[RequireComponent(typeof(Camera))]
	public class PhysicsRaycaster : BaseRaycaster
	{
		// Token: 0x0600062E RID: 1582 RVA: 0x0001A573 File Offset: 0x00018773
		protected PhysicsRaycaster()
		{
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001A587 File Offset: 0x00018787
		public override Camera eventCamera
		{
			get
			{
				if (this.m_EventCamera == null)
				{
					this.m_EventCamera = base.GetComponent<Camera>();
				}
				return this.m_EventCamera ?? Camera.main;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0001A5B2 File Offset: 0x000187B2
		public virtual int depth
		{
			get
			{
				if (!(this.eventCamera != null))
				{
					return 16777215;
				}
				return (int)this.eventCamera.depth;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0001A5D4 File Offset: 0x000187D4
		public int finalEventMask
		{
			get
			{
				if (!(this.eventCamera != null))
				{
					return -1;
				}
				return this.eventCamera.cullingMask & this.m_EventMask;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001A5FD File Offset: 0x000187FD
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x0001A605 File Offset: 0x00018805
		public LayerMask eventMask
		{
			get
			{
				return this.m_EventMask;
			}
			set
			{
				this.m_EventMask = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001A60E File Offset: 0x0001880E
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x0001A616 File Offset: 0x00018816
		public int maxRayIntersections
		{
			get
			{
				return this.m_MaxRayIntersections;
			}
			set
			{
				this.m_MaxRayIntersections = value;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001A620 File Offset: 0x00018820
		protected bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane)
		{
			if (this.eventCamera == null)
			{
				return false;
			}
			Vector3 vector = MultipleDisplayUtilities.RelativeMouseAtScaled(eventData.position);
			if (vector != Vector3.zero)
			{
				eventDisplayIndex = (int)vector.z;
				if (eventDisplayIndex != this.eventCamera.targetDisplay)
				{
					return false;
				}
			}
			else
			{
				vector = eventData.position;
			}
			if (!this.eventCamera.pixelRect.Contains(vector))
			{
				return false;
			}
			ray = this.eventCamera.ScreenPointToRay(vector);
			float z = ray.direction.z;
			distanceToClipPlane = (Mathf.Approximately(0f, z) ? float.PositiveInfinity : Mathf.Abs((this.eventCamera.farClipPlane - this.eventCamera.nearClipPlane) / z));
			return true;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001A6E8 File Offset: 0x000188E8
		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
			Ray ray = default(Ray);
			int num = 0;
			float num2 = 0f;
			if (!this.ComputeRayAndDistance(eventData, ref ray, ref num, ref num2))
			{
				return;
			}
			int num3;
			if (this.m_MaxRayIntersections == 0)
			{
				if (ReflectionMethodsCache.Singleton.raycast3DAll == null)
				{
					return;
				}
				this.m_Hits = ReflectionMethodsCache.Singleton.raycast3DAll(ray, num2, this.finalEventMask);
				num3 = this.m_Hits.Length;
			}
			else
			{
				if (ReflectionMethodsCache.Singleton.getRaycastNonAlloc == null)
				{
					return;
				}
				if (this.m_LastMaxRayIntersections != this.m_MaxRayIntersections)
				{
					this.m_Hits = new RaycastHit[this.m_MaxRayIntersections];
					this.m_LastMaxRayIntersections = this.m_MaxRayIntersections;
				}
				num3 = ReflectionMethodsCache.Singleton.getRaycastNonAlloc(ray, this.m_Hits, num2, this.finalEventMask);
			}
			if (num3 != 0)
			{
				if (num3 > 1)
				{
					Array.Sort<RaycastHit>(this.m_Hits, 0, num3, PhysicsRaycaster.RaycastHitComparer.instance);
				}
				int i = 0;
				int num4 = num3;
				while (i < num4)
				{
					RaycastResult raycastResult = new RaycastResult
					{
						gameObject = this.m_Hits[i].collider.gameObject,
						module = this,
						distance = this.m_Hits[i].distance,
						worldPosition = this.m_Hits[i].point,
						worldNormal = this.m_Hits[i].normal,
						screenPosition = eventData.position,
						displayIndex = num,
						index = (float)resultAppendList.Count,
						sortingLayer = 0,
						sortingOrder = 0
					};
					resultAppendList.Add(raycastResult);
					i++;
				}
			}
		}

		// Token: 0x0400022B RID: 555
		protected const int kNoEventMaskSet = -1;

		// Token: 0x0400022C RID: 556
		protected Camera m_EventCamera;

		// Token: 0x0400022D RID: 557
		[SerializeField]
		protected LayerMask m_EventMask = -1;

		// Token: 0x0400022E RID: 558
		[SerializeField]
		protected int m_MaxRayIntersections;

		// Token: 0x0400022F RID: 559
		protected int m_LastMaxRayIntersections;

		// Token: 0x04000230 RID: 560
		private RaycastHit[] m_Hits;

		// Token: 0x020000C3 RID: 195
		private class RaycastHitComparer : IComparer<RaycastHit>
		{
			// Token: 0x060006E3 RID: 1763 RVA: 0x0001B394 File Offset: 0x00019594
			public int Compare(RaycastHit x, RaycastHit y)
			{
				return x.distance.CompareTo(y.distance);
			}

			// Token: 0x04000327 RID: 807
			public static PhysicsRaycaster.RaycastHitComparer instance = new PhysicsRaycaster.RaycastHitComparer();
		}
	}
}
