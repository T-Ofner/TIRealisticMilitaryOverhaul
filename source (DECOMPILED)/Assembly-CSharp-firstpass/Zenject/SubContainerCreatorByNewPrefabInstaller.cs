using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000113 RID: 275
	public class SubContainerCreatorByNewPrefabInstaller : SubContainerCreatorByNewPrefabDynamicContext
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x000105AE File Offset: 0x0000E7AE
		public SubContainerCreatorByNewPrefabInstaller(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo, Type installerType, List<TypeValuePair> extraArgs)
			: base(container, prefabProvider, gameObjectBindInfo)
		{
			this._installerType = installerType;
			this._extraArgs = extraArgs;
			Assert.That(installerType.DerivesFrom<InstallerBase>(), "Invalid installer type given during bind command.  Expected type '{0}' to derive from 'Installer<>'", installerType);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000105DC File Offset: 0x0000E7DC
		protected override void AddInstallers(List<TypeValuePair> args, GameObjectContext context)
		{
			context.AddNormalInstaller(new ActionInstaller(delegate(DiContainer subContainer)
			{
				((InstallerBase)subContainer.InstantiateExplicit(this._installerType, args.Concat<TypeValuePair>(this._extraArgs).ToList<TypeValuePair>())).InstallBindings();
			}));
		}

		// Token: 0x0400016B RID: 363
		private readonly Type _installerType;

		// Token: 0x0400016C RID: 364
		private readonly List<TypeValuePair> _extraArgs;
	}
}
