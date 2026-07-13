using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000025 RID: 37
	public class ConcreteBinderNonGeneric : FromBinderNonGeneric
	{
		// Token: 0x0600013C RID: 316 RVA: 0x00004166 File Offset: 0x00002366
		public ConcreteBinderNonGeneric(BindInfo bindInfo, BindFinalizerWrapper finalizerWrapper)
			: base(bindInfo, finalizerWrapper)
		{
			this.ToSelf();
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00004178 File Offset: 0x00002378
		public FromBinderNonGeneric ToSelf()
		{
			Assert.IsEqual(base.BindInfo.ToChoice, ToChoices.Self);
			base.BindInfo.RequireExplicitScope = true;
			base.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromNew, null, (DiContainer container, Type type) => new TransientProvider(type, container, base.BindInfo.Arguments, base.BindInfo.ConcreteIdentifier, base.BindInfo.ContextInfo));
			return this;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000041CC File Offset: 0x000023CC
		public FromBinderNonGeneric To<TConcrete>()
		{
			return this.To(new Type[] { typeof(TConcrete) });
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000041E7 File Offset: 0x000023E7
		public FromBinderNonGeneric To(params Type[] concreteTypes)
		{
			return this.To(concreteTypes);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000041F0 File Offset: 0x000023F0
		public FromBinderNonGeneric To(IEnumerable<Type> concreteTypes)
		{
			BindingUtil.AssertIsDerivedFromTypes(concreteTypes, base.BindInfo.ContractTypes, base.BindInfo.InvalidBindResponse);
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = concreteTypes.ToList<Type>();
			return this;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000422C File Offset: 0x0000242C
		public FromBinderNonGeneric To(Action<ConventionSelectTypesBinder> generator)
		{
			ConventionBindInfo conventionBindInfo = new ConventionBindInfo();
			base.BindInfo.InvalidBindResponse = InvalidBindResponses.Skip;
			generator(new ConventionSelectTypesBinder(conventionBindInfo));
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = conventionBindInfo.ResolveTypes();
			return this;
		}
	}
}
