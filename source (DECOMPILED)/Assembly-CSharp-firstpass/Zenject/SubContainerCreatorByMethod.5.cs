using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x0200010F RID: 271
	public class SubContainerCreatorByMethod<TParam1, TParam2, TParam3, TParam4> : ISubContainerCreator
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x0001025F File Offset: 0x0000E45F
		public SubContainerCreatorByMethod(DiContainer container, global::ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4> installMethod)
		{
			this._installMethod = installMethod;
			this._container = container;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00010278 File Offset: 0x0000E478
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context)
		{
			Assert.IsEqual(args.Count, 4);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			Assert.That(args[3].Type.DerivesFromOrEqual<TParam4>());
			DiContainer diContainer = this._container.CreateSubContainer();
			this._installMethod(diContainer, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value));
			diContainer.ResolveDependencyRoots();
			diContainer.FlushInjectQueue();
			if (diContainer.IsValidating)
			{
				diContainer.ValidateValidatables();
			}
			return diContainer;
		}

		// Token: 0x04000161 RID: 353
		private readonly global::ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4> _installMethod;

		// Token: 0x04000162 RID: 354
		private readonly DiContainer _container;
	}
}
