using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000122 RID: 290
	[VisibleToOtherModules(new string[] { "UnityEngine.IMGUIModule" })]
	internal struct Internal_DrawTextureArguments
	{
		// Token: 0x0400038E RID: 910
		public Rect screenRect;

		// Token: 0x0400038F RID: 911
		public Rect sourceRect;

		// Token: 0x04000390 RID: 912
		public int leftBorder;

		// Token: 0x04000391 RID: 913
		public int rightBorder;

		// Token: 0x04000392 RID: 914
		public int topBorder;

		// Token: 0x04000393 RID: 915
		public int bottomBorder;

		// Token: 0x04000394 RID: 916
		public Color leftBorderColor;

		// Token: 0x04000395 RID: 917
		public Color rightBorderColor;

		// Token: 0x04000396 RID: 918
		public Color topBorderColor;

		// Token: 0x04000397 RID: 919
		public Color bottomBorderColor;

		// Token: 0x04000398 RID: 920
		public Color color;

		// Token: 0x04000399 RID: 921
		public Vector4 borderWidths;

		// Token: 0x0400039A RID: 922
		public Vector4 cornerRadiuses;

		// Token: 0x0400039B RID: 923
		public bool smoothCorners;

		// Token: 0x0400039C RID: 924
		public int pass;

		// Token: 0x0400039D RID: 925
		public Texture texture;

		// Token: 0x0400039E RID: 926
		public Material mat;
	}
}
