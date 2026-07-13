using System;

namespace Mono.Cecil
{
	// Token: 0x02000218 RID: 536
	internal sealed class ExportedType : IMetadataTokenProvider
	{
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00027ADF File Offset: 0x00025CDF
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00027AE7 File Offset: 0x00025CE7
		public string Namespace
		{
			get
			{
				return this.@namespace;
			}
			set
			{
				this.@namespace = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00027AF0 File Offset: 0x00025CF0
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x00027AF8 File Offset: 0x00025CF8
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00027B01 File Offset: 0x00025D01
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x00027B09 File Offset: 0x00025D09
		public TypeAttributes Attributes
		{
			get
			{
				return (TypeAttributes)this.attributes;
			}
			set
			{
				this.attributes = (uint)value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00027B12 File Offset: 0x00025D12
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x00027B2E File Offset: 0x00025D2E
		public IMetadataScope Scope
		{
			get
			{
				if (this.declaring_type != null)
				{
					return this.declaring_type.Scope;
				}
				return this.scope;
			}
			set
			{
				if (this.declaring_type != null)
				{
					this.declaring_type.Scope = value;
					return;
				}
				this.scope = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00027B4C File Offset: 0x00025D4C
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x00027B54 File Offset: 0x00025D54
		public ExportedType DeclaringType
		{
			get
			{
				return this.declaring_type;
			}
			set
			{
				this.declaring_type = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00027B5D File Offset: 0x00025D5D
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x00027B65 File Offset: 0x00025D65
		public MetadataToken MetadataToken
		{
			get
			{
				return this.token;
			}
			set
			{
				this.token = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00027B6E File Offset: 0x00025D6E
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x00027B76 File Offset: 0x00025D76
		public int Identifier
		{
			get
			{
				return this.identifier;
			}
			set
			{
				this.identifier = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00027B7F File Offset: 0x00025D7F
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x00027B8E File Offset: 0x00025D8E
		public bool IsNotPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 0U, value);
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x00027BA4 File Offset: 0x00025DA4
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x00027BB3 File Offset: 0x00025DB3
		public bool IsPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 1U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 1U, value);
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00027BC9 File Offset: 0x00025DC9
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00027BD8 File Offset: 0x00025DD8
		public bool IsNestedPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 2U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 2U, value);
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x00027BEE File Offset: 0x00025DEE
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x00027BFD File Offset: 0x00025DFD
		public bool IsNestedPrivate
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 3U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 3U, value);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x00027C13 File Offset: 0x00025E13
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x00027C22 File Offset: 0x00025E22
		public bool IsNestedFamily
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 4U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 4U, value);
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x00027C38 File Offset: 0x00025E38
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x00027C47 File Offset: 0x00025E47
		public bool IsNestedAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 5U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 5U, value);
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x00027C5D File Offset: 0x00025E5D
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x00027C6C File Offset: 0x00025E6C
		public bool IsNestedFamilyAndAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 6U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 6U, value);
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x00027C82 File Offset: 0x00025E82
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x00027C91 File Offset: 0x00025E91
		public bool IsNestedFamilyOrAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 7U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 7U, value);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x00027CA7 File Offset: 0x00025EA7
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x00027CB7 File Offset: 0x00025EB7
		public bool IsAutoLayout
		{
			get
			{
				return this.attributes.GetMaskedAttributes(24U, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(24U, 0U, value);
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x00027CCE File Offset: 0x00025ECE
		// (set) Token: 0x06000B42 RID: 2882 RVA: 0x00027CDE File Offset: 0x00025EDE
		public bool IsSequentialLayout
		{
			get
			{
				return this.attributes.GetMaskedAttributes(24U, 8U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(24U, 8U, value);
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00027CF5 File Offset: 0x00025EF5
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x00027D06 File Offset: 0x00025F06
		public bool IsExplicitLayout
		{
			get
			{
				return this.attributes.GetMaskedAttributes(24U, 16U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(24U, 16U, value);
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x00027D1E File Offset: 0x00025F1E
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x00027D2E File Offset: 0x00025F2E
		public bool IsClass
		{
			get
			{
				return this.attributes.GetMaskedAttributes(32U, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(32U, 0U, value);
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x00027D45 File Offset: 0x00025F45
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x00027D56 File Offset: 0x00025F56
		public bool IsInterface
		{
			get
			{
				return this.attributes.GetMaskedAttributes(32U, 32U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(32U, 32U, value);
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x00027D6E File Offset: 0x00025F6E
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00027D80 File Offset: 0x00025F80
		public bool IsAbstract
		{
			get
			{
				return this.attributes.GetAttributes(128U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(128U, value);
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00027D99 File Offset: 0x00025F99
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x00027DAB File Offset: 0x00025FAB
		public bool IsSealed
		{
			get
			{
				return this.attributes.GetAttributes(256U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(256U, value);
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x00027DC4 File Offset: 0x00025FC4
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x00027DD6 File Offset: 0x00025FD6
		public bool IsSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(1024U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1024U, value);
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00027DEF File Offset: 0x00025FEF
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x00027E01 File Offset: 0x00026001
		public bool IsImport
		{
			get
			{
				return this.attributes.GetAttributes(4096U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(4096U, value);
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00027E1A File Offset: 0x0002601A
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x00027E2C File Offset: 0x0002602C
		public bool IsSerializable
		{
			get
			{
				return this.attributes.GetAttributes(8192U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(8192U, value);
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00027E45 File Offset: 0x00026045
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x00027E58 File Offset: 0x00026058
		public bool IsAnsiClass
		{
			get
			{
				return this.attributes.GetMaskedAttributes(196608U, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(196608U, 0U, value);
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x00027E72 File Offset: 0x00026072
		// (set) Token: 0x06000B56 RID: 2902 RVA: 0x00027E89 File Offset: 0x00026089
		public bool IsUnicodeClass
		{
			get
			{
				return this.attributes.GetMaskedAttributes(196608U, 65536U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(196608U, 65536U, value);
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x00027EA7 File Offset: 0x000260A7
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x00027EBE File Offset: 0x000260BE
		public bool IsAutoClass
		{
			get
			{
				return this.attributes.GetMaskedAttributes(196608U, 131072U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(196608U, 131072U, value);
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x00027EDC File Offset: 0x000260DC
		// (set) Token: 0x06000B5A RID: 2906 RVA: 0x00027EEE File Offset: 0x000260EE
		public bool IsBeforeFieldInit
		{
			get
			{
				return this.attributes.GetAttributes(1048576U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1048576U, value);
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00027F07 File Offset: 0x00026107
		// (set) Token: 0x06000B5C RID: 2908 RVA: 0x00027F19 File Offset: 0x00026119
		public bool IsRuntimeSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(2048U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(2048U, value);
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x00027F32 File Offset: 0x00026132
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x00027F44 File Offset: 0x00026144
		public bool HasSecurity
		{
			get
			{
				return this.attributes.GetAttributes(262144U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(262144U, value);
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x00027F5D File Offset: 0x0002615D
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x00027F6F File Offset: 0x0002616F
		public bool IsForwarder
		{
			get
			{
				return this.attributes.GetAttributes(2097152U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(2097152U, value);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00027F88 File Offset: 0x00026188
		public string FullName
		{
			get
			{
				string text = (string.IsNullOrEmpty(this.@namespace) ? this.name : (this.@namespace + "." + this.name));
				if (this.declaring_type != null)
				{
					return this.declaring_type.FullName + "/" + text;
				}
				return text;
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00027FE1 File Offset: 0x000261E1
		public ExportedType(string @namespace, string name, ModuleDefinition module, IMetadataScope scope)
		{
			this.@namespace = @namespace;
			this.name = name;
			this.scope = scope;
			this.module = module;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00028006 File Offset: 0x00026206
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0002800E File Offset: 0x0002620E
		public TypeDefinition Resolve()
		{
			return this.module.Resolve(this.CreateReference());
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00028021 File Offset: 0x00026221
		internal TypeReference CreateReference()
		{
			return new TypeReference(this.@namespace, this.name, this.module, this.scope)
			{
				DeclaringType = ((this.declaring_type != null) ? this.declaring_type.CreateReference() : null)
			};
		}

		// Token: 0x0400031D RID: 797
		private string @namespace;

		// Token: 0x0400031E RID: 798
		private string name;

		// Token: 0x0400031F RID: 799
		private uint attributes;

		// Token: 0x04000320 RID: 800
		private IMetadataScope scope;

		// Token: 0x04000321 RID: 801
		private ModuleDefinition module;

		// Token: 0x04000322 RID: 802
		private int identifier;

		// Token: 0x04000323 RID: 803
		private ExportedType declaring_type;

		// Token: 0x04000324 RID: 804
		internal MetadataToken token;
	}
}
