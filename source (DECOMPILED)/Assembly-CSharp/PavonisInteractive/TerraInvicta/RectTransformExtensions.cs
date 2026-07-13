using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007F1 RID: 2033
	public static class RectTransformExtensions
	{
		// Token: 0x060049B6 RID: 18870 RVA: 0x001EDF14 File Offset: 0x001EC114
		public static void ForceRebuildRecursive(this RectTransform rt)
		{
			foreach (object obj in rt)
			{
				((RectTransform)obj).ForceRebuildRecursive();
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
		}
	}
}
