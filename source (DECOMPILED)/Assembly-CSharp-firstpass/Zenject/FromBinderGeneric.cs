using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200004E RID: 78
	public class FromBinderGeneric<TContract> : FromBinder
	{
		// Token: 0x06000243 RID: 579 RVA: 0x00006B90 File Offset: 0x00004D90
		public FromBinderGeneric(BindInfo bindInfo, BindFinalizerWrapper finalizerWrapper)
			: base(bindInfo, finalizerWrapper)
		{
			BindingUtil.AssertIsDerivedFromTypes(typeof(TContract), base.BindInfo.ContractTypes);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00006BB4 File Offset: 0x00004DB4
		public ScopeArgConditionCopyNonLazyBinder FromFactory<TFactory>() where TFactory : IFactory<TContract>
		{
			return base.FromFactoryBase<TContract, TFactory>();
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00006BBC File Offset: 0x00004DBC
		public ScopeArgConditionCopyNonLazyBinder FromMethod(Func<InjectContext, TContract> method)
		{
			return base.FromMethodBase<TContract>(method);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00006BC5 File Offset: 0x00004DC5
		public ScopeArgConditionCopyNonLazyBinder FromMethodMultiple(Func<InjectContext, IEnumerable<TContract>> method)
		{
			return base.FromMethodMultipleBase<TContract>(method);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00006BCE File Offset: 0x00004DCE
		public ScopeConditionCopyNonLazyBinder FromResolveGetter<TObj>(Func<TObj, TContract> method)
		{
			return this.FromResolveGetter<TObj>(null, method);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00006BD8 File Offset: 0x00004DD8
		public ScopeConditionCopyNonLazyBinder FromResolveGetter<TObj>(object identifier, Func<TObj, TContract> method)
		{
			return base.FromResolveGetterBase<TObj, TContract>(identifier, method);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00006BE2 File Offset: 0x00004DE2
		public ScopeConditionCopyNonLazyBinder FromInstance(TContract instance)
		{
			return base.FromInstanceBase(instance);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00006BF0 File Offset: 0x00004DF0
		public ScopeArgConditionCopyNonLazyBinder FromComponentInChildren(Func<TContract, bool> predicate, bool includeInactive = false)
		{
			return this.FromComponentInChildren(false, predicate, includeInactive);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00006BFC File Offset: 0x00004DFC
		public ScopeArgConditionCopyNonLazyBinder FromComponentInChildren(bool excludeSelf = false, Func<TContract, bool> predicate = null, bool includeInactive = false)
		{
			BindingUtil.AssertIsInterfaceOrComponent(base.AllParentTypes);
			return this.FromMethodMultiple(delegate(InjectContext ctx)
			{
				Assert.That(ctx.ObjectType.DerivesFromOrEqual<MonoBehaviour>());
				Assert.IsNotNull(ctx.ObjectInstance);
				IEnumerable<TContract> enumerable = from x in ((MonoBehaviour)ctx.ObjectInstance).GetComponentsInChildren<TContract>(includeInactive)
					where x != ctx.ObjectInstance
					select x;
				if (excludeSelf)
				{
					enumerable = enumerable.Where<TContract>((TContract x) => (x as Component).gameObject != (ctx.ObjectInstance as Component).gameObject);
				}
				if (predicate != null)
				{
					enumerable = enumerable.Where<TContract>(predicate);
				}
				return enumerable;
			});
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00006C44 File Offset: 0x00004E44
		public ScopeArgConditionCopyNonLazyBinder FromComponentInParents(bool excludeSelf = false)
		{
			BindingUtil.AssertIsInterfaceOrComponent(base.AllParentTypes);
			return this.FromMethodMultiple(delegate(InjectContext ctx)
			{
				Assert.That(ctx.ObjectType.DerivesFromOrEqual<MonoBehaviour>());
				Assert.IsNotNull(ctx.ObjectInstance);
				IEnumerable<TContract> enumerable = from x in ((MonoBehaviour)ctx.ObjectInstance).GetComponentsInParent<TContract>()
					where x != ctx.ObjectInstance
					select x;
				if (excludeSelf)
				{
					enumerable = enumerable.Where<TContract>((TContract x) => (x as Component).gameObject != (ctx.ObjectInstance as Component).gameObject);
				}
				return enumerable;
			});
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00006C7B File Offset: 0x00004E7B
		public ScopeArgConditionCopyNonLazyBinder FromComponentSibling()
		{
			BindingUtil.AssertIsInterfaceOrComponent(base.AllParentTypes);
			return this.FromMethodMultiple(delegate(InjectContext ctx)
			{
				Assert.That(ctx.ObjectType.DerivesFromOrEqual<MonoBehaviour>());
				Assert.IsNotNull(ctx.ObjectInstance);
				return from x in ((MonoBehaviour)ctx.ObjectInstance).GetComponents<TContract>()
					where x != ctx.ObjectInstance
					select x;
			});
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00006CB0 File Offset: 0x00004EB0
		public ScopeArgConditionCopyNonLazyBinder FromComponentInHierarchy(Func<TContract, bool> predicate = null, bool includeInactive = false)
		{
			BindingUtil.AssertIsInterfaceOrComponent(base.AllParentTypes);
			Func<GameObject, IEnumerable<TContract>> <>9__1;
			return this.FromMethodMultiple(delegate(InjectContext ctx)
			{
				IEnumerable<GameObject> rootGameObjects = ctx.Container.Resolve<Context>().GetRootGameObjects();
				Func<GameObject, IEnumerable<TContract>> func;
				if ((func = <>9__1) == null)
				{
					func = (<>9__1 = (GameObject x) => x.GetComponentsInChildren<TContract>(includeInactive));
				}
				IEnumerable<TContract> enumerable = from x in rootGameObjects.SelectMany<GameObject, TContract>(func)
					where x != ctx.ObjectInstance
					select x;
				if (predicate != null)
				{
					enumerable = enumerable.Where<TContract>(predicate);
				}
				return enumerable;
			});
		}
	}
}
