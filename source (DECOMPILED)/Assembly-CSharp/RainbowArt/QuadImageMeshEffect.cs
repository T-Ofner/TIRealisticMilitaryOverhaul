using System;
using UnityEngine;
using UnityEngine.UI;

namespace RainbowArt
{
	// Token: 0x02000543 RID: 1347
	public class QuadImageMeshEffect : BaseMeshEffect
	{
		// Token: 0x06002289 RID: 8841 RVA: 0x000B32C0 File Offset: 0x000B14C0
		protected QuadImageMeshEffect()
		{
			this.from = new Vector2[]
			{
				new Vector2(1f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 1f)
			};
			this.to = new Vector2[]
			{
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f)
			};
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000B339C File Offset: 0x000B159C
		public override void ModifyMesh(VertexHelper vh)
		{
			if (vh.currentVertCount != 4)
			{
				return;
			}
			UIVertex uivertex = default(UIVertex);
			for (int i = 0; i < vh.currentVertCount; i++)
			{
				vh.PopulateUIVertex(ref uivertex, i);
				Vector3 position = uivertex.position;
				Vector2 vector = Vector2.Lerp(this.from[i], this.to[i], this.curValue);
				uivertex.position = new Vector3(position.x * vector.x, position.y * vector.y, position.z);
				vh.SetUIVertex(uivertex, i);
			}
		}

		// Token: 0x040019E7 RID: 6631
		public Vector2[] from;

		// Token: 0x040019E8 RID: 6632
		public Vector2[] to;

		// Token: 0x040019E9 RID: 6633
		public float curValue;
	}
}
