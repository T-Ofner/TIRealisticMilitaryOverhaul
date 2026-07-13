using System;
using UnityEngine;

namespace ModelShark
{
	// Token: 0x020004AC RID: 1196
	public static class CanvasHelper
	{
		// Token: 0x06001AD8 RID: 6872 RVA: 0x00091E5E File Offset: 0x0009005E
		public static Canvas GetRootCanvas()
		{
			if (CanvasHelper.CachedRootCanvas == null)
			{
				CanvasHelper.CachedRootCanvas = GameObject.Find("Dummy Canvas For Tooltip Manager").GetComponent<Canvas>();
			}
			return CanvasHelper.CachedRootCanvas;
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00091E86 File Offset: 0x00090086
		public static Canvas GetHabCanvas()
		{
			return GameObject.Find("HabitatsScreenController").GetComponent<Canvas>();
		}

		// Token: 0x040016AA RID: 5802
		public static Canvas CachedRootCanvas;
	}
}
