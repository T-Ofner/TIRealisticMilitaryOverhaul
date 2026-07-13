using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x0200052E RID: 1326
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
	public sealed class AllowPartiallyTrustedCallersAttribute : Attribute
	{
		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06003C2E RID: 15406 RVA: 0x000D9219 File Offset: 0x000D7419
		// (set) Token: 0x06003C2F RID: 15407 RVA: 0x000D9221 File Offset: 0x000D7421
		public PartialTrustVisibilityLevel PartialTrustVisibilityLevel
		{
			get
			{
				return this._visibilityLevel;
			}
			set
			{
				this._visibilityLevel = value;
			}
		}

		// Token: 0x04001F28 RID: 7976
		private PartialTrustVisibilityLevel _visibilityLevel;
	}
}
