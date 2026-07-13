using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x0200007C RID: 124
	public abstract class KeyedFactoryBase<TBase, TKey> : IValidatable
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00008CFD File Offset: 0x00006EFD
		protected DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600030C RID: 780
		protected abstract IEnumerable<Type> ProvidedTypes { get; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00008D05 File Offset: 0x00006F05
		public ICollection<TKey> Keys
		{
			get
			{
				return this._typeMap.Keys;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00008D12 File Offset: 0x00006F12
		protected Dictionary<TKey, Type> TypeMap
		{
			get
			{
				return this._typeMap;
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00008D1C File Offset: 0x00006F1C
		[Inject]
		public void Initialize()
		{
			Assert.That(this._fallbackType == null || this._fallbackType.DerivesFromOrEqual<TBase>(), "Expected fallback type '{0}' to derive from '{1}'", this._fallbackType, typeof(TBase));
			this._typeMap = this._typePairs.ToDictionary<ValuePair<TKey, Type>, TKey, Type>((ValuePair<TKey, Type> x) => x.First, (ValuePair<TKey, Type> x) => x.Second);
			this._typePairs.Clear();
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00008DB9 File Offset: 0x00006FB9
		public bool HasKey(TKey key)
		{
			return this._typeMap.ContainsKey(key);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00008DC8 File Offset: 0x00006FC8
		protected Type GetTypeForKey(TKey key)
		{
			Type type;
			if (!this._typeMap.TryGetValue(key, out type))
			{
				Assert.IsNotNull(this._fallbackType, "Could not find instance for key '{0}'", key);
				return this._fallbackType;
			}
			return type;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00008E04 File Offset: 0x00007004
		public virtual void Validate()
		{
			foreach (Type type in this._typeMap.Values)
			{
				this.Container.InstantiateExplicit(type, ValidationUtil.CreateDefaultArgs(this.ProvidedTypes.ToArray<Type>()));
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00008E74 File Offset: 0x00007074
		protected static ConditionCopyNonLazyBinder AddBindingInternal<TDerived>(DiContainer container, TKey key) where TDerived : TBase
		{
			return container.Bind<ValuePair<TKey, Type>>().FromInstance(ValuePair.New<TKey, Type>(key, typeof(TDerived)));
		}

		// Token: 0x04000069 RID: 105
		[Inject]
		private readonly DiContainer _container;

		// Token: 0x0400006A RID: 106
		[InjectOptional]
		private readonly List<ValuePair<TKey, Type>> _typePairs;

		// Token: 0x0400006B RID: 107
		private Dictionary<TKey, Type> _typeMap;

		// Token: 0x0400006C RID: 108
		[InjectOptional]
		private readonly Type _fallbackType;
	}
}
