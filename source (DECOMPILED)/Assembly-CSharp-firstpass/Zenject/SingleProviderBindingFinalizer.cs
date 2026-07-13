using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000068 RID: 104
	public class SingleProviderBindingFinalizer : ProviderBindingFinalizer
	{
		// Token: 0x060002DB RID: 731 RVA: 0x000082B0 File Offset: 0x000064B0
		public SingleProviderBindingFinalizer(BindInfo bindInfo, Func<DiContainer, Type, IProvider> providerFactory)
			: base(bindInfo)
		{
			this._providerFactory = providerFactory;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000082C0 File Offset: 0x000064C0
		protected override void OnFinalizeBinding(DiContainer container)
		{
			if (base.BindInfo.ToChoice == ToChoices.Self)
			{
				Assert.IsEmpty<Type>(base.BindInfo.ToTypes);
				base.RegisterProviderPerContract(container, this._providerFactory);
				return;
			}
			if (!base.BindInfo.ToTypes.IsEmpty<Type>())
			{
				base.RegisterProvidersForAllContractsPerConcreteType(container, base.BindInfo.ToTypes, this._providerFactory);
			}
		}

		// Token: 0x0400005A RID: 90
		private readonly Func<DiContainer, Type, IProvider> _providerFactory;
	}
}
