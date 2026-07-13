using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000286 RID: 646
	internal sealed class InterfaceImplementation : ICustomAttributeProvider, IMetadataTokenProvider
	{
		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x0002FE1F File Offset: 0x0002E01F
		// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x0002FE27 File Offset: 0x0002E027
		public TypeReference InterfaceType
		{
			get
			{
				return this.interface_type;
			}
			set
			{
				this.interface_type = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x0002FE30 File Offset: 0x0002E030
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.type != null && this.GetHasCustomAttributes(this.type.Module);
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0002FE64 File Offset: 0x0002E064
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				if (this.type == null)
				{
					if (this.custom_attributes == null)
					{
						Interlocked.CompareExchange<Collection<CustomAttribute>>(ref this.custom_attributes, new Collection<CustomAttribute>(), null);
					}
					return this.custom_attributes;
				}
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.type.Module);
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x0002FEBB File Offset: 0x0002E0BB
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x0002FEC3 File Offset: 0x0002E0C3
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

		// Token: 0x06000FEA RID: 4074 RVA: 0x0002FECC File Offset: 0x0002E0CC
		internal InterfaceImplementation(TypeReference interfaceType, MetadataToken token)
		{
			this.interface_type = interfaceType;
			this.token = token;
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0002FEE2 File Offset: 0x0002E0E2
		public InterfaceImplementation(TypeReference interfaceType)
		{
			Mixin.CheckType(interfaceType, Mixin.Argument.interfaceType);
			this.interface_type = interfaceType;
			this.token = new MetadataToken(TokenType.InterfaceImpl);
		}

		// Token: 0x04000561 RID: 1377
		internal TypeDefinition type;

		// Token: 0x04000562 RID: 1378
		internal MetadataToken token;

		// Token: 0x04000563 RID: 1379
		private TypeReference interface_type;

		// Token: 0x04000564 RID: 1380
		private Collection<CustomAttribute> custom_attributes;
	}
}
