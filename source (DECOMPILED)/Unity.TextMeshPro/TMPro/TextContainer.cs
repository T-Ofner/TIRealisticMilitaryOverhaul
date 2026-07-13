using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro
{
	// Token: 0x02000082 RID: 130
	[RequireComponent(typeof(RectTransform))]
	public class TextContainer : UIBehaviour
	{
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0003AF3C File Offset: 0x0003913C
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0003AF44 File Offset: 0x00039144
		public bool hasChanged
		{
			get
			{
				return this.m_hasChanged;
			}
			set
			{
				this.m_hasChanged = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0003AF4D File Offset: 0x0003914D
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x0003AF55 File Offset: 0x00039155
		public Vector2 pivot
		{
			get
			{
				return this.m_pivot;
			}
			set
			{
				if (this.m_pivot != value)
				{
					this.m_pivot = value;
					this.m_anchorPosition = this.GetAnchorPosition(this.m_pivot);
					this.m_hasChanged = true;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0003AF8B File Offset: 0x0003918B
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x0003AF93 File Offset: 0x00039193
		public TextContainerAnchors anchorPosition
		{
			get
			{
				return this.m_anchorPosition;
			}
			set
			{
				if (this.m_anchorPosition != value)
				{
					this.m_anchorPosition = value;
					this.m_pivot = this.GetPivot(this.m_anchorPosition);
					this.m_hasChanged = true;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0003AFC4 File Offset: 0x000391C4
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0003AFCC File Offset: 0x000391CC
		public Rect rect
		{
			get
			{
				return this.m_rect;
			}
			set
			{
				if (this.m_rect != value)
				{
					this.m_rect = value;
					this.m_hasChanged = true;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0003AFF0 File Offset: 0x000391F0
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x0003B010 File Offset: 0x00039210
		public Vector2 size
		{
			get
			{
				return new Vector2(this.m_rect.width, this.m_rect.height);
			}
			set
			{
				if (new Vector2(this.m_rect.width, this.m_rect.height) != value)
				{
					this.SetRect(value);
					this.m_hasChanged = true;
					this.m_isDefaultWidth = false;
					this.m_isDefaultHeight = false;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0003B062 File Offset: 0x00039262
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x0003B06F File Offset: 0x0003926F
		public float width
		{
			get
			{
				return this.m_rect.width;
			}
			set
			{
				this.SetRect(new Vector2(value, this.m_rect.height));
				this.m_hasChanged = true;
				this.m_isDefaultWidth = false;
				this.OnContainerChanged();
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0003B09C File Offset: 0x0003929C
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x0003B0A9 File Offset: 0x000392A9
		public float height
		{
			get
			{
				return this.m_rect.height;
			}
			set
			{
				this.SetRect(new Vector2(this.m_rect.width, value));
				this.m_hasChanged = true;
				this.m_isDefaultHeight = false;
				this.OnContainerChanged();
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0003B0D6 File Offset: 0x000392D6
		public bool isDefaultWidth
		{
			get
			{
				return this.m_isDefaultWidth;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0003B0DE File Offset: 0x000392DE
		public bool isDefaultHeight
		{
			get
			{
				return this.m_isDefaultHeight;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0003B0E6 File Offset: 0x000392E6
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x0003B0EE File Offset: 0x000392EE
		public bool isAutoFitting
		{
			get
			{
				return this.m_isAutoFitting;
			}
			set
			{
				this.m_isAutoFitting = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0003B0F7 File Offset: 0x000392F7
		public Vector3[] corners
		{
			get
			{
				return this.m_corners;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0003B0FF File Offset: 0x000392FF
		public Vector3[] worldCorners
		{
			get
			{
				return this.m_worldCorners;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0003B107 File Offset: 0x00039307
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0003B10F File Offset: 0x0003930F
		public Vector4 margins
		{
			get
			{
				return this.m_margins;
			}
			set
			{
				if (this.m_margins != value)
				{
					this.m_margins = value;
					this.m_hasChanged = true;
					this.OnContainerChanged();
				}
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0003B133 File Offset: 0x00039333
		public RectTransform rectTransform
		{
			get
			{
				if (this.m_rectTransform == null)
				{
					this.m_rectTransform = base.GetComponent<RectTransform>();
				}
				return this.m_rectTransform;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0003B155 File Offset: 0x00039355
		public TextMeshPro textMeshPro
		{
			get
			{
				if (this.m_textMeshPro == null)
				{
					this.m_textMeshPro = base.GetComponent<TextMeshPro>();
				}
				return this.m_textMeshPro;
			}
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0003B177 File Offset: 0x00039377
		protected override void Awake()
		{
			Debug.LogWarning("The Text Container component is now Obsolete and can safely be removed from [" + base.gameObject.name + "].", this);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0003B199 File Offset: 0x00039399
		protected override void OnEnable()
		{
			this.OnContainerChanged();
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0003B1A1 File Offset: 0x000393A1
		protected override void OnDisable()
		{
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0003B1A4 File Offset: 0x000393A4
		private void OnContainerChanged()
		{
			this.UpdateCorners();
			if (this.m_rectTransform != null)
			{
				this.m_rectTransform.sizeDelta = this.size;
				this.m_rectTransform.hasChanged = true;
			}
			if (this.textMeshPro != null)
			{
				this.m_textMeshPro.SetVerticesDirty();
				this.m_textMeshPro.margin = this.m_margins;
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0003B20C File Offset: 0x0003940C
		protected override void OnRectTransformDimensionsChange()
		{
			if (this.rectTransform == null)
			{
				this.m_rectTransform = base.gameObject.AddComponent<RectTransform>();
			}
			if (this.m_rectTransform.sizeDelta != TextContainer.k_defaultSize)
			{
				this.size = this.m_rectTransform.sizeDelta;
			}
			this.pivot = this.m_rectTransform.pivot;
			this.m_hasChanged = true;
			this.OnContainerChanged();
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0003B27E File Offset: 0x0003947E
		private void SetRect(Vector2 size)
		{
			this.m_rect = new Rect(this.m_rect.x, this.m_rect.y, size.x, size.y);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0003B2B0 File Offset: 0x000394B0
		private void UpdateCorners()
		{
			this.m_corners[0] = new Vector3(-this.m_pivot.x * this.m_rect.width, -this.m_pivot.y * this.m_rect.height);
			this.m_corners[1] = new Vector3(-this.m_pivot.x * this.m_rect.width, (1f - this.m_pivot.y) * this.m_rect.height);
			this.m_corners[2] = new Vector3((1f - this.m_pivot.x) * this.m_rect.width, (1f - this.m_pivot.y) * this.m_rect.height);
			this.m_corners[3] = new Vector3((1f - this.m_pivot.x) * this.m_rect.width, -this.m_pivot.y * this.m_rect.height);
			if (this.m_rectTransform != null)
			{
				this.m_rectTransform.pivot = this.m_pivot;
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0003B3F4 File Offset: 0x000395F4
		private Vector2 GetPivot(TextContainerAnchors anchor)
		{
			Vector2 zero = Vector2.zero;
			switch (anchor)
			{
			case TextContainerAnchors.TopLeft:
				zero = new Vector2(0f, 1f);
				break;
			case TextContainerAnchors.Top:
				zero = new Vector2(0.5f, 1f);
				break;
			case TextContainerAnchors.TopRight:
				zero = new Vector2(1f, 1f);
				break;
			case TextContainerAnchors.Left:
				zero = new Vector2(0f, 0.5f);
				break;
			case TextContainerAnchors.Middle:
				zero = new Vector2(0.5f, 0.5f);
				break;
			case TextContainerAnchors.Right:
				zero = new Vector2(1f, 0.5f);
				break;
			case TextContainerAnchors.BottomLeft:
				zero = new Vector2(0f, 0f);
				break;
			case TextContainerAnchors.Bottom:
				zero = new Vector2(0.5f, 0f);
				break;
			case TextContainerAnchors.BottomRight:
				zero = new Vector2(1f, 0f);
				break;
			}
			return zero;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0003B4E8 File Offset: 0x000396E8
		private TextContainerAnchors GetAnchorPosition(Vector2 pivot)
		{
			if (pivot == new Vector2(0f, 1f))
			{
				return TextContainerAnchors.TopLeft;
			}
			if (pivot == new Vector2(0.5f, 1f))
			{
				return TextContainerAnchors.Top;
			}
			if (pivot == new Vector2(1f, 1f))
			{
				return TextContainerAnchors.TopRight;
			}
			if (pivot == new Vector2(0f, 0.5f))
			{
				return TextContainerAnchors.Left;
			}
			if (pivot == new Vector2(0.5f, 0.5f))
			{
				return TextContainerAnchors.Middle;
			}
			if (pivot == new Vector2(1f, 0.5f))
			{
				return TextContainerAnchors.Right;
			}
			if (pivot == new Vector2(0f, 0f))
			{
				return TextContainerAnchors.BottomLeft;
			}
			if (pivot == new Vector2(0.5f, 0f))
			{
				return TextContainerAnchors.Bottom;
			}
			if (pivot == new Vector2(1f, 0f))
			{
				return TextContainerAnchors.BottomRight;
			}
			return TextContainerAnchors.Custom;
		}

		// Token: 0x040005D4 RID: 1492
		private bool m_hasChanged;

		// Token: 0x040005D5 RID: 1493
		[SerializeField]
		private Vector2 m_pivot;

		// Token: 0x040005D6 RID: 1494
		[SerializeField]
		private TextContainerAnchors m_anchorPosition = TextContainerAnchors.Middle;

		// Token: 0x040005D7 RID: 1495
		[SerializeField]
		private Rect m_rect;

		// Token: 0x040005D8 RID: 1496
		private bool m_isDefaultWidth;

		// Token: 0x040005D9 RID: 1497
		private bool m_isDefaultHeight;

		// Token: 0x040005DA RID: 1498
		private bool m_isAutoFitting;

		// Token: 0x040005DB RID: 1499
		private Vector3[] m_corners = new Vector3[4];

		// Token: 0x040005DC RID: 1500
		private Vector3[] m_worldCorners = new Vector3[4];

		// Token: 0x040005DD RID: 1501
		[SerializeField]
		private Vector4 m_margins;

		// Token: 0x040005DE RID: 1502
		private RectTransform m_rectTransform;

		// Token: 0x040005DF RID: 1503
		private static Vector2 k_defaultSize = new Vector2(100f, 100f);

		// Token: 0x040005E0 RID: 1504
		private TextMeshPro m_textMeshPro;
	}
}
