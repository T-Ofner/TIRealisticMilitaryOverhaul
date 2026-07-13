using System;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x0200049E RID: 1182
	public struct Vector3Pair
	{
		// Token: 0x06001A8F RID: 6799 RVA: 0x00090498 File Offset: 0x0008E698
		public Vector3Pair(Vector3 point1, Vector3 point2)
		{
			this.p1 = point1;
			this.p2 = point2;
		}

		// Token: 0x0400165E RID: 5726
		public Vector3 p1;

		// Token: 0x0400165F RID: 5727
		public Vector3 p2;
	}
}
