using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000D1 RID: 209
	public abstract class AddToGameObjectComponentProviderBase : IProvider
	{
		// Token: 0x06000565 RID: 1381 RVA: 0x0000EB84 File Offset: 0x0000CD84
		public AddToGameObjectComponentProviderBase(DiContainer container, Type componentType, object concreteIdentifier, List<TypeValuePair> extraArguments)
		{
			Assert.That(componentType.DerivesFrom<Component>());
			this._concreteIdentifier = concreteIdentifier;
			this._extraArguments = extraArguments;
			this._componentType = componentType;
			this._container = container;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		protected DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0000EBBC File Offset: 0x0000CDBC
		protected Type ComponentType
		{
			get
			{
				return this._componentType;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0000EBC4 File Offset: 0x0000CDC4
		protected object ConcreteIdentifier
		{
			get
			{
				return this._concreteIdentifier;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000569 RID: 1385
		protected abstract bool ShouldToggleActive { get; }

		// Token: 0x0600056A RID: 1386 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		public Type GetInstanceType(InjectContext context)
		{
			return this._componentType;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			GameObject gameObj = this.GetGameObject(context);
			bool wasActive = gameObj.activeSelf;
			if (wasActive && this.ShouldToggleActive)
			{
				gameObj.SetActive(false);
			}
			object instance;
			if (!this._container.IsValidating || DiContainer.CanCreateOrInjectDuringValidation(this._componentType))
			{
				if (this._componentType == typeof(Transform))
				{
					instance = gameObj.transform;
				}
				else
				{
					instance = gameObj.AddComponent(this._componentType);
				}
				Assert.IsNotNull(instance);
			}
			else
			{
				instance = new ValidationMarker(this._componentType);
			}
			yield return new List<object> { instance };
			try
			{
				InjectArgs injectArgs = new InjectArgs
				{
					ExtraArgs = this._extraArguments.Concat<TypeValuePair>(args).ToList<TypeValuePair>(),
					Context = context,
					ConcreteIdentifier = this._concreteIdentifier
				};
				this._container.InjectExplicit(instance, this._componentType, injectArgs);
				yield break;
			}
			finally
			{
				if (wasActive && this.ShouldToggleActive)
				{
					gameObj.SetActive(true);
				}
			}
			yield break;
		}

		// Token: 0x0600056C RID: 1388
		protected abstract GameObject GetGameObject(InjectContext context);

		// Token: 0x040000DC RID: 220
		private readonly object _concreteIdentifier;

		// Token: 0x040000DD RID: 221
		private readonly Type _componentType;

		// Token: 0x040000DE RID: 222
		private readonly DiContainer _container;

		// Token: 0x040000DF RID: 223
		private readonly List<TypeValuePair> _extraArguments;
	}
}
