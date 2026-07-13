using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000117 RID: 279
	public class SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3> : SubContainerCreatorByNewPrefabDynamicContext
	{
		// Token: 0x06000639 RID: 1593 RVA: 0x00010765 File Offset: 0x0000E965
		public SubContainerCreatorByNewPrefabMethod(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo, Action<DiContainer, TParam1, TParam2, TParam3> installerMethod)
			: base(container, prefabProvider, gameObjectBindInfo)
		{
			this._installerMethod = installerMethod;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00010778 File Offset: 0x0000E978
		protected override void AddInstallers(List<TypeValuePair> args, GameObjectContext context)
		{
			Assert.IsEqual(args.Count, 3);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			context.AddNormalInstaller(new ActionInstaller(delegate(DiContainer subContainer)
			{
				this._installerMethod(subContainer, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value));
			}));
		}

		// Token: 0x04000170 RID: 368
		private readonly Action<DiContainer, TParam1, TParam2, TParam3> _installerMethod;
	}
}
