using System;
using System.Diagnostics;

namespace System.Runtime.Versioning
{
	// Token: 0x020006C1 RID: 1729
	[Conditional("RESOURCE_ANNOTATION_WORK")]
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, Inherited = false)]
	public sealed class ResourceExposureAttribute : Attribute
	{
		// Token: 0x06004988 RID: 18824 RVA: 0x00107FE3 File Offset: 0x001061E3
		public ResourceExposureAttribute(ResourceScope exposureLevel)
		{
			this._resourceExposureLevel = exposureLevel;
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06004989 RID: 18825 RVA: 0x00107FF2 File Offset: 0x001061F2
		public ResourceScope ResourceExposureLevel
		{
			get
			{
				return this._resourceExposureLevel;
			}
		}

		// Token: 0x0400268C RID: 9868
		private ResourceScope _resourceExposureLevel;
	}
}
