using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x020000D5 RID: 213
	public abstract class FactoryProviderBase<TValue, TFactory> : IProvider where TFactory : IFactory
	{
		// Token: 0x06000576 RID: 1398 RVA: 0x0000ECD3 File Offset: 0x0000CED3
		public FactoryProviderBase(DiContainer container, List<TypeValuePair> factoryArgs)
		{
			this.Container = container;
			this._factoryArgs = factoryArgs;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0000ECE9 File Offset: 0x0000CEE9
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0000ECF1 File Offset: 0x0000CEF1
		private protected DiContainer Container { protected get; private set; }

		// Token: 0x06000579 RID: 1401 RVA: 0x0000ECFA File Offset: 0x0000CEFA
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x0600057A RID: 1402
		public abstract IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args);

		// Token: 0x0600057B RID: 1403 RVA: 0x0000ED06 File Offset: 0x0000CF06
		protected object CreateFactory()
		{
			if (this._factory == null)
			{
				this._factory = this.Container.InstantiateExplicit(typeof(TFactory), this._factoryArgs);
			}
			return this._factory;
		}

		// Token: 0x040000E5 RID: 229
		private readonly List<TypeValuePair> _factoryArgs;

		// Token: 0x040000E6 RID: 230
		private object _factory;
	}
}
