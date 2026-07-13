using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x0200011A RID: 282
	public class SubContainerCreatorByNewPrefabWithParams : ISubContainerCreator
	{
		// Token: 0x0600063F RID: 1599 RVA: 0x000109DE File Offset: 0x0000EBDE
		public SubContainerCreatorByNewPrefabWithParams(Type installerType, DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._prefabProvider = prefabProvider;
			this._container = container;
			this._installerType = installerType;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00010A03 File Offset: 0x0000EC03
		protected DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00010A0C File Offset: 0x0000EC0C
		private DiContainer CreateTempContainer(List<TypeValuePair> args)
		{
			DiContainer diContainer = this.Container.CreateSubContainer();
			ZenjectTypeInfo info = TypeAnalyzer.GetInfo(this._installerType);
			using (List<TypeValuePair>.Enumerator enumerator = args.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TypeValuePair argPair = enumerator.Current;
					InjectableInfo injectableInfo = (from x in info.AllInjectables
						where argPair.Type.DerivesFromOrEqual(x.MemberType)
						orderby ZenUtilInternal.GetInheritanceDelta(argPair.Type, x.MemberType)
						select x).FirstOrDefault<InjectableInfo>();
					Assert.That(injectableInfo != null, "Could not find match for argument type '{0}' when injecting into sub container installer '{1}'", argPair.Type, this._installerType);
					diContainer.Bind(new Type[] { injectableInfo.MemberType }).FromInstance(argPair.Value).WhenInjectedInto(new Type[] { this._installerType });
				}
			}
			return diContainer;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00010B08 File Offset: 0x0000ED08
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext parentContext)
		{
			Assert.That(!args.IsEmpty<TypeValuePair>());
			global::UnityEngine.Object prefab = this._prefabProvider.GetPrefab();
			GameObjectContext component = this.CreateTempContainer(args).InstantiatePrefab(prefab, this._gameObjectBindInfo).GetComponent<GameObjectContext>();
			Assert.That(component != null, "Expected prefab with name '{0}' to container a component of type 'GameObjectContext'", prefab.name);
			return component.Container;
		}

		// Token: 0x04000173 RID: 371
		private readonly DiContainer _container;

		// Token: 0x04000174 RID: 372
		private readonly IPrefabProvider _prefabProvider;

		// Token: 0x04000175 RID: 373
		private readonly Type _installerType;

		// Token: 0x04000176 RID: 374
		private readonly GameObjectCreationParameters _gameObjectBindInfo;
	}
}
