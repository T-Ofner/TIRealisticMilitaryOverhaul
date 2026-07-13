using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200007B RID: 123
	[Serializable]
	public struct Mesh_Extents
	{
		// Token: 0x060005C0 RID: 1472 RVA: 0x00026923 File Offset: 0x00024B23
		public Mesh_Extents(Vector2 min, Vector2 max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00026934 File Offset: 0x00024B34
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

		// Token: 0x04000528 RID: 1320
		public Vector2 min;

		// Token: 0x04000529 RID: 1321
		public Vector2 max;
	}
}
