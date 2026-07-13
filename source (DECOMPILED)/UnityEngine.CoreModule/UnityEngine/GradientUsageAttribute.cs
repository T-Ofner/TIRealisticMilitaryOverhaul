using System;

namespace UnityEngine
{
	// Token: 0x020001C3 RID: 451
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class GradientUsageAttribute : PropertyAttribute
	{
		// Token: 0x06001453 RID: 5203 RVA: 0x00021070 File Offset: 0x0001F270
		public GradientUsageAttribute(bool hdr)
		{
			this.hdr = hdr;
			this.colorSpace = ColorSpace.Gamma;
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x00021096 File Offset: 0x0001F296
		public GradientUsageAttribute(bool hdr, ColorSpace colorSpace)
		{
			this.hdr = hdr;
			this.colorSpace = colorSpace;
		}

		// Token: 0x04000734 RID: 1844
		public readonly bool hdr = false;

		// Token: 0x04000735 RID: 1845
		public readonly ColorSpace colorSpace = ColorSpace.Gamma;
	}
}
