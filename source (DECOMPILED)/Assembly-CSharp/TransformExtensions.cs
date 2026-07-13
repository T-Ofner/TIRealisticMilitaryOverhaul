using System;
using UnityEngine;

// Token: 0x02000431 RID: 1073
public static class TransformExtensions
{
	// Token: 0x06001639 RID: 5689 RVA: 0x00071878 File Offset: 0x0006FA78
	public static void SetLayer(this Transform trans, int layer, bool includeChildren = true)
	{
		trans.gameObject.layer = layer;
		if (includeChildren)
		{
			foreach (object obj in trans)
			{
				((Transform)obj).SetLayer(layer, true);
			}
		}
	}
}
