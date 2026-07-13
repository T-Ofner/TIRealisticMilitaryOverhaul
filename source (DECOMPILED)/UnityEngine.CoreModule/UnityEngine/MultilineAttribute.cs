using System;

namespace UnityEngine
{
	// Token: 0x020001C0 RID: 448
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class MultilineAttribute : PropertyAttribute
	{
		// Token: 0x0600144C RID: 5196 RVA: 0x00020EE8 File Offset: 0x0001F0E8
		public MultilineAttribute()
		{
			this.lines = 3;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00020EF9 File Offset: 0x0001F0F9
		public MultilineAttribute(int lines)
		{
			this.lines = lines;
		}

		// Token: 0x0400072B RID: 1835
		public readonly int lines;
	}
}
