using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x02000081 RID: 129
	public class KeyedFactory<TBase, TKey, TParam1, TParam2, TParam3, TParam4> : KeyedFactoryBase<TBase, TKey>
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00008FFE File Offset: 0x000071FE
		protected override IEnumerable<Type> ProvidedTypes
		{
			get
			{
				return new Type[]
				{
					typeof(TParam1),
					typeof(TParam2),
					typeof(TParam3),
					typeof(TParam4)
				};
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000903C File Offset: 0x0000723C
		public virtual TBase Create(TKey key, TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4)
		{
			return (TBase)((object)base.Container.InstantiateExplicit(base.GetTypeForKey(key), new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3),
				InjectUtil.CreateTypePair<TParam4>(param4)
			}));
		}
	}
}
