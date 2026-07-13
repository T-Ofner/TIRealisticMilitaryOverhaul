using System;

namespace Mono.Cecil
{
	// Token: 0x0200026A RID: 618
	internal abstract class ParameterReference : IMetadataTokenProvider
	{
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x0002E5DE File Offset: 0x0002C7DE
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x0002E5E6 File Offset: 0x0002C7E6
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

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0002E5EF File Offset: 0x0002C7EF
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x0002E5F7 File Offset: 0x0002C7F7
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x0002E5FF File Offset: 0x0002C7FF
		public TypeReference ParameterType
		{
			get
			{
				return this.parameter_type;
			}
			set
			{
				this.parameter_type = value;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0002E608 File Offset: 0x0002C808
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x0002E610 File Offset: 0x0002C810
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

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0002E619 File Offset: 0x0002C819
		internal ParameterReference(string name, TypeReference parameterType)
		{
			if (parameterType == null)
			{
				throw new ArgumentNullException("parameterType");
			}
			this.name = name ?? string.Empty;
			this.parameter_type = parameterType;
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0002E5DE File Offset: 0x0002C7DE
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x06000EF3 RID: 3827
		public abstract ParameterDefinition Resolve();

		// Token: 0x040004B1 RID: 1201
		private string name;

		// Token: 0x040004B2 RID: 1202
		internal int index = -1;

		// Token: 0x040004B3 RID: 1203
		protected TypeReference parameter_type;

		// Token: 0x040004B4 RID: 1204
		internal MetadataToken token;
	}
}
