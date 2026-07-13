using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000116 RID: 278
	public class SubContainerCreatorByNewPrefabMethod<TParam1, TParam2> : SubContainerCreatorByNewPrefabDynamicContext
	{
		// Token: 0x06000637 RID: 1591 RVA: 0x000106C6 File Offset: 0x0000E8C6
		public SubContainerCreatorByNewPrefabMethod(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo, Action<DiContainer, TParam1, TParam2> installerMethod)
			: base(container, prefabProvider, gameObjectBindInfo)
		{
			this._installerMethod = installerMethod;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000106DC File Offset: 0x0000E8DC
		protected override void AddInstallers(List<TypeValuePair> args, GameObjectContext context)
		{
			Assert.IsEqual(args.Count, 2);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			context.AddNormalInstaller(new ActionInstaller(delegate(DiContainer subContainer)
			{
				this._installerMethod(subContainer, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value));
			}));
		}

		// Token: 0x0400016F RID: 367
		private readonly Action<DiContainer, TParam1, TParam2> _installerMethod;
	}
}
