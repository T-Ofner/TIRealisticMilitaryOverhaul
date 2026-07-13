using System;
using System.Text;
using System.Threading;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000220 RID: 544
	internal sealed class GenericInstanceType : TypeSpecification, IGenericInstance, IMetadataTokenProvider, IGenericContext
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x0002892D File Offset: 0x00026B2D
		public bool HasGenericArguments
		{
			get
			{
				return !this.arguments.IsNullOrEmpty<TypeReference>();
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0002893D File Offset: 0x00026B3D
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

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x0002895F File Offset: 0x00026B5F
		// (set) Token: 0x06000BD1 RID: 3025 RVA: 0x00003BBE File Offset: 0x00001DBE
		public override TypeReference DeclaringType
		{
			get
			{
				return base.ElementType.DeclaringType;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x0002896C File Offset: 0x00026B6C
		public override string FullName
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(base.FullName);
				this.GenericInstanceFullName(stringBuilder);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsGenericInstance
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x00028999 File Offset: 0x00026B99
		public override bool ContainsGenericParameter
		{
			get
			{
				return this.ContainsGenericParameter() || base.ContainsGenericParameter;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x000289AB File Offset: 0x00026BAB
		IGenericParameterProvider IGenericContext.Type
		{
			get
			{
				return base.ElementType;
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x000289B3 File Offset: 0x00026BB3
		public GenericInstanceType(TypeReference type)
			: base(type)
		{
			base.IsValueType = type.IsValueType;
			this.etype = Mono.Cecil.Metadata.ElementType.GenericInst;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x000289D0 File Offset: 0x00026BD0
		internal GenericInstanceType(TypeReference type, int arity)
			: this(type)
		{
			this.arguments = new Collection<TypeReference>(arity);
		}

		// Token: 0x04000348 RID: 840
		private Collection<TypeReference> arguments;
	}
}
