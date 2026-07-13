using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000268 RID: 616
	internal sealed class ParameterDefinition : ParameterReference, ICustomAttributeProvider, IMetadataTokenProvider, IConstantProvider, IMarshalInfoProvider
	{
		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0002E2A5 File Offset: 0x0002C4A5
		// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x0002E2AD File Offset: 0x0002C4AD
		public ParameterAttributes Attributes
		{
			get
			{
				return (ParameterAttributes)this.attributes;
			}
			set
			{
				this.attributes = (ushort)value;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x0002E2B6 File Offset: 0x0002C4B6
		public IMethodSignature Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x0002E2BE File Offset: 0x0002C4BE
		public int Sequence
		{
			get
			{
				if (this.method == null)
				{
					return -1;
				}
				if (!this.method.HasImplicitThis())
				{
					return this.index;
				}
				return this.index + 1;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x0002E2E6 File Offset: 0x0002C4E6
		// (set) Token: 0x06000ECA RID: 3786 RVA: 0x0002E30F File Offset: 0x0002C50F
		public bool HasConstant
		{
			get
			{
				this.ResolveConstant(ref this.constant, this.parameter_type.Module);
				return this.constant != Mixin.NoValue;
			}
			set
			{
				if (!value)
				{
					this.constant = Mixin.NoValue;
				}
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0002E31F File Offset: 0x0002C51F
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x0002E331 File Offset: 0x0002C531
		public object Constant
		{
			get
			{
				if (!this.HasConstant)
				{
					return null;
				}
				return this.constant;
			}
			set
			{
				this.constant = value;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x0002E33A File Offset: 0x0002C53A
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.GetHasCustomAttributes(this.parameter_type.Module);
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0002E364 File Offset: 0x0002C564
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.parameter_type.Module);
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x0002E387 File Offset: 0x0002C587
		public bool HasMarshalInfo
		{
			get
			{
				return this.marshal_info != null || this.GetHasMarshalInfo(this.parameter_type.Module);
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x0002E3A4 File Offset: 0x0002C5A4
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x0002E3C7 File Offset: 0x0002C5C7
		public MarshalInfo MarshalInfo
		{
			get
			{
				return this.marshal_info ?? this.GetMarshalInfo(ref this.marshal_info, this.parameter_type.Module);
			}
			set
			{
				this.marshal_info = value;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x0002E3D0 File Offset: 0x0002C5D0
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x0002E3DE File Offset: 0x0002C5DE
		public bool IsIn
		{
			get
			{
				return this.attributes.GetAttributes(1);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1, value);
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0002E3F3 File Offset: 0x0002C5F3
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x0002E401 File Offset: 0x0002C601
		public bool IsOut
		{
			get
			{
				return this.attributes.GetAttributes(2);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(2, value);
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0002E416 File Offset: 0x0002C616
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0002E424 File Offset: 0x0002C624
		public bool IsLcid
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

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0002E439 File Offset: 0x0002C639
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x0002E447 File Offset: 0x0002C647
		public bool IsReturnValue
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

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x0002E45C File Offset: 0x0002C65C
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x0002E46B File Offset: 0x0002C66B
		public bool IsOptional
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

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x0002E481 File Offset: 0x0002C681
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0002E493 File Offset: 0x0002C693
		public bool HasDefault
		{
			get
			{
				return this.attributes.GetAttributes(4096);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(4096, value);
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x0002E4AC File Offset: 0x0002C6AC
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x0002E4BE File Offset: 0x0002C6BE
		public bool HasFieldMarshal
		{
			get
			{
				return this.attributes.GetAttributes(8192);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(8192, value);
			}
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0002E4D7 File Offset: 0x0002C6D7
		internal ParameterDefinition(TypeReference parameterType, IMethodSignature method)
			: this(string.Empty, ParameterAttributes.None, parameterType)
		{
			this.method = method;
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0002E4ED File Offset: 0x0002C6ED
		public ParameterDefinition(TypeReference parameterType)
			: this(string.Empty, ParameterAttributes.None, parameterType)
		{
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0002E4FC File Offset: 0x0002C6FC
		public ParameterDefinition(string name, ParameterAttributes attributes, TypeReference parameterType)
			: base(name, parameterType)
		{
			this.attributes = (ushort)attributes;
			this.token = new MetadataToken(TokenType.Param);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x000190F4 File Offset: 0x000172F4
		public override ParameterDefinition Resolve()
		{
			return this;
		}

		// Token: 0x040004AB RID: 1195
		private ushort attributes;

		// Token: 0x040004AC RID: 1196
		internal IMethodSignature method;

		// Token: 0x040004AD RID: 1197
		private object constant = Mixin.NotResolved;

		// Token: 0x040004AE RID: 1198
		private Collection<CustomAttribute> custom_attributes;

		// Token: 0x040004AF RID: 1199
		private MarshalInfo marshal_info;
	}
}
