using System;
using UnityEngine;

// Token: 0x020003FC RID: 1020
public static class Vector3Extension
{
	// Token: 0x060014F9 RID: 5369 RVA: 0x00066464 File Offset: 0x00064664
	public static string ToDetailedString(this Vector3 v3)
	{
		return string.Format("({0}, {1}, {2})", v3.x, v3.y, v3.z);
	}
}
