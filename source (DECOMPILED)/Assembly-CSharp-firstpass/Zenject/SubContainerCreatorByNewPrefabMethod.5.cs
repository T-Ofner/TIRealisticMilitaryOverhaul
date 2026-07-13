using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000118 RID: 280
	public class SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3, TParam4> : SubContainerCreatorByNewPrefabDynamicContext
	{
		// Token: 0x0600063B RID: 1595 RVA: 0x0001081C File Offset: 0x0000EA1C
		public SubContainerCreatorByNewPrefabMethod(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo, global::ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4> installerMethod)
			: base(container, prefabProvider, gameObjectBindInfo)
		{
			this._installerMethod = installerMethod;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00010830 File Offset: 0x0000EA30
		protected override void AddInstallers(List<TypeValuePair> args, GameObjectContext context)
		{
			Assert.IsEqual(args.Count, 4);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			Assert.That(args[3].Type.DerivesFromOrEqual<TParam4>());
			context.AddNormalInstaller(new ActionInstaller(delegate(DiContainer subContainer)
			{
				this._installerMethod(subContainer, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value));
			}));
		}

		// Token: 0x04000171 RID: 369
		private readonly global::ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4> _installerMethod;
	}
}
