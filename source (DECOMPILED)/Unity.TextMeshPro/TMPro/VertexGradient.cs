using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000075 RID: 117
	[Serializable]
	public struct VertexGradient
	{
		// Token: 0x060005B6 RID: 1462 RVA: 0x000266C4 File Offset: 0x000248C4
		public VertexGradient(Color color)
		{
			this.topLeft = color;
			this.topRight = color;
			this.bottomLeft = color;
			this.bottomRight = color;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000266E2 File Offset: 0x000248E2
		public VertexGradient(Color color0, Color color1, Color color2, Color color3)
		{
			this.topLeft = color0;
			this.topRight = color1;
			this.bottomLeft = color2;
			this.bottomRight = color3;
		}

		// Token: 0x0400050D RID: 1293
		public Color topLeft;

		// Token: 0x0400050E RID: 1294
		public Color topRight;

		// Token: 0x0400050F RID: 1295
		public Color bottomLeft;

		// Token: 0x04000510 RID: 1296
		public Color bottomRight;
	}
}
