using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000110 RID: 272
	public class SubContainerCreatorByMethod<TParam1, TParam2, TParam3, TParam4, TParam5> : ISubContainerCreator
	{
		// Token: 0x0600062A RID: 1578 RVA: 0x0001036A File Offset: 0x0000E56A
		public SubContainerCreatorByMethod(DiContainer container, global::ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5> installMethod)
		{
			this._installMethod = installMethod;
			this._container = container;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00010380 File Offset: 0x0000E580
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context)
		{
			Assert.IsEqual(args.Count, 5);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			Assert.That(args[3].Type.DerivesFromOrEqual<TParam4>());
			Assert.That(args[4].Type.DerivesFromOrEqual<TParam5>());
			DiContainer diContainer = this._container.CreateSubContainer();
			this._installMethod(diContainer, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value), (TParam5)((object)args[4].Value));
			diContainer.ResolveDependencyRoots();
			diContainer.FlushInjectQueue();
			if (diContainer.IsValidating)
			{
				diContainer.ValidateValidatables();
			}
			return diContainer;
		}

		// Token: 0x04000163 RID: 355
		private readonly global::ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5> _installMethod;

		// Token: 0x04000164 RID: 356
		private readonly DiContainer _container;
	}
}
