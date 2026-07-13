using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000024 RID: 36
	public class ConcreteBinderGeneric<TContract> : FromBinderGeneric<TContract>
	{
		// Token: 0x06000134 RID: 308 RVA: 0x00003FC2 File Offset: 0x000021C2
		public ConcreteBinderGeneric(BindInfo bindInfo, BindFinalizerWrapper finalizerWrapper)
			: base(bindInfo, finalizerWrapper)
		{
			this.ToSelf();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00003FD4 File Offset: 0x000021D4
		public FromBinderGeneric<TContract> ToSelf()
		{
			Assert.IsEqual(base.BindInfo.ToChoice, ToChoices.Self);
			base.BindInfo.RequireExplicitScope = true;
			base.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromNew, null, (DiContainer container, Type type) => new TransientProvider(type, container, base.BindInfo.Arguments, base.BindInfo.ConcreteIdentifier, base.BindInfo.ContextInfo));
			return this;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00004028 File Offset: 0x00002228
		public FromBinderGeneric<TConcrete> To<TConcrete>() where TConcrete : TContract
		{
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = new List<Type> { typeof(TConcrete) };
			return new FromBinderGeneric<TConcrete>(base.BindInfo, base.FinalizerWrapper);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00004067 File Offset: 0x00002267
		public FromBinderNonGeneric To(params Type[] concreteTypes)
		{
			return this.To(concreteTypes);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00004070 File Offset: 0x00002270
		public FromBinderNonGeneric To(IEnumerable<Type> concreteTypes)
		{
			BindingUtil.AssertIsDerivedFromTypes(concreteTypes, base.BindInfo.ContractTypes, base.BindInfo.InvalidBindResponse);
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = concreteTypes.ToList<Type>();
			return new FromBinderNonGeneric(base.BindInfo, base.FinalizerWrapper);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000040C8 File Offset: 0x000022C8
		public FromBinderNonGeneric To(Action<ConventionSelectTypesBinder> generator)
		{
			ConventionBindInfo conventionBindInfo = new ConventionBindInfo();
			conventionBindInfo.AddTypeFilter((Type concreteType) => base.BindInfo.ContractTypes.All<Type>((Type contractType) => concreteType.DerivesFromOrEqual(contractType)));
			generator(new ConventionSelectTypesBinder(conventionBindInfo));
			return this.To(conventionBindInfo.ResolveTypes());
		}
	}
}
