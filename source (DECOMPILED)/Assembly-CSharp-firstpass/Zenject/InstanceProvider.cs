using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000E7 RID: 231
	public class InstanceProvider : IProvider
	{
		// Token: 0x060005AD RID: 1453 RVA: 0x0000F179 File Offset: 0x0000D379
		public InstanceProvider(Type instanceType, object instance, DiContainer container)
		{
			this._instanceType = instanceType;
			this._instance = instance;
			this._container = container;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0000F196 File Offset: 0x0000D396
		public Type GetInstanceType(InjectContext context)
		{
			return this._instanceType;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0000F19E File Offset: 0x0000D39E
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			Assert.That(this._instanceType.DerivesFromOrEqual(context.MemberType));
			yield return new List<object> { this._instance };
			this._container.LazyInject<object>(this._instance);
			yield break;
		}

		// Token: 0x040000FA RID: 250
		private readonly object _instance;

		// Token: 0x040000FB RID: 251
		private readonly Type _instanceType;

		// Token: 0x040000FC RID: 252
		private readonly DiContainer _container;
	}
}
