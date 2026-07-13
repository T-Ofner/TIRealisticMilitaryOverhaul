using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x0200007D RID: 125
	public class KeyedFactory<TBase, TKey> : KeyedFactoryBase<TBase, TKey>
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00008E99 File Offset: 0x00007099
		protected override IEnumerable<Type> ProvidedTypes
		{
			get
			{
				return new Type[0];
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00008EA4 File Offset: 0x000070A4
		public virtual TBase Create(TKey key)
		{
			Type typeForKey = base.GetTypeForKey(key);
			return (TBase)((object)base.Container.Instantiate(typeForKey));
		}
	}
}
