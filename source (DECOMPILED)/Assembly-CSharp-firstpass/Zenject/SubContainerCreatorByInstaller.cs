using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200010A RID: 266
	public class SubContainerCreatorByInstaller : ISubContainerCreator
	{
		// Token: 0x0600061D RID: 1565 RVA: 0x0000FF35 File Offset: 0x0000E135
		public SubContainerCreatorByInstaller(DiContainer container, Type installerType, List<TypeValuePair> extraArgs)
		{
			this._installerType = installerType;
			this._container = container;
			this._extraArgs = extraArgs;
			Assert.That(installerType.DerivesFrom<InstallerBase>(), "Invalid installer type given during bind command.  Expected type '{0}' to derive from 'Installer<>'", installerType);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0000FF63 File Offset: 0x0000E163
		public SubContainerCreatorByInstaller(DiContainer container, Type installerType)
			: this(container, installerType, new List<TypeValuePair>())
		{
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0000FF74 File Offset: 0x0000E174
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context)
		{
			DiContainer diContainer = this._container.CreateSubContainer();
			((InstallerBase)diContainer.InstantiateExplicit(this._installerType, args.Concat<TypeValuePair>(this._extraArgs).ToList<TypeValuePair>())).InstallBindings();
			diContainer.ResolveDependencyRoots();
			diContainer.FlushInjectQueue();
			if (diContainer.IsValidating)
			{
				diContainer.ValidateValidatables();
			}
			return diContainer;
		}

		// Token: 0x04000156 RID: 342
		private readonly Type _installerType;

		// Token: 0x04000157 RID: 343
		private readonly DiContainer _container;

		// Token: 0x04000158 RID: 344
		private readonly List<TypeValuePair> _extraArgs;
	}
}
