using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000025 RID: 37
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public abstract class LayoutGroup : UIBehaviour, ILayoutElement, ILayoutGroup, ILayoutController
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000E40F File Offset: 0x0000C60F
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000E417 File Offset: 0x0000C617
		public RectOffset padding
		{
			get
			{
				return this.m_Padding;
			}
			set
			{
				this.SetProperty<RectOffset>(ref this.m_Padding, value);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000E426 File Offset: 0x0000C626
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000E42E File Offset: 0x0000C62E
		public TextAnchor childAlignment
		{
			get
			{
				return this.m_ChildAlignment;
			}
			set
			{
				this.SetProperty<TextAnchor>(ref this.m_ChildAlignment, value);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000E43D File Offset: 0x0000C63D
		protected RectTransform rectTransform
		{
			get
			{
				if (this.m_Rect == null)
				{
					this.m_Rect = base.GetComponent<RectTransform>();
				}
				return this.m_Rect;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000E45F File Offset: 0x0000C65F
		protected List<RectTransform> rectChildren
		{
			get
			{
				return this.m_RectChildren;
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000E468 File Offset: 0x0000C668
		public virtual void CalculateLayoutInputHorizontal()
		{
			this.m_RectChildren.Clear();
			List<Component> list = ListPool<Component>.Get();
			for (int i = 0; i < this.rectTransform.childCount; i++)
			{
				RectTransform rectTransform = this.rectTransform.GetChild(i) as RectTransform;
				if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy)
				{
					rectTransform.GetComponents(typeof(ILayoutIgnorer), list);
					if (list.Count == 0)
					{
						this.m_RectChildren.Add(rectTransform);
					}
					else
					{
						for (int j = 0; j < list.Count; j++)
						{
							if (!((ILayoutIgnorer)list[j]).ignoreLayout)
							{
								this.m_RectChildren.Add(rectTransform);
								break;
							}
						}
					}
				}
			}
			ListPool<Component>.Release(list);
			this.m_Tracker.Clear();
		}

		// Token: 0x06000292 RID: 658
		public abstract void CalculateLayoutInputVertical();

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000E534 File Offset: 0x0000C734
		public virtual float minWidth
		{
			get
			{
				return this.GetTotalMinSize(0);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000E53D File Offset: 0x0000C73D
		public virtual float preferredWidth
		{
			get
			{
				return this.GetTotalPreferredSize(0);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000E546 File Offset: 0x0000C746
		public virtual float flexibleWidth
		{
			get
			{
				return this.GetTotalFlexibleSize(0);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000E54F File Offset: 0x0000C74F
		public virtual float minHeight
		{
			get
			{
				return this.GetTotalMinSize(1);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000E558 File Offset: 0x0000C758
		public virtual float preferredHeight
		{
			get
			{
				return this.GetTotalPreferredSize(1);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000E561 File Offset: 0x0000C761
		public virtual float flexibleHeight
		{
			get
			{
				return this.GetTotalFlexibleSize(1);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000E56A File Offset: 0x0000C76A
		public virtual int layoutPriority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600029A RID: 666
		public abstract void SetLayoutHorizontal();

		// Token: 0x0600029B RID: 667
		public abstract void SetLayoutVertical();

		// Token: 0x0600029C RID: 668 RVA: 0x0000E570 File Offset: 0x0000C770
		protected LayoutGroup()
		{
			if (this.m_Padding == null)
			{
				this.m_Padding = new RectOffset();
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000E5CD File Offset: 0x0000C7CD
		protected override void OnEnable()
		{
			base.OnEnable();
			this.SetDirty();
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000E5DB File Offset: 0x0000C7DB
		protected override void OnDisable()
		{
			this.m_Tracker.Clear();
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			base.OnDisable();
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000E5F9 File Offset: 0x0000C7F9
		protected override void OnDidApplyAnimationProperties()
		{
			this.SetDirty();
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000E601 File Offset: 0x0000C801
		protected float GetTotalMinSize(int axis)
		{
			return this.m_TotalMinSize[axis];
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000E60F File Offset: 0x0000C80F
		protected float GetTotalPreferredSize(int axis)
		{
			return this.m_TotalPreferredSize[axis];
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000E61D File Offset: 0x0000C81D
		protected float GetTotalFlexibleSize(int axis)
		{
			return this.m_TotalFlexibleSize[axis];
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000E62C File Offset: 0x0000C82C
		protected float GetStartOffset(int axis, float requiredSpaceWithoutPadding)
		{
			float num = requiredSpaceWithoutPadding + (float)((axis == 0) ? this.padding.horizontal : this.padding.vertical);
			float num2 = this.rectTransform.rect.size[axis] - num;
			float alignmentOnAxis = this.GetAlignmentOnAxis(axis);
			return (float)((axis == 0) ? this.padding.left : this.padding.top) + num2 * alignmentOnAxis;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000E6A0 File Offset: 0x0000C8A0
		protected float GetAlignmentOnAxis(int axis)
		{
			if (axis == 0)
			{
				return (float)(this.childAlignment % TextAnchor.MiddleLeft) * 0.5f;
			}
			return (float)(this.childAlignment / TextAnchor.MiddleLeft) * 0.5f;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000E6C4 File Offset: 0x0000C8C4
		protected void SetLayoutInputForAxis(float totalMin, float totalPreferred, float totalFlexible, int axis)
		{
			this.m_TotalMinSize[axis] = totalMin;
			this.m_TotalPreferredSize[axis] = totalPreferred;
			this.m_TotalFlexibleSize[axis] = totalFlexible;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000E6F0 File Offset: 0x0000C8F0
		protected void SetChildAlongAxis(RectTransform rect, int axis, float pos)
		{
			if (rect == null)
			{
				return;
			}
			this.SetChildAlongAxisWithScale(rect, axis, pos, 1f);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000E70C File Offset: 0x0000C90C
		protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float scaleFactor)
		{
			if (rect == null)
			{
				return;
			}
			this.m_Tracker.Add(this, rect, DrivenTransformProperties.Anchors | ((axis == 0) ? DrivenTransformProperties.AnchoredPositionX : DrivenTransformProperties.AnchoredPositionY));
			rect.anchorMin = Vector2.up;
			rect.anchorMax = Vector2.up;
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition[axis] = ((axis == 0) ? (pos + rect.sizeDelta[axis] * rect.pivot[axis] * scaleFactor) : (-pos - rect.sizeDelta[axis] * (1f - rect.pivot[axis]) * scaleFactor));
			rect.anchoredPosition = anchoredPosition;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000E7BD File Offset: 0x0000C9BD
		protected void SetChildAlongAxis(RectTransform rect, int axis, float pos, float size)
		{
			if (rect == null)
			{
				return;
			}
			this.SetChildAlongAxisWithScale(rect, axis, pos, size, 1f);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000E7DC File Offset: 0x0000C9DC
		protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float size, float scaleFactor)
		{
			if (rect == null)
			{
				return;
			}
			this.m_Tracker.Add(this, rect, DrivenTransformProperties.Anchors | ((axis == 0) ? (DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.SizeDeltaX) : (DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.SizeDeltaY)));
			rect.anchorMin = Vector2.up;
			rect.anchorMax = Vector2.up;
			Vector2 sizeDelta = rect.sizeDelta;
			sizeDelta[axis] = size;
			rect.sizeDelta = sizeDelta;
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition[axis] = ((axis == 0) ? (pos + size * rect.pivot[axis] * scaleFactor) : (-pos - size * (1f - rect.pivot[axis]) * scaleFactor));
			rect.anchoredPosition = anchoredPosition;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000E893 File Offset: 0x0000CA93
		private bool isRootLayoutGroup
		{
			get
			{
				return base.transform.parent == null || base.transform.parent.GetComponent(typeof(ILayoutGroup)) == null;
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000E8CA File Offset: 0x0000CACA
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			if (this.isRootLayoutGroup)
			{
				this.SetDirty();
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
		protected virtual void OnTransformChildrenChanged()
		{
			this.SetDirty();
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000E8E8 File Offset: 0x0000CAE8
		protected void SetProperty<T>(ref T currentValue, T newValue)
		{
			if ((currentValue == null && newValue == null) || (currentValue != null && currentValue.Equals(newValue)))
			{
				return;
			}
			currentValue = newValue;
			this.SetDirty();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000E939 File Offset: 0x0000CB39
		protected void SetDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			if (!CanvasUpdateRegistry.IsRebuildingLayout())
			{
				LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
				return;
			}
			base.StartCoroutine(this.DelayedSetDirty(this.rectTransform));
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000E96A File Offset: 0x0000CB6A
		private IEnumerator DelayedSetDirty(RectTransform rectTransform)
		{
			yield return null;
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			yield break;
		}

		// Token: 0x040000EA RID: 234
		[SerializeField]
		protected RectOffset m_Padding = new RectOffset();

		// Token: 0x040000EB RID: 235
		[SerializeField]
		protected TextAnchor m_ChildAlignment;

		// Token: 0x040000EC RID: 236
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x040000ED RID: 237
		protected DrivenRectTransformTracker m_Tracker;

		// Token: 0x040000EE RID: 238
		private Vector2 m_TotalMinSize = Vector2.zero;

		// Token: 0x040000EF RID: 239
		private Vector2 m_TotalPreferredSize = Vector2.zero;

		// Token: 0x040000F0 RID: 240
		private Vector2 m_TotalFlexibleSize = Vector2.zero;

		// Token: 0x040000F1 RID: 241
		[NonSerialized]
		private List<RectTransform> m_RectChildren = new List<RectTransform>();
	}
}
