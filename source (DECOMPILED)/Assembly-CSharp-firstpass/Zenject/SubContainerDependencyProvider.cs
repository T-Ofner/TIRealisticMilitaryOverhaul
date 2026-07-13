using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200011C RID: 284
	public class SubContainerDependencyProvider : IProvider
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x00010BDE File Offset: 0x0000EDDE
		public SubContainerDependencyProvider(Type dependencyType, object identifier, ISubContainerCreator subContainerCreator)
		{
			this._subContainerCreator = subContainerCreator;
			this._dependencyType = dependencyType;
			this._identifier = identifier;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00010BFB File Offset: 0x0000EDFB
		public Type GetInstanceType(InjectContext context)
		{
			return this._dependencyType;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00010C03 File Offset: 0x0000EE03
		private InjectContext CreateSubContext(InjectContext parent, DiContainer subContainer)
		{
			InjectContext injectContext = parent.CreateSubContext(this._dependencyType, this._identifier);
			injectContext.Container = subContainer;
			injectContext.SourceType = InjectSources.Local;
			return injectContext;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00010C25 File Offset: 0x0000EE25
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			DiContainer diContainer = this._subContainerCreator.CreateSubContainer(args, context);
			InjectContext injectContext = this.CreateSubContext(context, diContainer);
			yield return diContainer.ResolveAll(injectContext).Cast<object>().ToList<object>();
			yield break;
		}

		// Token: 0x0400017A RID: 378
		private readonly ISubContainerCreator _subContainerCreator;

		// Token: 0x0400017B RID: 379
		private readonly Type _dependencyType;

		// Token: 0x0400017C RID: 380
		private readonly object _identifier;
	}
}
