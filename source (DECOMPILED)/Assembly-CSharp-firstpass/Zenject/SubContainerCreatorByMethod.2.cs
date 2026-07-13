using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200010C RID: 268
	public class SubContainerCreatorByMethod<TParam1> : ISubContainerCreator
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x0001002E File Offset: 0x0000E22E
		public SubContainerCreatorByMethod(DiContainer container, Action<DiContainer, TParam1> installMethod)
		{
			this._installMethod = installMethod;
			this._container = container;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00010044 File Offset: 0x0000E244
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context)
		{
			Assert.IsEqual(args.Count, 1);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			DiContainer diContainer = this._container.CreateSubContainer();
			this._installMethod(diContainer, (TParam1)((object)args[0].Value));
			diContainer.ResolveDependencyRoots();
			diContainer.FlushInjectQueue();
			if (diContainer.IsValidating)
			{
				diContainer.ValidateValidatables();
			}
			return diContainer;
		}

		// Token: 0x0400015B RID: 347
		private readonly Action<DiContainer, TParam1> _installMethod;

		// Token: 0x0400015C RID: 348
		private readonly DiContainer _container;
	}
}
