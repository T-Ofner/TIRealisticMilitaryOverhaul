using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000CE RID: 206
	public class AddToCurrentGameObjectComponentProvider : IProvider
	{
		// Token: 0x06000559 RID: 1369 RVA: 0x0000EAC6 File Offset: 0x0000CCC6
		public AddToCurrentGameObjectComponentProvider(DiContainer container, Type componentType, object concreteIdentifier, List<TypeValuePair> extraArguments)
		{
			Assert.That(componentType.DerivesFrom<Component>());
			this._concreteIdentifier = concreteIdentifier;
			this._extraArguments = extraArguments;
			this._componentType = componentType;
			this._container = container;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0000EAF6 File Offset: 0x0000CCF6
		protected DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0000EAFE File Offset: 0x0000CCFE
		protected Type ComponentType
		{
			get
			{
				return this._componentType;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0000EB06 File Offset: 0x0000CD06
		protected object ConcreteIdentifier
		{
			get
			{
				return this._concreteIdentifier;
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0000EB0E File Offset: 0x0000CD0E
		public Type GetInstanceType(InjectContext context)
		{
			return this._componentType;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0000EB16 File Offset: 0x0000CD16
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			Assert.That(context.ObjectType.DerivesFrom<Component>(), "Object '{0}' can only be injected into MonoBehaviour's since it was bound with 'FromNewComponentSibling'. Attempted to inject into non-MonoBehaviour '{1}'", context.MemberType, context.ObjectType);
			object instance;
			if (!this._container.IsValidating || DiContainer.CanCreateOrInjectDuringValidation(this._componentType))
			{
				GameObject gameObject = ((Component)context.ObjectInstance).gameObject;
				instance = gameObject.GetComponent(this._componentType);
				if (instance != null)
				{
					yield return new List<object> { instance };
					yield break;
				}
				instance = gameObject.AddComponent(this._componentType);
			}
			else
			{
				instance = new ValidationMarker(this._componentType);
			}
			yield return new List<object> { instance };
			InjectArgs injectArgs = new InjectArgs
			{
				ExtraArgs = this._extraArguments.Concat<TypeValuePair>(args).ToList<TypeValuePair>(),
				Context = context,
				ConcreteIdentifier = this._concreteIdentifier
			};
			this._container.InjectExplicit(instance, this._componentType, injectArgs);
			Assert.That(injectArgs.ExtraArgs.IsEmpty<TypeValuePair>());
			yield break;
		}

		// Token: 0x040000D6 RID: 214
		private readonly object _concreteIdentifier;

		// Token: 0x040000D7 RID: 215
		private readonly Type _componentType;

		// Token: 0x040000D8 RID: 216
		private readonly DiContainer _container;

		// Token: 0x040000D9 RID: 217
		private readonly List<TypeValuePair> _extraArguments;
	}
}
