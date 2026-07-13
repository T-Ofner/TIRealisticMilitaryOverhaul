using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200010B RID: 267
	public class SubContainerCreatorByMethod : ISubContainerCreator
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x0000FFCF File Offset: 0x0000E1CF
		public SubContainerCreatorByMethod(DiContainer container, Action<DiContainer> installMethod)
		{
			this._installMethod = installMethod;
			this._container = container;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0000FFE8 File Offset: 0x0000E1E8
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			DiContainer diContainer = this._container.CreateSubContainer();
			this._installMethod(diContainer);
			diContainer.ResolveDependencyRoots();
			diContainer.FlushInjectQueue();
			if (diContainer.IsValidating)
			{
				diContainer.ValidateValidatables();
			}
			return diContainer;
		}

		// Token: 0x04000159 RID: 345
		private readonly Action<DiContainer> _installMethod;

		// Token: 0x0400015A RID: 346
		private readonly DiContainer _container;
	}
}
