using System;

namespace UnityEngine
{
	// Token: 0x020001BA RID: 442
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public class InspectorNameAttribute : PropertyAttribute
	{
		// Token: 0x06001445 RID: 5189 RVA: 0x00020E66 File Offset: 0x0001F066
		public InspectorNameAttribute(string displayName)
		{
			this.displayName = displayName;
		}

		// Token: 0x04000724 RID: 1828
		public readonly string displayName;
	}
}
