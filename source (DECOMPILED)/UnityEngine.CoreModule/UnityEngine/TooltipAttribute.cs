using System;

namespace UnityEngine
{
	// Token: 0x020001BB RID: 443
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public class TooltipAttribute : PropertyAttribute
	{
		// Token: 0x06001446 RID: 5190 RVA: 0x00020E77 File Offset: 0x0001F077
		public TooltipAttribute(string tooltip)
		{
			this.tooltip = tooltip;
		}

		// Token: 0x04000725 RID: 1829
		public readonly string tooltip;
	}
}
