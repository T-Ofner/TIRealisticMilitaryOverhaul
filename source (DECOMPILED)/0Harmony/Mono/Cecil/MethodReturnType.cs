using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000253 RID: 595
	internal sealed class MethodReturnType : IConstantProvider, IMetadataTokenProvider, ICustomAttributeProvider, IMarshalInfoProvider
	{
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0002C902 File Offset: 0x0002AB02
		public IMethodSignature Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x0002C90A File Offset: 0x0002AB0A
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x0002C912 File Offset: 0x0002AB12
		public TypeReference ReturnType
		{
			get
			{
				return this.return_type;
			}
			set
			{
				this.return_type = value;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0002C91B File Offset: 0x0002AB1B
		internal ParameterDefinition Parameter
		{
			get
			{
				if (this.parameter == null)
				{
					Interlocked.CompareExchange<ParameterDefinition>(ref this.parameter, new ParameterDefinition(this.return_type, this.method), null);
				}
				return this.parameter;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0002C949 File Offset: 0x0002AB49
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x0002C956 File Offset: 0x0002AB56
		public MetadataToken MetadataToken
		{
			get
			{
				return this.Parameter.MetadataToken;
			}
			set
			{
				this.Parameter.MetadataToken = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x0002C964 File Offset: 0x0002AB64
		// (set) Token: 0x06000DB8 RID: 3512 RVA: 0x0002C971 File Offset: 0x0002AB71
		public ParameterAttributes Attributes
		{
			get
			{
				return this.Parameter.Attributes;
			}
			set
			{
				this.Parameter.Attributes = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0002C97F File Offset: 0x0002AB7F
		// (set) Token: 0x06000DBA RID: 3514 RVA: 0x0002C98C File Offset: 0x0002AB8C
		public string Name
		{
			get
			{
				return this.Parameter.Name;
			}
			set
			{
				this.Parameter.Name = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0002C99A File Offset: 0x0002AB9A
		public bool HasCustomAttributes
		{
			get
			{
				return this.parameter != null && this.parameter.HasCustomAttributes;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x0002C9B1 File Offset: 0x0002ABB1
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.Parameter.CustomAttributes;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x0002C9BE File Offset: 0x0002ABBE
		// (set) Token: 0x06000DBE RID: 3518 RVA: 0x0002C9D5 File Offset: 0x0002ABD5
		public bool HasDefault
		{
			get
			{
				return this.parameter != null && this.parameter.HasDefault;
			}
			set
			{
				this.Parameter.HasDefault = value;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0002C9E3 File Offset: 0x0002ABE3
		// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x0002C9FA File Offset: 0x0002ABFA
		public bool HasConstant
		{
			get
			{
				return this.parameter != null && this.parameter.HasConstant;
			}
			set
			{
				this.Parameter.HasConstant = value;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x0002CA08 File Offset: 0x0002AC08
		// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x0002CA15 File Offset: 0x0002AC15
		public object Constant
		{
			get
			{
				return this.Parameter.Constant;
			}
			set
			{
				this.Parameter.Constant = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x0002CA23 File Offset: 0x0002AC23
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x0002CA3A File Offset: 0x0002AC3A
		public bool HasFieldMarshal
		{
			get
			{
				return this.parameter != null && this.parameter.HasFieldMarshal;
			}
			set
			{
				this.Parameter.HasFieldMarshal = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x0002CA48 File Offset: 0x0002AC48
		public bool HasMarshalInfo
		{
			get
			{
				return this.parameter != null && this.parameter.HasMarshalInfo;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0002CA5F File Offset: 0x0002AC5F
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x0002CA6C File Offset: 0x0002AC6C
		public MarshalInfo MarshalInfo
		{
			get
			{
				return this.Parameter.MarshalInfo;
			}
			set
			{
				this.Parameter.MarshalInfo = value;
			}
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0002CA7A File Offset: 0x0002AC7A
		public MethodReturnType(IMethodSignature method)
		{
			this.method = method;
		}

		// Token: 0x040003F5 RID: 1013
		internal IMethodSignature method;

		// Token: 0x040003F6 RID: 1014
		internal ParameterDefinition parameter;

		// Token: 0x040003F7 RID: 1015
		private TypeReference return_type;
	}
}
