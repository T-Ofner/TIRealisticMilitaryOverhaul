using System;

namespace UnityEngine.UI
{
	// Token: 0x02000045 RID: 69
	[AddComponentMenu("UI/Effects/Position As UV1", 16)]
	public class PositionAsUV1 : BaseMeshEffect
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x00016849 File Offset: 0x00014A49
		protected PositionAsUV1()
		{
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00016854 File Offset: 0x00014A54
		public override void ModifyMesh(VertexHelper vh)
		{
			UIVertex uivertex = default(UIVertex);
			for (int i = 0; i < vh.currentVertCount; i++)
			{
				vh.PopulateUIVertex(ref uivertex, i);
				uivertex.uv1 = new Vector2(uivertex.position.x, uivertex.position.y);
				vh.SetUIVertex(uivertex, i);
			}
		}
	}
}
