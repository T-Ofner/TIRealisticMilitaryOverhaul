using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000F9 RID: 249
	public class ResolveProvider : IProvider
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x0000F531 File Offset: 0x0000D731
		public ResolveProvider(Type contractType, DiContainer container, object identifier, bool isOptional, InjectSources source)
		{
			this._contractType = contractType;
			this._identifier = identifier;
			this._container = container;
			this._isOptional = isOptional;
			this._source = source;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0000F55E File Offset: 0x0000D75E
		public Type GetInstanceType(InjectContext context)
		{
			return this._contractType;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0000F566 File Offset: 0x0000D766
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			Assert.That(this._contractType.DerivesFromOrEqual(context.MemberType));
			yield return this._container.ResolveAll(this.GetSubContext(context)).Cast<object>().ToList<object>();
			yield break;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0000F583 File Offset: 0x0000D783
		private InjectContext GetSubContext(InjectContext parent)
		{
			InjectContext injectContext = parent.CreateSubContext(this._contractType, this._identifier);
			injectContext.SourceType = this._source;
			injectContext.Optional = this._isOptional;
			return injectContext;
		}

		// Token: 0x04000113 RID: 275
		private readonly object _identifier;

		// Token: 0x04000114 RID: 276
		private readonly DiContainer _container;

		// Token: 0x04000115 RID: 277
		private readonly Type _contractType;

		// Token: 0x04000116 RID: 278
		private readonly bool _isOptional;

		// Token: 0x04000117 RID: 279
		private readonly InjectSources _source;
	}
}
