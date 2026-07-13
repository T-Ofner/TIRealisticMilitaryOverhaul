using System;
using System.Text;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000270 RID: 624
	internal sealed class PropertyDefinition : PropertyReference, IMemberDefinition, ICustomAttributeProvider, IMetadataTokenProvider, IConstantProvider
	{
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0002E990 File Offset: 0x0002CB90
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x0002E998 File Offset: 0x0002CB98
		public PropertyAttributes Attributes
		{
			get
			{
				return (PropertyAttributes)this.attributes;
			}
			set
			{
				this.attributes = (ushort)value;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x0002E9A4 File Offset: 0x0002CBA4
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x0002E9F3 File Offset: 0x0002CBF3
		public bool HasThis
		{
			get
			{
				if (this.has_this != null)
				{
					return this.has_this.Value;
				}
				if (this.GetMethod != null)
				{
					return this.get_method.HasThis;
				}
				return this.SetMethod != null && this.set_method.HasThis;
			}
			set
			{
				this.has_this = new bool?(value);
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x0002EA01 File Offset: 0x0002CC01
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

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000F28 RID: 3880 RVA: 0x0002EA26 File Offset: 0x0002CC26
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.Module);
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x0002EA44 File Offset: 0x0002CC44
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x0002EA61 File Offset: 0x0002CC61
		public MethodDefinition GetMethod
		{
			get
			{
				if (this.get_method != null)
				{
					return this.get_method;
				}
				this.InitializeMethods();
				return this.get_method;
			}
			set
			{
				this.get_method = value;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x0002EA6A File Offset: 0x0002CC6A
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x0002EA87 File Offset: 0x0002CC87
		public MethodDefinition SetMethod
		{
			get
			{
				if (this.set_method != null)
				{
					return this.set_method;
				}
				this.InitializeMethods();
				return this.set_method;
			}
			set
			{
				this.set_method = value;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x0002EA90 File Offset: 0x0002CC90
		public bool HasOtherMethods
		{
			get
			{
				if (this.other_methods != null)
				{
					return this.other_methods.Count > 0;
				}
				this.InitializeMethods();
				return !this.other_methods.IsNullOrEmpty<MethodDefinition>();
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x0002EABD File Offset: 0x0002CCBD
		public Collection<MethodDefinition> OtherMethods
		{
			get
			{
				if (this.other_methods != null)
				{
					return this.other_methods;
				}
				this.InitializeMethods();
				if (this.other_methods != null)
				{
					return this.other_methods;
				}
				Interlocked.CompareExchange<Collection<MethodDefinition>>(ref this.other_methods, new Collection<MethodDefinition>(), null);
				return this.other_methods;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x0002EAFC File Offset: 0x0002CCFC
		public bool HasParameters
		{
			get
			{
				this.InitializeMethods();
				if (this.get_method != null)
				{
					return this.get_method.HasParameters;
				}
				return this.set_method != null && this.set_method.HasParameters && this.set_method.Parameters.Count > 1;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x0002EB4F File Offset: 0x0002CD4F
		public override Collection<ParameterDefinition> Parameters
		{
			get
			{
				this.InitializeMethods();
				if (this.get_method != null)
				{
					return PropertyDefinition.MirrorParameters(this.get_method, 0);
				}
				if (this.set_method != null)
				{
					return PropertyDefinition.MirrorParameters(this.set_method, 1);
				}
				return new Collection<ParameterDefinition>();
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0002EB88 File Offset: 0x0002CD88
		private static Collection<ParameterDefinition> MirrorParameters(MethodDefinition method, int bound)
		{
			Collection<ParameterDefinition> collection = new Collection<ParameterDefinition>();
			if (!method.HasParameters)
			{
				return collection;
			}
			Collection<ParameterDefinition> parameters = method.Parameters;
			int num = parameters.Count - bound;
			for (int i = 0; i < num; i++)
			{
				collection.Add(parameters[i]);
			}
			return collection;
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0002EBCF File Offset: 0x0002CDCF
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x0002EBF3 File Offset: 0x0002CDF3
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

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x0002EC03 File Offset: 0x0002CE03
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x0002EC15 File Offset: 0x0002CE15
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

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0002EC1E File Offset: 0x0002CE1E
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x0002EC30 File Offset: 0x0002CE30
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

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0002EC49 File Offset: 0x0002CE49
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x0002EC5B File Offset: 0x0002CE5B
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

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x0002EC74 File Offset: 0x0002CE74
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x0002EC86 File Offset: 0x0002CE86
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

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x000279B4 File Offset: 0x00025BB4
		// (set) Token: 0x06000F3D RID: 3901 RVA: 0x000279C1 File Offset: 0x00025BC1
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

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsDefinition
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x0002ECA0 File Offset: 0x0002CEA0
		public override string FullName
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(base.PropertyType.ToString());
				stringBuilder.Append(' ');
				stringBuilder.Append(base.MemberFullName());
				stringBuilder.Append('(');
				if (this.HasParameters)
				{
					Collection<ParameterDefinition> parameters = this.Parameters;
					for (int i = 0; i < parameters.Count; i++)
					{
						if (i > 0)
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(parameters[i].ParameterType.FullName);
					}
				}
				stringBuilder.Append(')');
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0002ED38 File Offset: 0x0002CF38
		public PropertyDefinition(string name, PropertyAttributes attributes, TypeReference propertyType)
			: base(name, propertyType)
		{
			this.attributes = (ushort)attributes;
			this.token = new MetadataToken(TokenType.Property);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0002ED64 File Offset: 0x0002CF64
		private void InitializeMethods()
		{
			ModuleDefinition module = this.Module;
			if (module == null)
			{
				return;
			}
			object syncRoot = module.SyncRoot;
			lock (syncRoot)
			{
				if (this.get_method == null && this.set_method == null)
				{
					if (module.HasImage())
					{
						module.Read<PropertyDefinition>(this, delegate(PropertyDefinition property, MetadataReader reader)
						{
							reader.ReadMethods(property);
						});
					}
				}
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000190F4 File Offset: 0x000172F4
		public override PropertyDefinition Resolve()
		{
			return this;
		}

		// Token: 0x040004D2 RID: 1234
		private bool? has_this;

		// Token: 0x040004D3 RID: 1235
		private ushort attributes;

		// Token: 0x040004D4 RID: 1236
		private Collection<CustomAttribute> custom_attributes;

		// Token: 0x040004D5 RID: 1237
		internal MethodDefinition get_method;

		// Token: 0x040004D6 RID: 1238
		internal MethodDefinition set_method;

		// Token: 0x040004D7 RID: 1239
		internal Collection<MethodDefinition> other_methods;

		// Token: 0x040004D8 RID: 1240
		private object constant = Mixin.NotResolved;
	}
}
