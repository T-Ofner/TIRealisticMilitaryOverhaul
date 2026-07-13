using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000CF RID: 207
	public class AddToExistingGameObjectComponentProvider : AddToGameObjectComponentProviderBase
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x0000EB33 File Offset: 0x0000CD33
		public AddToExistingGameObjectComponentProvider(GameObject gameObject, DiContainer container, Type componentType, object concreteIdentifier, List<TypeValuePair> extraArguments)
			: base(container, componentType, concreteIdentifier, extraArguments)
		{
			this._gameObject = gameObject;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0000EB48 File Offset: 0x0000CD48
		protected override bool ShouldToggleActive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0000EB4B File Offset: 0x0000CD4B
		protected override GameObject GetGameObject(InjectContext context)
		{
			return this._gameObject;
		}

		// Token: 0x040000DA RID: 218
		private readonly GameObject _gameObject;
	}
}
