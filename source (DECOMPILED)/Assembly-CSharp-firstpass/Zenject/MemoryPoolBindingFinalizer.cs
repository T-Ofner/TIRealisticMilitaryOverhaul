using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200004A RID: 74
	public class MemoryPoolBindingFinalizer<TContract> : ProviderBindingFinalizer
	{
		// Token: 0x06000214 RID: 532 RVA: 0x0000615A File Offset: 0x0000435A
		public MemoryPoolBindingFinalizer(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, MemoryPoolBindInfo poolBindInfo)
			: base(bindInfo)
		{
			Assert.That(factoryBindInfo.FactoryType.DerivesFrom<IMemoryPool>());
			this._factoryBindInfo = factoryBindInfo;
			this._poolBindInfo = poolBindInfo;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00006184 File Offset: 0x00004384
		protected override void OnFinalizeBinding(DiContainer container)
		{
			FactoryProviderWrapper<TContract> factoryProviderWrapper = new FactoryProviderWrapper<TContract>(this._factoryBindInfo.ProviderFunc(container), new InjectContext(container, typeof(TContract)));
			MemoryPoolSettings memoryPoolSettings = new MemoryPoolSettings
			{
				InitialSize = this._poolBindInfo.InitialSize,
				ExpandMethod = this._poolBindInfo.ExpandMethod
			};
			base.RegisterProviderForAllContracts(container, new CachedProvider(new TransientProvider(this._factoryBindInfo.FactoryType, container, InjectUtil.CreateArgListExplicit<FactoryProviderWrapper<TContract>, MemoryPoolSettings>(factoryProviderWrapper, memoryPoolSettings), null, base.BindInfo.ContextInfo)));
		}

		// Token: 0x04000042 RID: 66
		private readonly MemoryPoolBindInfo _poolBindInfo;

		// Token: 0x04000043 RID: 67
		private readonly FactoryBindInfo _factoryBindInfo;
	}
}
