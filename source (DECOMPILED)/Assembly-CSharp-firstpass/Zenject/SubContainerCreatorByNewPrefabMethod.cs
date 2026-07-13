using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000114 RID: 276
	public class SubContainerCreatorByNewPrefabMethod : SubContainerCreatorByNewPrefabDynamicContext
	{
		// Token: 0x06000633 RID: 1587 RVA: 0x00010614 File Offset: 0x0000E814
		public SubContainerCreatorByNewPrefabMethod(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo, Action<DiContainer> installerMethod)
			: base(container, prefabProvider, gameObjectBindInfo)
		{
			this._installerMethod = installerMethod;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00010627 File Offset: 0x0000E827
		protected override void AddInstallers(List<TypeValuePair> args, GameObjectContext context)
		{
			Assert.That(args.IsEmpty<TypeValuePair>());
			context.AddNormalInstaller(new ActionInstaller(this._installerMethod));
		}

		// Token: 0x0400016D RID: 365
		private readonly Action<DiContainer> _installerMethod;
	}
}
