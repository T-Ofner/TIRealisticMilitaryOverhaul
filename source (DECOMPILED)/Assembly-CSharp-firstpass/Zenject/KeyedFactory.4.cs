using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x02000080 RID: 128
	public class KeyedFactory<TBase, TKey, TParam1, TParam2, TParam3> : KeyedFactoryBase<TBase, TKey>
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00008F79 File Offset: 0x00007179
		protected override IEnumerable<Type> ProvidedTypes
		{
			get
			{
				return new Type[]
				{
					typeof(TParam1),
					typeof(TParam2),
					typeof(TParam3)
				};
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00008FA8 File Offset: 0x000071A8
		public virtual TBase Create(TKey key, TParam1 param1, TParam2 param2, TParam3 param3)
		{
			return (TBase)((object)base.Container.InstantiateExplicit(base.GetTypeForKey(key), new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3)
			}));
		}
	}
}
