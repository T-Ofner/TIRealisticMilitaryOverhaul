using System;

namespace UnityEngine.Lumin
{
	// Token: 0x0200035B RID: 859
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class UsesLuminPlatformLevelAttribute : Attribute
	{
		// Token: 0x06001CD7 RID: 7383 RVA: 0x0002ECD3 File Offset: 0x0002CED3
		public UsesLuminPlatformLevelAttribute(uint platformLevel)
		{
			this.m_PlatformLevel = platformLevel;
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x0002ECE4 File Offset: 0x0002CEE4
		public uint platformLevel
		{
			get
			{
				return this.m_PlatformLevel;
			}
		}

		// Token: 0x04000954 RID: 2388
		private readonly uint m_PlatformLevel;
	}
}
