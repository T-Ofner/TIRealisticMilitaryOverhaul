using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200010D RID: 269
	public class SubContainerCreatorByMethod<TParam1, TParam2> : ISubContainerCreator
	{
		// Token: 0x06000624 RID: 1572 RVA: 0x000100C1 File Offset: 0x0000E2C1
		public SubContainerCreatorByMethod(DiContainer container, Action<DiContainer, TParam1, TParam2> installMethod)
		{
			this._installMethod = installMethod;
			this._container = container;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000100D8 File Offset: 0x0000E2D8
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context)
		{
			Assert.IsEqual(args.Count, 2);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			DiContainer diContainer = this._container.CreateSubContainer();
			this._installMethod(diContainer, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value));
			diContainer.ResolveDependencyRoots();
			diContainer.FlushInjectQueue();
			if (diContainer.IsValidating)
			{
				diContainer.ValidateValidatables();
			}
			return diContainer;
		}

		// Token: 0x0400015D RID: 349
		private readonly Action<DiContainer, TParam1, TParam2> _installMethod;

		// Token: 0x0400015E RID: 350
		private readonly DiContainer _container;
	}
}
