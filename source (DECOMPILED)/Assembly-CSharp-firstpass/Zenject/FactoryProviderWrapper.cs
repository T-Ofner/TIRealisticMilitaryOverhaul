using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000073 RID: 115
	public class FactoryProviderWrapper<TContract> : IFactory<TContract>, IFactory
	{
		// Token: 0x06000300 RID: 768 RVA: 0x00008C47 File Offset: 0x00006E47
		public FactoryProviderWrapper(IProvider provider, InjectContext injectContext)
		{
			Assert.That(injectContext.MemberType.DerivesFromOrEqual<TContract>());
			this._provider = provider;
			this._injectContext = injectContext;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00008C70 File Offset: 0x00006E70
		public TContract Create()
		{
			object instance = this._provider.GetInstance(this._injectContext);
			if (this._injectContext.Container.IsValidating)
			{
				return default(TContract);
			}
			Assert.That(instance == null || instance.GetType().DerivesFromOrEqual(this._injectContext.MemberType));
			return (TContract)((object)instance);
		}

		// Token: 0x04000065 RID: 101
		private readonly IProvider _provider;

		// Token: 0x04000066 RID: 102
		private readonly InjectContext _injectContext;
	}
}
