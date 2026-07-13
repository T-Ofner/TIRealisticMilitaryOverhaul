using System;
using System.Text;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000251 RID: 593
	internal class MethodReference : MemberReference, IMethodSignature, IMetadataTokenProvider, IGenericParameterProvider, IGenericContext
	{
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x0002C357 File Offset: 0x0002A557
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x0002C35F File Offset: 0x0002A55F
		public virtual bool HasThis
		{
			get
			{
				return this.has_this;
			}
			set
			{
				this.has_this = value;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x0002C368 File Offset: 0x0002A568
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x0002C370 File Offset: 0x0002A570
		public virtual bool ExplicitThis
		{
			get
			{
				return this.explicit_this;
			}
			set
			{
				this.explicit_this = value;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x0002C379 File Offset: 0x0002A579
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x0002C381 File Offset: 0x0002A581
		public virtual MethodCallingConvention CallingConvention
		{
			get
			{
				return this.calling_convention;
			}
			set
			{
				this.calling_convention = value;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x0002C38A File Offset: 0x0002A58A
		public virtual bool HasParameters
		{
			get
			{
				return !this.parameters.IsNullOrEmpty<ParameterDefinition>();
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0002C39A File Offset: 0x0002A59A
		public virtual Collection<ParameterDefinition> Parameters
		{
			get
			{
				if (this.parameters == null)
				{
					Interlocked.CompareExchange<ParameterDefinitionCollection>(ref this.parameters, new ParameterDefinitionCollection(this), null);
				}
				return this.parameters;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0002C3C0 File Offset: 0x0002A5C0
		IGenericParameterProvider IGenericContext.Type
		{
			get
			{
				TypeReference declaringType = this.DeclaringType;
				GenericInstanceType genericInstanceType = declaringType as GenericInstanceType;
				if (genericInstanceType != null)
				{
					return genericInstanceType.ElementType;
				}
				return declaringType;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000190F4 File Offset: 0x000172F4
		IGenericParameterProvider IGenericContext.Method
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x000196B5 File Offset: 0x000178B5
		GenericParameterType IGenericParameterProvider.GenericParameterType
		{
			get
			{
				return GenericParameterType.Method;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0002C3E6 File Offset: 0x0002A5E6
		public virtual bool HasGenericParameters
		{
			get
			{
				return !this.generic_parameters.IsNullOrEmpty<GenericParameter>();
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x0002C3F6 File Offset: 0x0002A5F6
		public virtual Collection<GenericParameter> GenericParameters
		{
			get
			{
				if (this.generic_parameters == null)
				{
					Interlocked.CompareExchange<Collection<GenericParameter>>(ref this.generic_parameters, new GenericParameterCollection(this), null);
				}
				return this.generic_parameters;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0002C41C File Offset: 0x0002A61C
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x0002C43C File Offset: 0x0002A63C
		public TypeReference ReturnType
		{
			get
			{
				MethodReturnType methodReturnType = this.MethodReturnType;
				if (methodReturnType == null)
				{
					return null;
				}
				return methodReturnType.ReturnType;
			}
			set
			{
				MethodReturnType methodReturnType = this.MethodReturnType;
				if (methodReturnType != null)
				{
					methodReturnType.ReturnType = value;
				}
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0002C45A File Offset: 0x0002A65A
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x0002C462 File Offset: 0x0002A662
		public virtual MethodReturnType MethodReturnType
		{
			get
			{
				return this.return_type;
			}
			set
			{
				this.return_type = value;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0002C46C File Offset: 0x0002A66C
		public override string FullName
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.ReturnType.FullName).Append(" ").Append(base.MemberFullName());
				this.MethodSignatureFullName(stringBuilder);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsGenericInstance
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x0002C4B4 File Offset: 0x0002A6B4
		public override bool ContainsGenericParameter
		{
			get
			{
				if (this.ReturnType.ContainsGenericParameter || base.ContainsGenericParameter)
				{
					return true;
				}
				if (!this.HasParameters)
				{
					return false;
				}
				Collection<ParameterDefinition> collection = this.Parameters;
				for (int i = 0; i < collection.Count; i++)
				{
					if (collection[i].ParameterType.ContainsGenericParameter)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0002C510 File Offset: 0x0002A710
		internal MethodReference()
		{
			this.return_type = new MethodReturnType(this);
			this.token = new MetadataToken(TokenType.MemberRef);
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0002C534 File Offset: 0x0002A734
		public MethodReference(string name, TypeReference returnType)
			: base(name)
		{
			Mixin.CheckType(returnType, Mixin.Argument.returnType);
			this.return_type = new MethodReturnType(this);
			this.return_type.ReturnType = returnType;
			this.token = new MetadataToken(TokenType.MemberRef);
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0002C56D File Offset: 0x0002A76D
		public MethodReference(string name, TypeReference returnType, TypeReference declaringType)
			: this(name, returnType)
		{
			Mixin.CheckType(declaringType, Mixin.Argument.declaringType);
			this.DeclaringType = declaringType;
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x000190F4 File Offset: 0x000172F4
		public virtual MethodReference GetElementMethod()
		{
			return this;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0002C586 File Offset: 0x0002A786
		protected override IMemberDefinition ResolveDefinition()
		{
			return this.Resolve();
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0002C58E File Offset: 0x0002A78E
		public new virtual MethodDefinition Resolve()
		{
			ModuleDefinition module = this.Module;
			if (module == null)
			{
				throw new NotSupportedException();
			}
			return module.Resolve(this);
		}

		// Token: 0x040003ED RID: 1005
		internal ParameterDefinitionCollection parameters;

		// Token: 0x040003EE RID: 1006
		private MethodReturnType return_type;

		// Token: 0x040003EF RID: 1007
		private bool has_this;

		// Token: 0x040003F0 RID: 1008
		private bool explicit_this;

		// Token: 0x040003F1 RID: 1009
		private MethodCallingConvention calling_convention;

		// Token: 0x040003F2 RID: 1010
		internal Collection<GenericParameter> generic_parameters;
	}
}
