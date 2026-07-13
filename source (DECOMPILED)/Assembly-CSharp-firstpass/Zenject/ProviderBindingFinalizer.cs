using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000066 RID: 102
	public abstract class ProviderBindingFinalizer : IBindingFinalizer
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x00007C43 File Offset: 0x00005E43
		public ProviderBindingFinalizer(BindInfo bindInfo)
		{
			this.BindInfo = bindInfo;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00007C52 File Offset: 0x00005E52
		public bool CopyIntoAllSubContainers
		{
			get
			{
				return this.BindInfo.CopyIntoAllSubContainers;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00007C5F File Offset: 0x00005E5F
		// (set) Token: 0x060002CC RID: 716 RVA: 0x00007C67 File Offset: 0x00005E67
		private protected BindInfo BindInfo { protected get; private set; }

		// Token: 0x060002CD RID: 717 RVA: 0x00007C70 File Offset: 0x00005E70
		protected ScopeTypes GetScope()
		{
			if (this.BindInfo.Scope == ScopeTypes.Unset)
			{
				Assert.That(!this.BindInfo.RequireExplicitScope || this.BindInfo.Condition != null, "Scope must be set for the previous binding!  Please either specify AsTransient, AsCached, or AsSingle. Last binding: Contract: {0}, Identifier: {1} {2}", this.BindInfo.ContractTypes.Select<Type, string>((Type x) => x.ToString()).Join(", "), this.BindInfo.Identifier, (this.BindInfo.ContextInfo != null) ? "Context: '{0}'".Fmt(new object[] { this.BindInfo.ContextInfo }) : "");
				return ScopeTypes.Transient;
			}
			return this.BindInfo.Scope;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00007D38 File Offset: 0x00005F38
		public void FinalizeBinding(DiContainer container)
		{
			if (this.BindInfo.ContractTypes.IsEmpty<Type>())
			{
				return;
			}
			this.OnFinalizeBinding(container);
		}

		// Token: 0x060002CF RID: 719
		protected abstract void OnFinalizeBinding(DiContainer container);

		// Token: 0x060002D0 RID: 720 RVA: 0x00007D54 File Offset: 0x00005F54
		protected void RegisterProvider<TContract>(DiContainer container, IProvider provider)
		{
			this.RegisterProvider(container, typeof(TContract), provider);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00007D68 File Offset: 0x00005F68
		protected void RegisterProvider(DiContainer container, Type contractType, IProvider provider)
		{
			container.RegisterProvider(new BindingId(contractType, this.BindInfo.Identifier), this.BindInfo.Condition, provider, this.BindInfo.NonLazy);
			if (contractType.IsValueType() && (!contractType.IsGenericType() || !(contractType.GetGenericTypeDefinition() == typeof(Nullable<>))))
			{
				Type type = typeof(Nullable<>).MakeGenericType(new Type[] { contractType });
				container.RegisterProvider(new BindingId(type, this.BindInfo.Identifier), this.BindInfo.Condition, provider, this.BindInfo.NonLazy);
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00007E14 File Offset: 0x00006014
		protected void RegisterProviderPerContract(DiContainer container, Func<DiContainer, Type, IProvider> providerFunc)
		{
			foreach (Type type in this.BindInfo.ContractTypes)
			{
				this.RegisterProvider(container, type, providerFunc(container, type));
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00007E78 File Offset: 0x00006078
		protected void RegisterProviderForAllContracts(DiContainer container, IProvider provider)
		{
			foreach (Type type in this.BindInfo.ContractTypes)
			{
				this.RegisterProvider(container, type, provider);
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00007ED4 File Offset: 0x000060D4
		protected void RegisterProvidersPerContractAndConcreteType(DiContainer container, List<Type> concreteTypes, Func<Type, Type, IProvider> providerFunc)
		{
			Assert.That(!this.BindInfo.ContractTypes.IsEmpty<Type>());
			Assert.That(!concreteTypes.IsEmpty<Type>());
			foreach (Type type in this.BindInfo.ContractTypes)
			{
				foreach (Type type2 in concreteTypes)
				{
					if (this.ValidateBindTypes(type2, type))
					{
						this.RegisterProvider(container, type, providerFunc(type, type2));
					}
				}
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00007F9C File Offset: 0x0000619C
		private bool ValidateBindTypes(Type concreteType, Type contractType)
		{
			if (concreteType.IsOpenGenericType() != contractType.IsOpenGenericType())
			{
				return false;
			}
			if (contractType.IsOpenGenericType())
			{
				Assert.That(concreteType.IsOpenGenericType());
				if (TypeExtensions.IsAssignableToGenericType(concreteType, contractType))
				{
					return true;
				}
			}
			else if (concreteType.DerivesFromOrEqual(contractType))
			{
				return true;
			}
			if (this.BindInfo.InvalidBindResponse == InvalidBindResponses.Assert)
			{
				throw Assert.CreateException("Expected type '{0}' to derive from or be equal to '{1}'", new object[] { concreteType, contractType });
			}
			Assert.IsEqual(this.BindInfo.InvalidBindResponse, InvalidBindResponses.Skip);
			return false;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00008024 File Offset: 0x00006224
		protected void RegisterProvidersForAllContractsPerConcreteType(DiContainer container, List<Type> concreteTypes, Func<DiContainer, Type, IProvider> providerFunc)
		{
			Assert.That(!this.BindInfo.ContractTypes.IsEmpty<Type>());
			Assert.That(!concreteTypes.IsEmpty<Type>());
			Dictionary<Type, IProvider> dictionary = concreteTypes.ToDictionary<Type, Type, IProvider>((Type x) => x, (Type x) => providerFunc(container, x));
			foreach (Type type in this.BindInfo.ContractTypes)
			{
				foreach (Type type2 in concreteTypes)
				{
					if (this.ValidateBindTypes(type2, type))
					{
						this.RegisterProvider(container, type, dictionary[type2]);
					}
				}
			}
		}
	}
}
