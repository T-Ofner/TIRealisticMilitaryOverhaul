using System;

namespace UnityEngine
{
	// Token: 0x020001BC RID: 444
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = true)]
	public class SpaceAttribute : PropertyAttribute
	{
		// Token: 0x06001447 RID: 5191 RVA: 0x00020E88 File Offset: 0x0001F088
		public SpaceAttribute()
		{
			this.height = 8f;
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00020E9D File Offset: 0x0001F09D
		public SpaceAttribute(float height)
		{
			this.height = height;
		}

		// Token: 0x04000726 RID: 1830
		public readonly float height;
	}
}
