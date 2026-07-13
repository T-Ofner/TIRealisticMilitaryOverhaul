using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200011B RID: 283
	public class SubContainerCreatorCached : ISubContainerCreator
	{
		// Token: 0x06000643 RID: 1603 RVA: 0x00010B63 File Offset: 0x0000ED63
		public SubContainerCreatorCached(ISubContainerCreator subCreator)
		{
			this._subCreator = subCreator;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00010B74 File Offset: 0x0000ED74
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext context)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			if (this._subContainer == null)
			{
				Assert.That(!this._isLookingUp, "Found unresolvable circular dependency when looking up sub container!  Object graph: {0}", context.GetObjectGraphString());
				this._isLookingUp = true;
				this._subContainer = this._subCreator.CreateSubContainer(new List<TypeValuePair>(), context);
				this._isLookingUp = false;
				Assert.IsNotNull(this._subContainer);
			}
			return this._subContainer;
		}

		// Token: 0x04000177 RID: 375
		private readonly ISubContainerCreator _subCreator;

		// Token: 0x04000178 RID: 376
		private bool _isLookingUp;

		// Token: 0x04000179 RID: 377
		private DiContainer _subContainer;
	}
}
