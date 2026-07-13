using System;

namespace UnityEngine
{
	// Token: 0x02000236 RID: 566
	public struct DrivenRectTransformTracker
	{
		// Token: 0x06001834 RID: 6196 RVA: 0x000273FC File Offset: 0x000255FC
		internal static bool CanRecordModifications()
		{
			return true;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x00004097 File Offset: 0x00002297
		public void Add(Object driver, RectTransform rectTransform, DrivenTransformProperties drivenProperties)
		{
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x0002740F File Offset: 0x0002560F
		[Obsolete("revertValues parameter is ignored. Please use Clear() instead.")]
		public void Clear(bool revertValues)
		{
			this.Clear();
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x00004097 File Offset: 0x00002297
		public void Clear()
		{
		}
	}
}
