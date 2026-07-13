using System;

namespace UnityEngine
{
	// Token: 0x020001BF RID: 447
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class MinAttribute : PropertyAttribute
	{
		// Token: 0x0600144B RID: 5195 RVA: 0x00020ED7 File Offset: 0x0001F0D7
		public MinAttribute(float min)
		{
			this.min = min;
		}

		// Token: 0x0400072A RID: 1834
		public readonly float min;
	}
}
