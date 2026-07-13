using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200010E RID: 270
	public class SubContainerCreatorByMethod<TParam1, TParam2, TParam3> : ISubContainerCreator
	{
		// Token: 0x06000626 RID: 1574 RVA: 0x0001017C File Offset: 0x0000E37C
		public SubContainerCreatorByMethod(DiContainer container, Action<DiContainer, TParam1, TParam2, TParam3> installMethod)
		{
			this._installMethod = installMethod;
			this._container = container;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00010194 File Offset: 0x0000E394
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context)
		{
			Assert.IsEqual(args.Count, 3);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			DiContainer diContainer = this._container.CreateSubContainer();
			this._installMethod(diContainer, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value));
			diContainer.ResolveDependencyRoots();
			diContainer.FlushInjectQueue();
			if (diContainer.IsValidating)
			{
				diContainer.ValidateValidatables();
			}
			return diContainer;
		}

		// Token: 0x0400015F RID: 351
		private readonly Action<DiContainer, TParam1, TParam2, TParam3> _installMethod;

		// Token: 0x04000160 RID: 352
		private readonly DiContainer _container;
	}
}
