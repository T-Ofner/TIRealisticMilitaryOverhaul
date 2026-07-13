using System;

namespace Zenject
{
	// Token: 0x020000AB RID: 171
	public static class StaticContext
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000B478 File Offset: 0x00009678
		public static DiContainer Container
		{
			get
			{
				return StaticContext._container;
			}
		}

		// Token: 0x040000B2 RID: 178
		private static DiContainer _container = new DiContainer();
	}
}
