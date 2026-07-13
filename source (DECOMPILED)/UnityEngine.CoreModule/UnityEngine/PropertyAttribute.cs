using System;

namespace UnityEngine
{
	// Token: 0x020001B8 RID: 440
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public abstract class PropertyAttribute : Attribute
	{
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x00020E3D File Offset: 0x0001F03D
		// (set) Token: 0x06001442 RID: 5186 RVA: 0x00020E45 File Offset: 0x0001F045
		public int order { get; set; }
	}
}
