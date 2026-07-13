using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x0200041A RID: 1050
	public struct Cookie
	{
		// Token: 0x06002404 RID: 9220 RVA: 0x0003C1E8 File Offset: 0x0003A3E8
		public static Cookie Defaults()
		{
			Cookie cookie;
			cookie.instanceID = 0;
			cookie.scale = 1f;
			cookie.sizes = new Vector2(1f, 1f);
			return cookie;
		}

		// Token: 0x04000D87 RID: 3463
		public int instanceID;

		// Token: 0x04000D88 RID: 3464
		public float scale;

		// Token: 0x04000D89 RID: 3465
		public Vector2 sizes;
	}
}
