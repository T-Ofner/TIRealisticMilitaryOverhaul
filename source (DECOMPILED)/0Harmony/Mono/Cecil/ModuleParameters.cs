using System;

namespace Mono.Cecil
{
	// Token: 0x0200025B RID: 603
	internal sealed class ModuleParameters
	{
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0002CD99 File Offset: 0x0002AF99
		// (set) Token: 0x06000E0D RID: 3597 RVA: 0x0002CDA1 File Offset: 0x0002AFA1
		public ModuleKind Kind
		{
			get
			{
				return this.kind;
			}
			set
			{
				this.kind = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0002CDAA File Offset: 0x0002AFAA
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x0002CDB2 File Offset: 0x0002AFB2
		public TargetRuntime Runtime
		{
			get
			{
				return this.runtime;
			}
			set
			{
				this.runtime = value;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0002CDBB File Offset: 0x0002AFBB
		// (set) Token: 0x06000E11 RID: 3601 RVA: 0x0002CDC3 File Offset: 0x0002AFC3
		public uint? Timestamp
		{
			get
			{
				return this.timestamp;
			}
			set
			{
				this.timestamp = value;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0002CDCC File Offset: 0x0002AFCC
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x0002CDD4 File Offset: 0x0002AFD4
		public TargetArchitecture Architecture
		{
			get
			{
				return this.architecture;
			}
			set
			{
				this.architecture = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x0002CDDD File Offset: 0x0002AFDD
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x0002CDE5 File Offset: 0x0002AFE5
		public IAssemblyResolver AssemblyResolver
		{
			get
			{
				return this.assembly_resolver;
			}
			set
			{
				this.assembly_resolver = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0002CDEE File Offset: 0x0002AFEE
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x0002CDF6 File Offset: 0x0002AFF6
		public IMetadataResolver MetadataResolver
		{
			get
			{
				return this.metadata_resolver;
			}
			set
			{
				this.metadata_resolver = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0002CDFF File Offset: 0x0002AFFF
		// (set) Token: 0x06000E19 RID: 3609 RVA: 0x0002CE07 File Offset: 0x0002B007
		public IMetadataImporterProvider MetadataImporterProvider
		{
			get
			{
				return this.metadata_importer_provider;
			}
			set
			{
				this.metadata_importer_provider = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0002CE10 File Offset: 0x0002B010
		// (set) Token: 0x06000E1B RID: 3611 RVA: 0x0002CE18 File Offset: 0x0002B018
		public IReflectionImporterProvider ReflectionImporterProvider
		{
			get
			{
				return this.reflection_importer_provider;
			}
			set
			{
				this.reflection_importer_provider = value;
			}
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0002CE21 File Offset: 0x0002B021
		public ModuleParameters()
		{
			this.kind = ModuleKind.Dll;
			this.Runtime = ModuleParameters.GetCurrentRuntime();
			this.architecture = TargetArchitecture.I386;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0002CE46 File Offset: 0x0002B046
		private static TargetRuntime GetCurrentRuntime()
		{
			return typeof(object).Assembly.ImageRuntimeVersion.ParseRuntime();
		}

		// Token: 0x04000412 RID: 1042
		private ModuleKind kind;

		// Token: 0x04000413 RID: 1043
		private TargetRuntime runtime;

		// Token: 0x04000414 RID: 1044
		private uint? timestamp;

		// Token: 0x04000415 RID: 1045
		private TargetArchitecture architecture;

		// Token: 0x04000416 RID: 1046
		private IAssemblyResolver assembly_resolver;

		// Token: 0x04000417 RID: 1047
		private IMetadataResolver metadata_resolver;

		// Token: 0x04000418 RID: 1048
		private IMetadataImporterProvider metadata_importer_provider;

		// Token: 0x04000419 RID: 1049
		private IReflectionImporterProvider reflection_importer_provider;
	}
}
