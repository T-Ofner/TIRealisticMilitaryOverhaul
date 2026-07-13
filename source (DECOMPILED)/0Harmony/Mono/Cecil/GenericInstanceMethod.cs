using System;
using System.Text;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200021F RID: 543
	internal sealed class GenericInstanceMethod : MethodSpecification, IGenericInstance, IMetadataTokenProvider, IGenericContext
	{
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00028844 File Offset: 0x00026A44
		public bool HasGenericArguments
		{
			get
			{
				return !this.arguments.IsNullOrEmpty<TypeReference>();
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00028854 File Offset: 0x00026A54
		public Collection<TypeReference> GenericArguments
		{
			get
			{
				if (this.arguments == null)
				{
					Interlocked.CompareExchange<Collection<TypeReference>>(ref this.arguments, new Collection<TypeReference>(), null);
				}
				return this.arguments;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsGenericInstance
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00028876 File Offset: 0x00026A76
		IGenericParameterProvider IGenericContext.Method
		{
			get
			{
				return base.ElementMethod;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x0002887E File Offset: 0x00026A7E
		IGenericParameterProvider IGenericContext.Type
		{
			get
			{
				return base.ElementMethod.DeclaringType;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x0002888B File Offset: 0x00026A8B
		public override bool ContainsGenericParameter
		{
			get
			{
				return this.ContainsGenericParameter() || base.ContainsGenericParameter;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x000288A0 File Offset: 0x00026AA0
		public override string FullName
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				MethodReference elementMethod = base.ElementMethod;
				stringBuilder.Append(elementMethod.ReturnType.FullName).Append(" ").Append(elementMethod.DeclaringType.FullName)
					.Append("::")
					.Append(elementMethod.Name);
				this.GenericInstanceFullName(stringBuilder);
				this.MethodSignatureFullName(stringBuilder);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0002890F File Offset: 0x00026B0F
		public GenericInstanceMethod(MethodReference method)
			: base(method)
		{
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00028918 File Offset: 0x00026B18
		internal GenericInstanceMethod(MethodReference method, int arity)
			: this(method)
		{
			this.arguments = new Collection<TypeReference>(arity);
		}

		// Token: 0x04000347 RID: 839
		private Collection<TypeReference> arguments;
	}
}
