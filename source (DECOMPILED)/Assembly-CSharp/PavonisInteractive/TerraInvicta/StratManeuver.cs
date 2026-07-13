using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007BB RID: 1979
	public struct StratManeuver
	{
		// Token: 0x04002899 RID: 10393
		public TIDateTime maneuverStart;

		// Token: 0x0400289A RID: 10394
		public TIDateTime maneuverFinish;

		// Token: 0x0400289B RID: 10395
		public Quaternion startingOrientation;

		// Token: 0x0400289C RID: 10396
		public Quaternion desiredOrientation;

		// Token: 0x0400289D RID: 10397
		public Vector3d startingOffset;

		// Token: 0x0400289E RID: 10398
		public Vector3d desiredOffset;
	}
}
