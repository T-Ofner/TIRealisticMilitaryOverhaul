using System;
using System.Diagnostics;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000278 RID: 632
	[DebuggerDisplay("{AttributeType}")]
	internal sealed class SecurityAttribute : ICustomAttribute
	{
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x0002EEEF File Offset: 0x0002D0EF
		// (set) Token: 0x06000F5F RID: 3935 RVA: 0x0002EEF7 File Offset: 0x0002D0F7
		public TypeReference AttributeType
		{
			get
			{
				return this.attribute_type;
			}
			set
			{
				this.attribute_type = value;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000F60 RID: 3936 RVA: 0x0002EF00 File Offset: 0x0002D100
		public bool HasFields
		{
			get
			{
				return !this.fields.IsNullOrEmpty<CustomAttributeNamedArgument>();
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x0002EF10 File Offset: 0x0002D110
		public Collection<CustomAttributeNamedArgument> Fields
		{
			get
			{
				if (this.fields == null)
				{
					Interlocked.CompareExchange<Collection<CustomAttributeNamedArgument>>(ref this.fields, new Collection<CustomAttributeNamedArgument>(), null);
				}
				return this.fields;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000F62 RID: 3938 RVA: 0x0002EF32 File Offset: 0x0002D132
		public bool HasProperties
		{
			get
			{
				return !this.properties.IsNullOrEmpty<CustomAttributeNamedArgument>();
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0002EF42 File Offset: 0x0002D142
		public Collection<CustomAttributeNamedArgument> Properties
		{
			get
			{
				if (this.properties == null)
				{
					Interlocked.CompareExchange<Collection<CustomAttributeNamedArgument>>(ref this.properties, new Collection<CustomAttributeNamedArgument>(), null);
				}
				return this.properties;
			}
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x0002EF64 File Offset: 0x0002D164
		public SecurityAttribute(TypeReference attributeType)
		{
			this.attribute_type = attributeType;
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0001908C File Offset: 0x0001728C
		bool ICustomAttribute.HasConstructorArguments
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x00003BBE File Offset: 0x00001DBE
		Collection<CustomAttributeArgument> ICustomAttribute.ConstructorArguments
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x040004F2 RID: 1266
		private TypeReference attribute_type;

		// Token: 0x040004F3 RID: 1267
		internal Collection<CustomAttributeNamedArgument> fields;

		// Token: 0x040004F4 RID: 1268
		internal Collection<CustomAttributeNamedArgument> properties;
	}
}
