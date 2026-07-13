using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200021A RID: 538
	internal sealed class FieldDefinition : FieldReference, IMemberDefinition, ICustomAttributeProvider, IMetadataTokenProvider, IConstantProvider, IMarshalInfoProvider
	{
		// Token: 0x06000B66 RID: 2918 RVA: 0x0002805C File Offset: 0x0002625C
		private void ResolveLayout()
		{
			if (this.offset != -2)
			{
				return;
			}
			if (!base.HasImage)
			{
				this.offset = -1;
				return;
			}
			object syncRoot = this.Module.SyncRoot;
			lock (syncRoot)
			{
				if (this.offset == -2)
				{
					this.offset = this.Module.Read<FieldDefinition, int>(this, (FieldDefinition field, MetadataReader reader) => reader.ReadFieldLayout(field));
				}
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x000280F4 File Offset: 0x000262F4
		public bool HasLayoutInfo
		{
			get
			{
				if (this.offset >= 0)
				{
					return true;
				}
				this.ResolveLayout();
				return this.offset >= 0;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x00028113 File Offset: 0x00026313
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x0002813C File Offset: 0x0002633C
		public int Offset
		{
			get
			{
				if (this.offset >= 0)
				{
					return this.offset;
				}
				this.ResolveLayout();
				if (this.offset < 0)
				{
					return -1;
				}
				return this.offset;
			}
			set
			{
				this.offset = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00028145 File Offset: 0x00026345
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x00028152 File Offset: 0x00026352
		internal FieldDefinitionProjection WindowsRuntimeProjection
		{
			get
			{
				return (FieldDefinitionProjection)this.projection;
			}
			set
			{
				this.projection = value;
			}
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0002815C File Offset: 0x0002635C
		private void ResolveRVA()
		{
			if (this.rva != -2)
			{
				return;
			}
			if (!base.HasImage)
			{
				return;
			}
			object syncRoot = this.Module.SyncRoot;
			lock (syncRoot)
			{
				if (this.rva == -2)
				{
					this.rva = this.Module.Read<FieldDefinition, int>(this, (FieldDefinition field, MetadataReader reader) => reader.ReadFieldRVA(field));
				}
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x000281EC File Offset: 0x000263EC
		public int RVA
		{
			get
			{
				if (this.rva > 0)
				{
					return this.rva;
				}
				this.ResolveRVA();
				if (this.rva <= 0)
				{
					return 0;
				}
				return this.rva;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00028215 File Offset: 0x00026415
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x00028245 File Offset: 0x00026445
		public byte[] InitialValue
		{
			get
			{
				if (this.initial_value != null)
				{
					return this.initial_value;
				}
				this.ResolveRVA();
				if (this.initial_value == null)
				{
					this.initial_value = Empty<byte>.Array;
				}
				return this.initial_value;
			}
			set
			{
				this.initial_value = value;
				this.HasFieldRVA = !this.initial_value.IsNullOrEmpty<byte>();
				this.rva = 0;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00028269 File Offset: 0x00026469
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x00028271 File Offset: 0x00026471
		public FieldAttributes Attributes
		{
			get
			{
				return (FieldAttributes)this.attributes;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && value != (FieldAttributes)this.attributes)
				{
					throw new InvalidOperationException();
				}
				this.attributes = (ushort)value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00028291 File Offset: 0x00026491
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x000282B5 File Offset: 0x000264B5
		public bool HasConstant
		{
			get
			{
				this.ResolveConstant(ref this.constant, this.Module);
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

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x000282C5 File Offset: 0x000264C5
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x000282D7 File Offset: 0x000264D7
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

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000282E0 File Offset: 0x000264E0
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

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x00028305 File Offset: 0x00026505
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.Module);
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x00028323 File Offset: 0x00026523
		public bool HasMarshalInfo
		{
			get
			{
				return this.marshal_info != null || this.GetHasMarshalInfo(this.Module);
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0002833B File Offset: 0x0002653B
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x00028359 File Offset: 0x00026559
		public MarshalInfo MarshalInfo
		{
			get
			{
				return this.marshal_info ?? this.GetMarshalInfo(ref this.marshal_info, this.Module);
			}
			set
			{
				this.marshal_info = value;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x00028362 File Offset: 0x00026562
		// (set) Token: 0x06000B7C RID: 2940 RVA: 0x00028371 File Offset: 0x00026571
		public bool IsCompilerControlled
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 0U, value);
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00028387 File Offset: 0x00026587
		// (set) Token: 0x06000B7E RID: 2942 RVA: 0x00028396 File Offset: 0x00026596
		public bool IsPrivate
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 1U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 1U, value);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x000283AC File Offset: 0x000265AC
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x000283BB File Offset: 0x000265BB
		public bool IsFamilyAndAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 2U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 2U, value);
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x000283D1 File Offset: 0x000265D1
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x000283E0 File Offset: 0x000265E0
		public bool IsAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 3U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 3U, value);
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x000283F6 File Offset: 0x000265F6
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00028405 File Offset: 0x00026605
		public bool IsFamily
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 4U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 4U, value);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0002841B File Offset: 0x0002661B
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x0002842A File Offset: 0x0002662A
		public bool IsFamilyOrAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 5U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 5U, value);
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00028440 File Offset: 0x00026640
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x0002844F File Offset: 0x0002664F
		public bool IsPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 6U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 6U, value);
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00028465 File Offset: 0x00026665
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x00028474 File Offset: 0x00026674
		public bool IsStatic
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

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x0002848A File Offset: 0x0002668A
		// (set) Token: 0x06000B8C RID: 2956 RVA: 0x00028499 File Offset: 0x00026699
		public bool IsInitOnly
		{
			get
			{
				return this.attributes.GetAttributes(32);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(32, value);
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x000284AF File Offset: 0x000266AF
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x000284BE File Offset: 0x000266BE
		public bool IsLiteral
		{
			get
			{
				return this.attributes.GetAttributes(64);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(64, value);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x000284D4 File Offset: 0x000266D4
		// (set) Token: 0x06000B90 RID: 2960 RVA: 0x000284E6 File Offset: 0x000266E6
		public bool IsNotSerialized
		{
			get
			{
				return this.attributes.GetAttributes(128);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(128, value);
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x000284FF File Offset: 0x000266FF
		// (set) Token: 0x06000B92 RID: 2962 RVA: 0x00028511 File Offset: 0x00026711
		public bool IsSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(512);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(512, value);
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0002852A File Offset: 0x0002672A
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x0002853C File Offset: 0x0002673C
		public bool IsPInvokeImpl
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

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00028555 File Offset: 0x00026755
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x00028567 File Offset: 0x00026767
		public bool IsRuntimeSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(1024);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1024, value);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00028580 File Offset: 0x00026780
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x00028592 File Offset: 0x00026792
		public bool HasDefault
		{
			get
			{
				return this.attributes.GetAttributes(32768);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(32768, value);
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x000285AB File Offset: 0x000267AB
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x000285BD File Offset: 0x000267BD
		public bool HasFieldRVA
		{
			get
			{
				return this.attributes.GetAttributes(256);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(256, value);
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsDefinition
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x000279B4 File Offset: 0x00025BB4
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x000279C1 File Offset: 0x00025BC1
		public new TypeDefinition DeclaringType
		{
			get
			{
				return (TypeDefinition)base.DeclaringType;
			}
			set
			{
				base.DeclaringType = value;
			}
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x000285D6 File Offset: 0x000267D6
		public FieldDefinition(string name, FieldAttributes attributes, TypeReference fieldType)
			: base(name, fieldType)
		{
			this.attributes = (ushort)attributes;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x000190F4 File Offset: 0x000172F4
		public override FieldDefinition Resolve()
		{
			return this;
		}

		// Token: 0x04000338 RID: 824
		private ushort attributes;

		// Token: 0x04000339 RID: 825
		private Collection<CustomAttribute> custom_attributes;

		// Token: 0x0400033A RID: 826
		private int offset = -2;

		// Token: 0x0400033B RID: 827
		internal int rva = -2;

		// Token: 0x0400033C RID: 828
		private byte[] initial_value;

		// Token: 0x0400033D RID: 829
		private object constant = Mixin.NotResolved;

		// Token: 0x0400033E RID: 830
		private MarshalInfo marshal_info;
	}
}
