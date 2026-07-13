using System;

namespace Zenject
{
	// Token: 0x0200001E RID: 30
	public class FactoryBindInfo
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00003C39 File Offset: 0x00001E39
		public FactoryBindInfo(Type factoryType)
		{
			this.FactoryType = factoryType;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00003C48 File Offset: 0x00001E48
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00003C50 File Offset: 0x00001E50
		public Type FactoryType { get; private set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00003C59 File Offset: 0x00001E59
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00003C61 File Offset: 0x00001E61
		public Func<DiContainer, IProvider> ProviderFunc { get; set; }
	}
}
