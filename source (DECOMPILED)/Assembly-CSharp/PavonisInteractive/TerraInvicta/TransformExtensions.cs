using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007F3 RID: 2035
	public static class TransformExtensions
	{
		// Token: 0x060049BF RID: 18879 RVA: 0x001EDFB0 File Offset: 0x001EC1B0
		public static void DestroyChildren(this Transform transform)
		{
			if (transform.childCount == 0)
			{
				return;
			}
			foreach (object obj in transform)
			{
				global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
		}
	}
}
