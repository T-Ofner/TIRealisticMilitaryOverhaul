using System;

namespace Zenject
{
	// Token: 0x02000058 RID: 88
	public class IdBinder
	{
		// Token: 0x06000276 RID: 630 RVA: 0x00006ECB File Offset: 0x000050CB
		public IdBinder(BindInfo bindInfo)
		{
			this._bindInfo = bindInfo;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00006EDA File Offset: 0x000050DA
		public void WithId(object identifier)
		{
			this._bindInfo.Identifier = identifier;
		}

		// Token: 0x0400004A RID: 74
		private BindInfo _bindInfo;
	}
}
