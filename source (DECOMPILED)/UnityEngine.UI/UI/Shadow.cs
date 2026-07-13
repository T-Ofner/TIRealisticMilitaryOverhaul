using System;
using System.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x02000046 RID: 70
	[AddComponentMenu("UI/Effects/Shadow", 14)]
	public class Shadow : BaseMeshEffect
	{
		// Token: 0x060004B9 RID: 1209 RVA: 0x000168B4 File Offset: 0x00014AB4
		protected Shadow()
		{
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x00016902 File Offset: 0x00014B02
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x0001690A File Offset: 0x00014B0A
		public Color effectColor
		{
			get
			{
				return this.m_EffectColor;
			}
			set
			{
				this.m_EffectColor = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0001692C File Offset: 0x00014B2C
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x00016934 File Offset: 0x00014B34
		public Vector2 effectDistance
		{
			get
			{
				return this.m_EffectDistance;
			}
			set
			{
				if (value.x > 600f)
				{
					value.x = 600f;
				}
				if (value.x < -600f)
				{
					value.x = -600f;
				}
				if (value.y > 600f)
				{
					value.y = 600f;
				}
				if (value.y < -600f)
				{
					value.y = -600f;
				}
				if (this.m_EffectDistance == value)
				{
					return;
				}
				this.m_EffectDistance = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x000169D4 File Offset: 0x00014BD4
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x000169DC File Offset: 0x00014BDC
		public bool useGraphicAlpha
		{
			get
			{
				return this.m_UseGraphicAlpha;
			}
			set
			{
				this.m_UseGraphicAlpha = value;
				if (base.graphic != null)
				{
					base.graphic.SetVerticesDirty();
				}
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00016A00 File Offset: 0x00014C00
		protected void ApplyShadowZeroAlloc(List<UIVertex> verts, Color32 color, int start, int end, float x, float y)
		{
			int num = verts.Count + end - start;
			if (verts.Capacity < num)
			{
				verts.Capacity = num;
			}
			for (int i = start; i < end; i++)
			{
				UIVertex uivertex = verts[i];
				verts.Add(uivertex);
				Vector3 position = uivertex.position;
				position.x += x;
				position.y += y;
				uivertex.position = position;
				Color32 color2 = color;
				if (this.m_UseGraphicAlpha)
				{
					color2.a = color2.a * verts[i].color.a / byte.MaxValue;
				}
				uivertex.color = color2;
				verts[i] = uivertex;
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00016AB4 File Offset: 0x00014CB4
		protected void ApplyShadow(List<UIVertex> verts, Color32 color, int start, int end, float x, float y)
		{
			this.ApplyShadowZeroAlloc(verts, color, start, end, x, y);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00016AC8 File Offset: 0x00014CC8
		public override void ModifyMesh(VertexHelper vh)
		{
			if (!this.IsActive())
			{
				return;
			}
			List<UIVertex> list = ListPool<UIVertex>.Get();
			vh.GetUIVertexStream(list);
			this.ApplyShadow(list, this.effectColor, 0, list.Count, this.effectDistance.x, this.effectDistance.y);
			vh.Clear();
			vh.AddUIVertexTriangleStream(list);
			ListPool<UIVertex>.Release(list);
		}

		// Token: 0x04000195 RID: 405
		[SerializeField]
		private Color m_EffectColor = new Color(0f, 0f, 0f, 0.5f);

		// Token: 0x04000196 RID: 406
		[SerializeField]
		private Vector2 m_EffectDistance = new Vector2(1f, -1f);

		// Token: 0x04000197 RID: 407
		[SerializeField]
		private bool m_UseGraphicAlpha = true;

		// Token: 0x04000198 RID: 408
		private const float kMaxEffectDistance = 600f;
	}
}
