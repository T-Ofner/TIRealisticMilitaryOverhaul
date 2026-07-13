using System;

namespace UnityEngine
{
	// Token: 0x020001C1 RID: 449
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public sealed class TextAreaAttribute : PropertyAttribute
	{
		// Token: 0x0600144E RID: 5198 RVA: 0x00020F0A File Offset: 0x0001F10A
		public TextAreaAttribute()
		{
			this.minLines = 3;
			this.maxLines = 3;
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x00020F22 File Offset: 0x0001F122
		public TextAreaAttribute(int minLines, int maxLines)
		{
			this.minLines = minLines;
			this.maxLines = maxLines;
		}

		// Token: 0x0400072C RID: 1836
		public readonly int minLines;

		// Token: 0x0400072D RID: 1837
		public readonly int maxLines;
	}
}
