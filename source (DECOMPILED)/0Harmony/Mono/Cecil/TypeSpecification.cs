using System;

namespace Mono.Cecil
{
	// Token: 0x0200028F RID: 655
	internal abstract class TypeSpecification : TypeReference
	{
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x00031A1A File Offset: 0x0002FC1A
		public TypeReference ElementType
		{
			get
			{
				return this.element_type;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00031A22 File Offset: 0x0002FC22
		// (set) Token: 0x0600105F RID: 4191 RVA: 0x00019722 File Offset: 0x00017922
		public override string Name
		{
			get
			{
				return this.element_type.Name;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x00031A2F File Offset: 0x0002FC2F
		// (set) Token: 0x06001061 RID: 4193 RVA: 0x00019722 File Offset: 0x00017922
		public override string Namespace
		{
			get
			{
				return this.element_type.Namespace;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x00031A3C File Offset: 0x0002FC3C
		// (set) Token: 0x06001063 RID: 4195 RVA: 0x00019722 File Offset: 0x00017922
		public override IMetadataScope Scope
		{
			get
			{
				return this.element_type.Scope;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00031A49 File Offset: 0x0002FC49
		public override ModuleDefinition Module
		{
			get
			{
				return this.element_type.Module;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x00031A56 File Offset: 0x0002FC56
		public override string FullName
		{
			get
			{
				return this.element_type.FullName;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x00031A63 File Offset: 0x0002FC63
		public override bool ContainsGenericParameter
		{
			get
			{
				return this.element_type.ContainsGenericParameter;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x00028BE7 File Offset: 0x00026DE7
		public override MetadataType MetadataType
		{
			get
			{
				return (MetadataType)this.etype;
			}
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00031A70 File Offset: 0x0002FC70
		internal TypeSpecification(TypeReference type)
			: base(null, null)
		{
			this.element_type = type;
			this.token = new MetadataToken(TokenType.TypeSpec);
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00031A91 File Offset: 0x0002FC91
		public override TypeReference GetElementType()
		{
			return this.element_type.GetElementType();
		}

		// Token: 0x0400059D RID: 1437
		private readonly TypeReference element_type;
	}
}
