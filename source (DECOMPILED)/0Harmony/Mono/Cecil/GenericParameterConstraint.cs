using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000224 RID: 548
	internal sealed class GenericParameterConstraint : ICustomAttributeProvider, IMetadataTokenProvider
	{
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x00028E8D File Offset: 0x0002708D
		// (set) Token: 0x06000C0B RID: 3083 RVA: 0x00028E95 File Offset: 0x00027095
		public TypeReference ConstraintType
		{
			get
			{
				return this.constraint_type;
			}
			set
			{
				this.constraint_type = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x00028E9E File Offset: 0x0002709E
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.generic_parameter != null && this.GetHasCustomAttributes(this.generic_parameter.Module);
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x00028ED4 File Offset: 0x000270D4
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				if (this.generic_parameter == null)
				{
					if (this.custom_attributes == null)
					{
						Interlocked.CompareExchange<Collection<CustomAttribute>>(ref this.custom_attributes, new Collection<CustomAttribute>(), null);
					}
					return this.custom_attributes;
				}
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.generic_parameter.Module);
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x00028F2B File Offset: 0x0002712B
		// (set) Token: 0x06000C0F RID: 3087 RVA: 0x00028F33 File Offset: 0x00027133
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

		// Token: 0x06000C10 RID: 3088 RVA: 0x00028F3C File Offset: 0x0002713C
		internal GenericParameterConstraint(TypeReference constraintType, MetadataToken token)
		{
			this.constraint_type = constraintType;
			this.token = token;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00028F52 File Offset: 0x00027152
		public GenericParameterConstraint(TypeReference constraintType)
		{
			Mixin.CheckType(constraintType, Mixin.Argument.constraintType);
			this.constraint_type = constraintType;
			this.token = new MetadataToken(TokenType.GenericParamConstraint);
		}

		// Token: 0x04000353 RID: 851
		internal GenericParameter generic_parameter;

		// Token: 0x04000354 RID: 852
		internal MetadataToken token;

		// Token: 0x04000355 RID: 853
		private TypeReference constraint_type;

		// Token: 0x04000356 RID: 854
		private Collection<CustomAttribute> custom_attributes;
	}
}
