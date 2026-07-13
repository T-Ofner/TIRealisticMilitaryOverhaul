using System;
using System.Threading;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200028C RID: 652
	internal class TypeReference : MemberReference, IGenericParameterProvider, IMetadataTokenProvider, IGenericContext
	{
		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0002B7D5 File Offset: 0x000299D5
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x00030B04 File Offset: 0x0002ED04
		public override string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && value != base.Name)
				{
					throw new InvalidOperationException("Projected type reference name can't be changed.");
				}
				base.Name = value;
				this.ClearFullName();
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x00030B34 File Offset: 0x0002ED34
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x00030B3C File Offset: 0x0002ED3C
		public virtual string Namespace
		{
			get
			{
				return this.@namespace;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && value != this.@namespace)
				{
					throw new InvalidOperationException("Projected type reference namespace can't be changed.");
				}
				this.@namespace = value;
				this.ClearFullName();
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x00030B6C File Offset: 0x0002ED6C
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x00030B74 File Offset: 0x0002ED74
		public virtual bool IsValueType
		{
			get
			{
				return this.value_type;
			}
			set
			{
				this.value_type = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00030B80 File Offset: 0x0002ED80
		public override ModuleDefinition Module
		{
			get
			{
				if (this.module != null)
				{
					return this.module;
				}
				TypeReference declaringType = this.DeclaringType;
				if (declaringType != null)
				{
					return declaringType.Module;
				}
				return null;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x00030BAE File Offset: 0x0002EDAE
		// (set) Token: 0x06001025 RID: 4133 RVA: 0x00028152 File Offset: 0x00026352
		internal TypeReferenceProjection WindowsRuntimeProjection
		{
			get
			{
				return (TypeReferenceProjection)this.projection;
			}
			set
			{
				this.projection = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x000190F4 File Offset: 0x000172F4
		IGenericParameterProvider IGenericContext.Type
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x00028841 File Offset: 0x00026A41
		IGenericParameterProvider IGenericContext.Method
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x0001908C File Offset: 0x0001728C
		GenericParameterType IGenericParameterProvider.GenericParameterType
		{
			get
			{
				return GenericParameterType.Type;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x00030BBB File Offset: 0x0002EDBB
		public virtual bool HasGenericParameters
		{
			get
			{
				return !this.generic_parameters.IsNullOrEmpty<GenericParameter>();
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x00030BCB File Offset: 0x0002EDCB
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

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x00030BF0 File Offset: 0x0002EDF0
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x00030C14 File Offset: 0x0002EE14
		public virtual IMetadataScope Scope
		{
			get
			{
				TypeReference declaringType = this.DeclaringType;
				if (declaringType != null)
				{
					return declaringType.Scope;
				}
				return this.scope;
			}
			set
			{
				TypeReference declaringType = this.DeclaringType;
				if (declaringType != null)
				{
					if (base.IsWindowsRuntimeProjection && value != declaringType.Scope)
					{
						throw new InvalidOperationException("Projected type scope can't be changed.");
					}
					declaringType.Scope = value;
					return;
				}
				else
				{
					if (base.IsWindowsRuntimeProjection && value != this.scope)
					{
						throw new InvalidOperationException("Projected type scope can't be changed.");
					}
					this.scope = value;
					return;
				}
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x00030C72 File Offset: 0x0002EE72
		public bool IsNested
		{
			get
			{
				return this.DeclaringType != null;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x00030C7D File Offset: 0x0002EE7D
		// (set) Token: 0x0600102F RID: 4143 RVA: 0x00030C85 File Offset: 0x0002EE85
		public override TypeReference DeclaringType
		{
			get
			{
				return base.DeclaringType;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && value != base.DeclaringType)
				{
					throw new InvalidOperationException("Projected type declaring type can't be changed.");
				}
				base.DeclaringType = value;
				this.ClearFullName();
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x00030CB0 File Offset: 0x0002EEB0
		public override string FullName
		{
			get
			{
				if (this.fullname != null)
				{
					return this.fullname;
				}
				string text = this.TypeFullName();
				if (this.IsNested)
				{
					text = this.DeclaringType.FullName + "/" + text;
				}
				Interlocked.CompareExchange<string>(ref this.fullname, text, null);
				return this.fullname;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsByReference
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsPointer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsSentinel
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsGenericParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsGenericInstance
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsRequiredModifier
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsOptionalModifier
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsPinned
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsFunctionPointer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00030D06 File Offset: 0x0002EF06
		public virtual bool IsPrimitive
		{
			get
			{
				return this.etype.IsPrimitive();
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00030D13 File Offset: 0x0002EF13
		public virtual MetadataType MetadataType
		{
			get
			{
				if (this.etype != ElementType.None)
				{
					return (MetadataType)this.etype;
				}
				if (!this.IsValueType)
				{
					return MetadataType.Class;
				}
				return MetadataType.ValueType;
			}
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x00030D32 File Offset: 0x0002EF32
		protected TypeReference(string @namespace, string name)
			: base(name)
		{
			this.@namespace = @namespace ?? string.Empty;
			this.token = new MetadataToken(TokenType.TypeRef, 0);
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x00030D5C File Offset: 0x0002EF5C
		public TypeReference(string @namespace, string name, ModuleDefinition module, IMetadataScope scope)
			: this(@namespace, name)
		{
			this.module = module;
			this.scope = scope;
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00030D75 File Offset: 0x0002EF75
		public TypeReference(string @namespace, string name, ModuleDefinition module, IMetadataScope scope, bool valueType)
			: this(@namespace, name, module, scope)
		{
			this.value_type = valueType;
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x00030D8A File Offset: 0x0002EF8A
		protected virtual void ClearFullName()
		{
			this.fullname = null;
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x000190F4 File Offset: 0x000172F4
		public virtual TypeReference GetElementType()
		{
			return this;
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x00030D93 File Offset: 0x0002EF93
		protected override IMemberDefinition ResolveDefinition()
		{
			return this.Resolve();
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x00030D9B File Offset: 0x0002EF9B
		public new virtual TypeDefinition Resolve()
		{
			ModuleDefinition moduleDefinition = this.Module;
			if (moduleDefinition == null)
			{
				throw new NotSupportedException();
			}
			return moduleDefinition.Resolve(this);
		}

		// Token: 0x04000594 RID: 1428
		private string @namespace;

		// Token: 0x04000595 RID: 1429
		private bool value_type;

		// Token: 0x04000596 RID: 1430
		internal IMetadataScope scope;

		// Token: 0x04000597 RID: 1431
		internal ModuleDefinition module;

		// Token: 0x04000598 RID: 1432
		internal ElementType etype;

		// Token: 0x04000599 RID: 1433
		private string fullname;

		// Token: 0x0400059A RID: 1434
		protected Collection<GenericParameter> generic_parameters;
	}
}
