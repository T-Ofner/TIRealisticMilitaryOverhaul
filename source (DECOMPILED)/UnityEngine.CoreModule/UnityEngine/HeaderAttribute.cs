using System;

namespace UnityEngine
{
	// Token: 0x020001BD RID: 445
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = true)]
	public class HeaderAttribute : PropertyAttribute
	{
		// Token: 0x06001449 RID: 5193 RVA: 0x00020EAE File Offset: 0x0001F0AE
		public HeaderAttribute(string header)
		{
			this.header = header;
		}

		// Token: 0x04000727 RID: 1831
		public readonly string header;
	}
}
