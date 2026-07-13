using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000115 RID: 277
	public class SubContainerCreatorByNewPrefabMethod<TParam1> : SubContainerCreatorByNewPrefabDynamicContext
	{
		// Token: 0x06000635 RID: 1589 RVA: 0x00010645 File Offset: 0x0000E845
		public SubContainerCreatorByNewPrefabMethod(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo, Action<DiContainer, TParam1> installerMethod)
			: base(container, prefabProvider, gameObjectBindInfo)
		{
			this._installerMethod = installerMethod;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00010658 File Offset: 0x0000E858
		protected override void AddInstallers(List<TypeValuePair> args, GameObjectContext context)
		{
			Assert.IsEqual(args.Count, 1);
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			context.AddNormalInstaller(new ActionInstaller(delegate(DiContainer subContainer)
			{
				this._installerMethod(subContainer, (TParam1)((object)args[0].Value));
			}));
		}

		// Token: 0x0400016E RID: 366
		private readonly Action<DiContainer, TParam1> _installerMethod;
	}
}
