using System;
using System.Threading;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000221 RID: 545
	internal sealed class GenericParameter : TypeReference, ICustomAttributeProvider, IMetadataTokenProvider
	{
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x000289E5 File Offset: 0x00026BE5
		// (set) Token: 0x06000BD9 RID: 3033 RVA: 0x000289ED File Offset: 0x00026BED
		public GenericParameterAttributes Attributes
		{
			get
			{
				return (GenericParameterAttributes)this.attributes;
			}
			set
			{
				this.attributes = (ushort)value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x000289F6 File Offset: 0x00026BF6
		public int Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x000289FE File Offset: 0x00026BFE
		public GenericParameterType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x00028A06 File Offset: 0x00026C06
		public IGenericParameterProvider Owner
		{
			get
			{
				return this.owner;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00028A10 File Offset: 0x00026C10
		public bool HasConstraints
		{
			get
			{
				if (this.constraints != null)
				{
					return this.constraints.Count > 0;
				}
				if (base.HasImage)
				{
					return this.Module.Read<GenericParameter, bool>(this, (GenericParameter generic_parameter, MetadataReader reader) => reader.HasGenericConstraints(generic_parameter));
				}
				return false;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x00028A6C File Offset: 0x00026C6C
		public Collection<GenericParameterConstraint> Constraints
		{
			get
			{
				if (this.constraints != null)
				{
					return this.constraints;
				}
				if (base.HasImage)
				{
					return this.Module.Read<GenericParameter, GenericParameterConstraintCollection>(ref this.constraints, this, (GenericParameter generic_parameter, MetadataReader reader) => reader.ReadGenericConstraints(generic_parameter));
				}
				Interlocked.CompareExchange<GenericParameterConstraintCollection>(ref this.constraints, new GenericParameterConstraintCollection(this), null);
				return this.constraints;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00028ADB File Offset: 0x00026CDB
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.GetHasCustomAttributes(this.Module);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x00028B00 File Offset: 0x00026D00
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.Module);
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00028B1E File Offset: 0x00026D1E
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x00019722 File Offset: 0x00017922
		public override IMetadataScope Scope
		{
			get
			{
				if (this.owner == null)
				{
					return null;
				}
				if (this.owner.GenericParameterType != GenericParameterType.Method)
				{
					return ((TypeReference)this.owner).Scope;
				}
				return ((MethodReference)this.owner).DeclaringType.Scope;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00028B5E File Offset: 0x00026D5E
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x00019722 File Offset: 0x00017922
		public override TypeReference DeclaringType
		{
			get
			{
				return this.owner as TypeReference;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00028B6B File Offset: 0x00026D6B
		public MethodReference DeclaringMethod
		{
			get
			{
				return this.owner as MethodReference;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x00028B78 File Offset: 0x00026D78
		public override ModuleDefinition Module
		{
			get
			{
				return this.module ?? this.owner.Module;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x00028B90 File Offset: 0x00026D90
		public override string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(base.Name))
				{
					return base.Name;
				}
				return base.Name = ((this.type == GenericParameterType.Method) ? "!!" : "!") + this.position.ToString();
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x000271F1 File Offset: 0x000253F1
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x00019722 File Offset: 0x00017922
		public override string Namespace
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x00028BDF File Offset: 0x00026DDF
		public override string FullName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsGenericParameter
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool ContainsGenericParameter
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00028BE7 File Offset: 0x00026DE7
		public override MetadataType MetadataType
		{
			get
			{
				return (MetadataType)this.etype;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x00028BEF File Offset: 0x00026DEF
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x00028BFE File Offset: 0x00026DFE
		public bool IsNonVariant
		{
			get
			{
				return this.attributes.GetMaskedAttributes(3, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(3, 0U, value);
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x00028C14 File Offset: 0x00026E14
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x00028C23 File Offset: 0x00026E23
		public bool IsCovariant
		{
			get
			{
				return this.attributes.GetMaskedAttributes(3, 1U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(3, 1U, value);
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x00028C39 File Offset: 0x00026E39
		// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x00028C48 File Offset: 0x00026E48
		public bool IsContravariant
		{
			get
			{
				return this.attributes.GetMaskedAttributes(3, 2U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(3, 2U, value);
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x00028C5E File Offset: 0x00026E5E
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x00028C6C File Offset: 0x00026E6C
		public bool HasReferenceTypeConstraint
		{
			get
			{
				return this.attributes.GetAttributes(4);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(4, value);
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x00028C81 File Offset: 0x00026E81
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x00028C8F File Offset: 0x00026E8F
		public bool HasNotNullableValueTypeConstraint
		{
			get
			{
				return this.attributes.GetAttributes(8);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(8, value);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x00028CA4 File Offset: 0x00026EA4
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x00028CB3 File Offset: 0x00026EB3
		public bool HasDefaultConstructorConstraint
		{
			get
			{
				return this.attributes.GetAttributes(16);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(16, value);
			}
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00028CC9 File Offset: 0x00026EC9
		public GenericParameter(IGenericParameterProvider owner)
			: this(string.Empty, owner)
		{
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00028CD8 File Offset: 0x00026ED8
		public GenericParameter(string name, IGenericParameterProvider owner)
			: base(string.Empty, name)
		{
			if (owner == null)
			{
				throw new ArgumentNullException();
			}
			this.position = -1;
			this.owner = owner;
			this.type = owner.GenericParameterType;
			this.etype = GenericParameter.ConvertGenericParameterType(this.type);
			this.token = new MetadataToken(TokenType.GenericParam);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00028D38 File Offset: 0x00026F38
		internal GenericParameter(int position, GenericParameterType type, ModuleDefinition module)
			: base(string.Empty, string.Empty)
		{
			Mixin.CheckModule(module);
			this.position = position;
			this.type = type;
			this.etype = GenericParameter.ConvertGenericParameterType(type);
			this.module = module;
			this.token = new MetadataToken(TokenType.GenericParam);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00028D8C File Offset: 0x00026F8C
		private static ElementType ConvertGenericParameterType(GenericParameterType type)
		{
			if (type == GenericParameterType.Type)
			{
				return ElementType.Var;
			}
			if (type != GenericParameterType.Method)
			{
				throw new ArgumentOutOfRangeException();
			}
			return ElementType.MVar;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00028841 File Offset: 0x00026A41
		public override TypeDefinition Resolve()
		{
			return null;
		}

		// Token: 0x04000349 RID: 841
		internal int position;

		// Token: 0x0400034A RID: 842
		internal GenericParameterType type;

		// Token: 0x0400034B RID: 843
		internal IGenericParameterProvider owner;

		// Token: 0x0400034C RID: 844
		private ushort attributes;

		// Token: 0x0400034D RID: 845
		private GenericParameterConstraintCollection constraints;

		// Token: 0x0400034E RID: 846
		private Collection<CustomAttribute> custom_attributes;
	}
}
