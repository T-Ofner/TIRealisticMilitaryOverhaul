using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.U2D
{
	// Token: 0x0200040C RID: 1036
	[NativeHeader("Runtime/2D/Renderer/SpriteRendererGroup.h")]
	[RequiredByNativeCode]
	internal struct SpriteIntermediateRendererInfo
	{
		// Token: 0x04000D14 RID: 3348
		public int SpriteID;

		// Token: 0x04000D15 RID: 3349
		public int TextureID;

		// Token: 0x04000D16 RID: 3350
		public int MaterialID;

		// Token: 0x04000D17 RID: 3351
		public Color Color;

		// Token: 0x04000D18 RID: 3352
		public Matrix4x4 Transform;

		// Token: 0x04000D19 RID: 3353
		public Bounds Bounds;

		// Token: 0x04000D1A RID: 3354
		public int Layer;

		// Token: 0x04000D1B RID: 3355
		public int SortingLayer;

		// Token: 0x04000D1C RID: 3356
		public int SortingOrder;

		// Token: 0x04000D1D RID: 3357
		public ulong SceneCullingMask;

		// Token: 0x04000D1E RID: 3358
		public IntPtr IndexData;

		// Token: 0x04000D1F RID: 3359
		public IntPtr VertexData;

		// Token: 0x04000D20 RID: 3360
		public int IndexCount;

		// Token: 0x04000D21 RID: 3361
		public int VertexCount;

		// Token: 0x04000D22 RID: 3362
		public int ShaderChannelMask;
	}
}
