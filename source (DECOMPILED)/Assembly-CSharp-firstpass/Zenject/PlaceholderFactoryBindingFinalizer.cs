using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000049 RID: 73
	public class PlaceholderFactoryBindingFinalizer<TContract> : ProviderBindingFinalizer
	{
		// Token: 0x06000212 RID: 530 RVA: 0x000060DB File Offset: 0x000042DB
		public PlaceholderFactoryBindingFinalizer(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo)
		{
			Assert.That(factoryBindInfo.FactoryType.DerivesFrom<IPlaceholderFactory>());
			this._factoryBindInfo = factoryBindInfo;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000060FC File Offset: 0x000042FC
		protected override void OnFinalizeBinding(DiContainer container)
		{
			IProvider provider = this._factoryBindInfo.ProviderFunc(container);
			base.RegisterProviderForAllContracts(container, new CachedProvider(new TransientProvider(this._factoryBindInfo.FactoryType, container, InjectUtil.CreateArgListExplicit<IProvider, InjectContext>(provider, new InjectContext(container, typeof(TContract))), null, base.BindInfo.ContextInfo)));
		}

		// Token: 0x04000041 RID: 65
		private readonly FactoryBindInfo _factoryBindInfo;
	}
}
