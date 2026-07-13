using System;

namespace UnityEngine
{
	// Token: 0x020001BE RID: 446
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class RangeAttribute : PropertyAttribute
	{
		// Token: 0x0600144A RID: 5194 RVA: 0x00020EBF File Offset: 0x0001F0BF
		public RangeAttribute(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x04000728 RID: 1832
		public readonly float min;

		// Token: 0x04000729 RID: 1833
		public readonly float max;
	}
}
