using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200001B RID: 27
	[AddComponentMenu("Layout/Content Size Fitter", 141)]
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public class ContentSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000D488 File Offset: 0x0000B688
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000D490 File Offset: 0x0000B690
		public ContentSizeFitter.FitMode horizontalFit
		{
			get
			{
				return this.m_HorizontalFit;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<ContentSizeFitter.FitMode>(ref this.m_HorizontalFit, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000D4A6 File Offset: 0x0000B6A6
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000D4AE File Offset: 0x0000B6AE
		public ContentSizeFitter.FitMode verticalFit
		{
			get
			{
				return this.m_VerticalFit;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<ContentSizeFitter.FitMode>(ref this.m_VerticalFit, value))
				{
					this.SetDirty();
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000D4C4 File Offset: 0x0000B6C4
		private RectTransform rectTransform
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

		// Token: 0x06000233 RID: 563 RVA: 0x0000D4E6 File Offset: 0x0000B6E6
		protected ContentSizeFitter()
		{
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000D4EE File Offset: 0x0000B6EE
		protected override void OnEnable()
		{
			base.OnEnable();
			this.SetDirty();
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D4FC File Offset: 0x0000B6FC
		protected override void OnDisable()
		{
			this.m_Tracker.Clear();
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			base.OnDisable();
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D51A File Offset: 0x0000B71A
		protected override void OnRectTransformDimensionsChange()
		{
			this.SetDirty();
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000D524 File Offset: 0x0000B724
		private void HandleSelfFittingAlongAxis(int axis)
		{
			ContentSizeFitter.FitMode fitMode = ((axis == 0) ? this.horizontalFit : this.verticalFit);
			if (fitMode == ContentSizeFitter.FitMode.Unconstrained)
			{
				this.m_Tracker.Add(this, this.rectTransform, DrivenTransformProperties.None);
				return;
			}
			this.m_Tracker.Add(this, this.rectTransform, (axis == 0) ? DrivenTransformProperties.SizeDeltaX : DrivenTransformProperties.SizeDeltaY);
			if (fitMode == ContentSizeFitter.FitMode.MinSize)
			{
				this.rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, LayoutUtility.GetMinSize(this.m_Rect, axis));
				return;
			}
			this.rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, LayoutUtility.GetPreferredSize(this.m_Rect, axis));
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000D5B0 File Offset: 0x0000B7B0
		public virtual void SetLayoutHorizontal()
		{
			this.m_Tracker.Clear();
			this.HandleSelfFittingAlongAxis(0);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		public virtual void SetLayoutVertical()
		{
			this.HandleSelfFittingAlongAxis(1);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000D5CD File Offset: 0x0000B7CD
		protected void SetDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
		}

		// Token: 0x040000D0 RID: 208
		[SerializeField]
		protected ContentSizeFitter.FitMode m_HorizontalFit;

		// Token: 0x040000D1 RID: 209
		[SerializeField]
		protected ContentSizeFitter.FitMode m_VerticalFit;

		// Token: 0x040000D2 RID: 210
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x040000D3 RID: 211
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x02000096 RID: 150
		public enum FitMode
		{
			// Token: 0x040002AC RID: 684
			Unconstrained,
			// Token: 0x040002AD RID: 685
			MinSize,
			// Token: 0x040002AE RID: 686
			PreferredSize
		}
	}
}
