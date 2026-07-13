using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x0200007E RID: 126
	public class KeyedFactory<TBase, TKey, TParam1> : KeyedFactoryBase<TBase, TKey>
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00008ED2 File Offset: 0x000070D2
		protected override IEnumerable<Type> ProvidedTypes
		{
			get
			{
				return new Type[] { typeof(TParam1) };
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00008EE7 File Offset: 0x000070E7
		public virtual TBase Create(TKey key, TParam1 param1)
		{
			return (TBase)((object)base.Container.InstantiateExplicit(base.GetTypeForKey(key), new List<TypeValuePair> { InjectUtil.CreateTypePair<TParam1>(param1) }));
		}
	}
}
