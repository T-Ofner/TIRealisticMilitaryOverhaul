using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000100 RID: 256
	public class SingletonMarkRegistry
	{
		// Token: 0x060005F9 RID: 1529 RVA: 0x0000F88B File Offset: 0x0000DA8B
		public SingletonTypes? TryGetSingletonType<T>()
		{
			return this.TryGetSingletonType(typeof(T));
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0000F89D File Offset: 0x0000DA9D
		public SingletonTypes? TryGetSingletonType(Type type)
		{
			return this.TryGetSingletonType(type, null);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0000F8A7 File Offset: 0x0000DAA7
		public SingletonTypes? TryGetSingletonType(Type type, object concreteIdentifier)
		{
			return this.TryGetSingletonType(new SingletonId(type, concreteIdentifier));
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0000F8B8 File Offset: 0x0000DAB8
		public SingletonTypes? TryGetSingletonType(SingletonId id)
		{
			SingletonTypes singletonTypes;
			if (this._singletonTypes.TryGetValue(id, out singletonTypes))
			{
				return new SingletonTypes?(singletonTypes);
			}
			return null;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0000F8E5 File Offset: 0x0000DAE5
		public void MarkSingleton(Type type, object concreteIdentifier, SingletonTypes singletonType)
		{
			this.MarkSingleton(new SingletonId(type, concreteIdentifier), singletonType);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
		public void MarkSingleton(SingletonId id, SingletonTypes type)
		{
			SingletonTypes singletonTypes;
			if (this._singletonTypes.TryGetValue(id, out singletonTypes))
			{
				if (singletonTypes != type)
				{
					throw Assert.CreateException("Cannot use both '{0}' and '{1}' for the same type/concreteIdentifier!", new object[] { singletonTypes, type });
				}
			}
			else
			{
				this._singletonTypes.Add(id, type);
			}
		}

		// Token: 0x04000128 RID: 296
		private readonly Dictionary<SingletonId, SingletonTypes> _singletonTypes = new Dictionary<SingletonId, SingletonTypes>();
	}
}
