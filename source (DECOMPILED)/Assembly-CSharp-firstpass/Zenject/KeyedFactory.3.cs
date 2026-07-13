using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x0200007F RID: 127
	public class KeyedFactory<TBase, TKey, TParam1, TParam2> : KeyedFactoryBase<TBase, TKey>
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00008F19 File Offset: 0x00007119
		protected override IEnumerable<Type> ProvidedTypes
		{
			get
			{
				return new Type[]
				{
					typeof(TParam1),
					typeof(TParam2)
				};
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00008F3B File Offset: 0x0000713B
		public virtual TBase Create(TKey key, TParam1 param1, TParam2 param2)
		{
			return (TBase)((object)base.Container.InstantiateExplicit(base.GetTypeForKey(key), new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2)
			}));
		}
	}
}
