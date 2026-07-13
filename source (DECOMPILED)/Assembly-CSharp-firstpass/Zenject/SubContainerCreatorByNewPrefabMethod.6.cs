using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000119 RID: 281
	public class SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3, TParam4, TParam5> : SubContainerCreatorByNewPrefabDynamicContext
	{
		// Token: 0x0600063D RID: 1597 RVA: 0x000108EF File Offset: 0x0000EAEF
		public SubContainerCreatorByNewPrefabMethod(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo, global::ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5> installerMethod)
			: base(container, prefabProvider, gameObjectBindInfo)
		{
			this._installerMethod = installerMethod;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00010904 File Offset: 0x0000EB04
		protected override void AddInstallers(List<TypeValuePair> args, GameObjectContext context)
		{
			Assert.IsEqual(args.Count, 5);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			Assert.That(args[3].Type.DerivesFromOrEqual<TParam4>());
			Assert.That(args[4].Type.DerivesFromOrEqual<TParam5>());
			context.AddNormalInstaller(new ActionInstaller(delegate(DiContainer subContainer)
			{
				this._installerMethod(subContainer, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value), (TParam5)((object)args[4].Value));
			}));
		}

		// Token: 0x04000172 RID: 370
		private readonly global::ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5> _installerMethod;
	}
}
