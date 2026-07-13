using System;
using System.Runtime.InteropServices;

namespace System.Resources
{
	// Token: 0x020002A3 RID: 675
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	public sealed class NeutralResourcesLanguageAttribute : Attribute
	{
		// Token: 0x06001F0A RID: 7946 RVA: 0x00078C36 File Offset: 0x00076E36
		public NeutralResourcesLanguageAttribute(string cultureName)
		{
			if (cultureName == null)
			{
				throw new ArgumentNullException("cultureName");
			}
			this._culture = cultureName;
			this._fallbackLoc = UltimateResourceFallbackLocation.MainAssembly;
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x00078C5C File Offset: 0x00076E5C
		public NeutralResourcesLanguageAttribute(string cultureName, UltimateResourceFallbackLocation location)
		{
			if (cultureName == null)
			{
				throw new ArgumentNullException("cultureName");
			}
			if (!Enum.IsDefined(typeof(UltimateResourceFallbackLocation), location))
			{
				throw new ArgumentException(Environment.GetResourceString("The NeutralResourcesLanguageAttribute specifies an invalid or unrecognized ultimate resource fallback location: \"{0}\".", new object[] { location }));
			}
			this._culture = cultureName;
			this._fallbackLoc = location;
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001F0C RID: 7948 RVA: 0x00078CC1 File Offset: 0x00076EC1
		public string CultureName
		{
			get
			{
				return this._culture;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001F0D RID: 7949 RVA: 0x00078CC9 File Offset: 0x00076EC9
		public UltimateResourceFallbackLocation Location
		{
			get
			{
				return this._fallbackLoc;
			}
		}

		// Token: 0x040010BF RID: 4287
		private string _culture;

		// Token: 0x040010C0 RID: 4288
		private UltimateResourceFallbackLocation _fallbackLoc;
	}
}
