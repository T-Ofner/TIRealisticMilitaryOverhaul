using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200007A RID: 122
	public struct Extents
	{
		// Token: 0x060005BD RID: 1469 RVA: 0x00026831 File Offset: 0x00024A31
		public Extents(Vector2 min, Vector2 max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00026844 File Offset: 0x00024A44
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Min (",
				this.min.x.ToString("f2"),
				", ",
				this.min.y.ToString("f2"),
				")   Max (",
				this.max.x.ToString("f2"),
				", ",
				this.max.y.ToString("f2"),
				")"
			});
		}

		// Token: 0x04000524 RID: 1316
		internal static Extents zero = new Extents(Vector2.zero, Vector2.zero);

		// Token: 0x04000525 RID: 1317
		internal static Extents uninitialized = new Extents(new Vector2(32767f, 32767f), new Vector2(-32767f, -32767f));

		// Token: 0x04000526 RID: 1318
		public Vector2 min;

		// Token: 0x04000527 RID: 1319
		public Vector2 max;
	}
}
