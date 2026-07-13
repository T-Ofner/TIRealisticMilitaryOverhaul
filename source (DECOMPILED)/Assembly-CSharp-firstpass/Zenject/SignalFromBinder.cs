using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200014B RID: 331
	public class SignalFromBinder<TContract> : ScopeArgNonLazyBinder
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x00012C19 File Offset: 0x00010E19
		public SignalFromBinder(BindInfo info, FromBinderGeneric<TContract> subBinder)
			: base(info)
		{
			this._info = info;
			this._subBinder = subBinder;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00012C30 File Offset: 0x00010E30
		public ScopeArgNonLazyBinder FromFactory<TFactory>() where TFactory : IFactory<TContract>
		{
			this._subBinder.FromFactory<TFactory>();
			return this;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00012C3F File Offset: 0x00010E3F
		public ScopeArgNonLazyBinder FromMethod(Func<InjectContext, TContract> method)
		{
			this._subBinder.FromMethod(method);
			return this;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00012C4F File Offset: 0x00010E4F
		public ScopeArgNonLazyBinder FromMethodMultiple(Func<InjectContext, IEnumerable<TContract>> method)
		{
			this._subBinder.FromMethodMultiple(method);
			return this;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00012C5F File Offset: 0x00010E5F
		public ScopeNonLazyBinder FromResolveGetter<TObj>(Func<TObj, TContract> method)
		{
			this._subBinder.FromResolveGetter<TObj>(method);
			return new ScopeNonLazyBinder(this._info);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00012C79 File Offset: 0x00010E79
		public ScopeNonLazyBinder FromResolveGetter<TObj>(object identifier, Func<TObj, TContract> method)
		{
			this._subBinder.FromResolveGetter<TObj>(identifier, method);
			return new ScopeNonLazyBinder(this._info);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00012C94 File Offset: 0x00010E94
		public ScopeNonLazyBinder FromInstance(TContract instance)
		{
			this._subBinder.FromInstance(instance);
			return new ScopeNonLazyBinder(this._info);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00012CAE File Offset: 0x00010EAE
		public ScopeArgNonLazyBinder FromComponentInHierarchy()
		{
			this._subBinder.FromComponentInHierarchy(null, false);
			return this;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00012CBF File Offset: 0x00010EBF
		public ScopeArgNonLazyBinder FromNew()
		{
			this._subBinder.FromNew();
			return this;
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00012CCE File Offset: 0x00010ECE
		public ScopeNonLazyBinder FromResolve()
		{
			this._subBinder.FromResolve();
			return new ScopeNonLazyBinder(this._info);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00012CE7 File Offset: 0x00010EE7
		public ScopeNonLazyBinder FromResolve(object subIdentifier)
		{
			this._subBinder.FromResolve(subIdentifier);
			return new ScopeNonLazyBinder(this._info);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00012D01 File Offset: 0x00010F01
		public ScopeArgNonLazyBinder FromFactory(Type factoryType)
		{
			this._subBinder.FromFactory(factoryType);
			return this;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00012D11 File Offset: 0x00010F11
		public ScopeArgNonLazyBinder FromNewComponentOn(GameObject gameObject)
		{
			this._subBinder.FromNewComponentOn(gameObject);
			return this;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00012D24 File Offset: 0x00010F24
		public NameTransformScopeArgNonLazyBinder FromNewComponentOnNewPrefab(global::UnityEngine.Object prefab)
		{
			GameObjectCreationParameters gameObjectCreationParameters = new GameObjectCreationParameters();
			this._subBinder.FromNewComponentOnNewPrefab(prefab, gameObjectCreationParameters);
			return new NameTransformScopeArgNonLazyBinder(this._info, gameObjectCreationParameters);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00012D54 File Offset: 0x00010F54
		public NameTransformScopeArgNonLazyBinder FromNewComponentOnNewPrefabResource(string resourcePath)
		{
			GameObjectCreationParameters gameObjectCreationParameters = new GameObjectCreationParameters();
			this._subBinder.FromNewComponentOnNewPrefabResource(resourcePath, gameObjectCreationParameters);
			return new NameTransformScopeArgNonLazyBinder(this._info, gameObjectCreationParameters);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00012D84 File Offset: 0x00010F84
		public NameTransformScopeArgNonLazyBinder FromNewComponentOnNewGameObject()
		{
			GameObjectCreationParameters gameObjectCreationParameters = new GameObjectCreationParameters();
			this._subBinder.FromNewComponentOnNewGameObject(gameObjectCreationParameters);
			return new NameTransformScopeArgNonLazyBinder(this._info, gameObjectCreationParameters);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00012DB0 File Offset: 0x00010FB0
		public NameTransformScopeArgNonLazyBinder FromComponentInNewPrefab(global::UnityEngine.Object prefab)
		{
			GameObjectCreationParameters gameObjectCreationParameters = new GameObjectCreationParameters();
			this._subBinder.FromComponentInNewPrefab(prefab, gameObjectCreationParameters);
			return new NameTransformScopeArgNonLazyBinder(this._info, gameObjectCreationParameters);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00012DE0 File Offset: 0x00010FE0
		public NameTransformScopeArgNonLazyBinder FromComponentInNewPrefabResource(string resourcePath)
		{
			GameObjectCreationParameters gameObjectCreationParameters = new GameObjectCreationParameters();
			this._subBinder.FromComponentInNewPrefabResource(resourcePath, gameObjectCreationParameters);
			return new NameTransformScopeArgNonLazyBinder(this._info, gameObjectCreationParameters);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00012E0D File Offset: 0x0001100D
		public ScopeArgNonLazyBinder FromNewScriptableObjectResource(string resourcePath)
		{
			this._subBinder.FromNewScriptableObjectResource(resourcePath);
			return this;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00012E1D File Offset: 0x0001101D
		public ScopeArgNonLazyBinder FromScriptableObjectResource(string resourcePath)
		{
			this._subBinder.FromScriptableObjectResource(resourcePath);
			return this;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00012E2D File Offset: 0x0001102D
		public ScopeNonLazyBinder FromResource(string resourcePath)
		{
			this._subBinder.FromResource(resourcePath);
			return new ScopeNonLazyBinder(this._info);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00012E47 File Offset: 0x00011047
		public ScopeArgNonLazyBinder FromMethodUntyped(Func<InjectContext, object> method)
		{
			this._subBinder.FromMethodUntyped(method);
			return this;
		}

		// Token: 0x040001BD RID: 445
		private readonly BindInfo _info;

		// Token: 0x040001BE RID: 446
		private readonly FromBinderGeneric<TContract> _subBinder;
	}
}
