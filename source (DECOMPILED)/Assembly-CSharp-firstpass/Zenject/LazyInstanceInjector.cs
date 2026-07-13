using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000CC RID: 204
	public class LazyInstanceInjector
	{
		// Token: 0x06000550 RID: 1360 RVA: 0x0000E9A8 File Offset: 0x0000CBA8
		public LazyInstanceInjector(DiContainer container)
		{
			this._container = container;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0000E9C2 File Offset: 0x0000CBC2
		public IEnumerable<object> Instances
		{
			get
			{
				return this._instancesToInject;
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0000E9CA File Offset: 0x0000CBCA
		public void AddInstance(object instance)
		{
			this._instancesToInject.Add(instance);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0000E9D9 File Offset: 0x0000CBD9
		public void AddInstances(IEnumerable<object> instances)
		{
			this._instancesToInject.UnionWith(instances);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0000E9E7 File Offset: 0x0000CBE7
		public void LazyInject(object instance)
		{
			if (this._instancesToInject.Remove(instance))
			{
				this._container.Inject(instance);
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0000EA04 File Offset: 0x0000CC04
		public void LazyInjectAll()
		{
			List<object> list = new List<object>();
			while (!this._instancesToInject.IsEmpty<object>())
			{
				list.Clear();
				list.AddRange(this._instancesToInject);
				this._instancesToInject.Clear();
				foreach (object obj in list)
				{
					this._container.Inject(obj);
				}
			}
		}

		// Token: 0x040000D1 RID: 209
		private readonly DiContainer _container;

		// Token: 0x040000D2 RID: 210
		private readonly HashSet<object> _instancesToInject = new HashSet<object>();
	}
}
