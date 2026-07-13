using System;

namespace UnityEngine.Sprites
{
	// Token: 0x0200024A RID: 586
	public sealed class DataUtility
	{
		// Token: 0x06001940 RID: 6464 RVA: 0x00028988 File Offset: 0x00026B88
		public static Vector4 GetInnerUV(Sprite sprite)
		{
			return sprite.GetInnerUVs();
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x000289A0 File Offset: 0x00026BA0
		public static Vector4 GetOuterUV(Sprite sprite)
		{
			return sprite.GetOuterUVs();
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x000289B8 File Offset: 0x00026BB8
		public static Vector4 GetPadding(Sprite sprite)
		{
			return sprite.GetPadding();
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x000289D0 File Offset: 0x00026BD0
		public static Vector2 GetMinSize(Sprite sprite)
		{
			Vector2 vector;
			vector.x = sprite.border.x + sprite.border.z;
			vector.y = sprite.border.y + sprite.border.w;
			return vector;
		}
	}
}
