using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200018E RID: 398
	[UsedByNativeCode]
	[Serializable]
	public struct CustomRenderTextureUpdateZone
	{
		// Token: 0x0400053A RID: 1338
		public Vector3 updateZoneCenter;

		// Token: 0x0400053B RID: 1339
		public Vector3 updateZoneSize;

		// Token: 0x0400053C RID: 1340
		public float rotation;

		// Token: 0x0400053D RID: 1341
		public int passIndex;

		// Token: 0x0400053E RID: 1342
		public bool needSwap;
	}
}
