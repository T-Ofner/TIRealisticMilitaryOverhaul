using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Mono.Cecil.Cil;
using Mono.Cecil.Metadata;
using Mono.Cecil.PE;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200025D RID: 605
	internal sealed class ModuleDefinition : ModuleReference, ICustomAttributeProvider, IMetadataTokenProvider, ICustomDebugInformationProvider, IDisposable
	{
		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x0002CF06 File Offset: 0x0002B106
		public bool IsMain
		{
			get
			{
				return this.kind != ModuleKind.NetModule;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0002CF14 File Offset: 0x0002B114
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x0002CF1C File Offset: 0x0002B11C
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

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x0002CF25 File Offset: 0x0002B125
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x0002CF2D File Offset: 0x0002B12D
		public MetadataKind MetadataKind
		{
			get
			{
				return this.metadata_kind;
			}
			set
			{
				this.metadata_kind = value;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0002CF36 File Offset: 0x0002B136
		internal WindowsRuntimeProjections Projections
		{
			get
			{
				if (this.projections == null)
				{
					Interlocked.CompareExchange<WindowsRuntimeProjections>(ref this.projections, new WindowsRuntimeProjections(this), null);
				}
				return this.projections;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x0002CF59 File Offset: 0x0002B159
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x0002CF61 File Offset: 0x0002B161
		public TargetRuntime Runtime
		{
			get
			{
				return this.runtime;
			}
			set
			{
				this.runtime = value;
				this.runtime_version = this.runtime.RuntimeVersionString();
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0002CF7B File Offset: 0x0002B17B
		// (set) Token: 0x06000E39 RID: 3641 RVA: 0x0002CF83 File Offset: 0x0002B183
		public string RuntimeVersion
		{
			get
			{
				return this.runtime_version;
			}
			set
			{
				this.runtime_version = value;
				this.runtime = this.runtime_version.ParseRuntime();
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x0002CF9D File Offset: 0x0002B19D
		// (set) Token: 0x06000E3B RID: 3643 RVA: 0x0002CFA5 File Offset: 0x0002B1A5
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

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x0002CFAE File Offset: 0x0002B1AE
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x0002CFB6 File Offset: 0x0002B1B6
		public ModuleAttributes Attributes
		{
			get
			{
				return this.attributes;
			}
			set
			{
				this.attributes = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0002CFBF File Offset: 0x0002B1BF
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x0002CFC7 File Offset: 0x0002B1C7
		public ModuleCharacteristics Characteristics
		{
			get
			{
				return this.characteristics;
			}
			set
			{
				this.characteristics = value;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0002CFD0 File Offset: 0x0002B1D0
		[Obsolete("Use FileName")]
		public string FullyQualifiedName
		{
			get
			{
				return this.file_name;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0002CFD0 File Offset: 0x0002B1D0
		public string FileName
		{
			get
			{
				return this.file_name;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0002CFD8 File Offset: 0x0002B1D8
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x0002CFE0 File Offset: 0x0002B1E0
		public Guid Mvid
		{
			get
			{
				return this.mvid;
			}
			set
			{
				this.mvid = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x0002CFE9 File Offset: 0x0002B1E9
		internal bool HasImage
		{
			get
			{
				return this.Image != null;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0002CFF4 File Offset: 0x0002B1F4
		public bool HasSymbols
		{
			get
			{
				return this.symbol_reader != null;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x0002CFFF File Offset: 0x0002B1FF
		public ISymbolReader SymbolReader
		{
			get
			{
				return this.symbol_reader;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x0001BC03 File Offset: 0x00019E03
		public override MetadataScopeType MetadataScopeType
		{
			get
			{
				return MetadataScopeType.ModuleDefinition;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0002D007 File Offset: 0x0002B207
		public AssemblyDefinition Assembly
		{
			get
			{
				return this.assembly;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0002D00F File Offset: 0x0002B20F
		internal IReflectionImporter ReflectionImporter
		{
			get
			{
				if (this.reflection_importer == null)
				{
					Interlocked.CompareExchange<IReflectionImporter>(ref this.reflection_importer, new DefaultReflectionImporter(this), null);
				}
				return this.reflection_importer;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x0002D032 File Offset: 0x0002B232
		internal IMetadataImporter MetadataImporter
		{
			get
			{
				if (this.metadata_importer == null)
				{
					Interlocked.CompareExchange<IMetadataImporter>(ref this.metadata_importer, new DefaultMetadataImporter(this), null);
				}
				return this.metadata_importer;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0002D058 File Offset: 0x0002B258
		public IAssemblyResolver AssemblyResolver
		{
			get
			{
				if (this.assembly_resolver.value == null)
				{
					object obj = this.module_lock;
					lock (obj)
					{
						this.assembly_resolver = Disposable.Owned<IAssemblyResolver>(new DefaultAssemblyResolver());
					}
				}
				return this.assembly_resolver.value;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x0002D0BC File Offset: 0x0002B2BC
		public IMetadataResolver MetadataResolver
		{
			get
			{
				if (this.metadata_resolver == null)
				{
					Interlocked.CompareExchange<IMetadataResolver>(ref this.metadata_resolver, new MetadataResolver(this.AssemblyResolver), null);
				}
				return this.metadata_resolver;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0002D0E4 File Offset: 0x0002B2E4
		public TypeSystem TypeSystem
		{
			get
			{
				if (this.type_system == null)
				{
					Interlocked.CompareExchange<TypeSystem>(ref this.type_system, TypeSystem.CreateTypeSystem(this), null);
				}
				return this.type_system;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0002D107 File Offset: 0x0002B307
		public bool HasAssemblyReferences
		{
			get
			{
				if (this.references != null)
				{
					return this.references.Count > 0;
				}
				return this.HasImage && this.Image.HasTable(Table.AssemblyRef);
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0002D138 File Offset: 0x0002B338
		public Collection<AssemblyNameReference> AssemblyReferences
		{
			get
			{
				if (this.references != null)
				{
					return this.references;
				}
				if (this.HasImage)
				{
					return this.Read<ModuleDefinition, Collection<AssemblyNameReference>>(ref this.references, this, (ModuleDefinition _, MetadataReader reader) => reader.ReadAssemblyReferences());
				}
				Interlocked.CompareExchange<Collection<AssemblyNameReference>>(ref this.references, new Collection<AssemblyNameReference>(), null);
				return this.references;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x0002D1A1 File Offset: 0x0002B3A1
		public bool HasModuleReferences
		{
			get
			{
				if (this.modules != null)
				{
					return this.modules.Count > 0;
				}
				return this.HasImage && this.Image.HasTable(Table.ModuleRef);
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0002D1D4 File Offset: 0x0002B3D4
		public Collection<ModuleReference> ModuleReferences
		{
			get
			{
				if (this.modules != null)
				{
					return this.modules;
				}
				if (this.HasImage)
				{
					return this.Read<ModuleDefinition, Collection<ModuleReference>>(ref this.modules, this, (ModuleDefinition _, MetadataReader reader) => reader.ReadModuleReferences());
				}
				Interlocked.CompareExchange<Collection<ModuleReference>>(ref this.modules, new Collection<ModuleReference>(), null);
				return this.modules;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x0002D240 File Offset: 0x0002B440
		public bool HasResources
		{
			get
			{
				if (this.resources != null)
				{
					return this.resources.Count > 0;
				}
				if (!this.HasImage)
				{
					return false;
				}
				if (!this.Image.HasTable(Table.ManifestResource))
				{
					return this.Read<ModuleDefinition, bool>(this, (ModuleDefinition _, MetadataReader reader) => reader.HasFileResource());
				}
				return true;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0002D2A8 File Offset: 0x0002B4A8
		public Collection<Resource> Resources
		{
			get
			{
				if (this.resources != null)
				{
					return this.resources;
				}
				if (this.HasImage)
				{
					return this.Read<ModuleDefinition, Collection<Resource>>(ref this.resources, this, (ModuleDefinition _, MetadataReader reader) => reader.ReadResources());
				}
				Interlocked.CompareExchange<Collection<Resource>>(ref this.resources, new Collection<Resource>(), null);
				return this.resources;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0002D311 File Offset: 0x0002B511
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.GetHasCustomAttributes(this);
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x0002D331 File Offset: 0x0002B531
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this);
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0002D34A File Offset: 0x0002B54A
		public bool HasTypes
		{
			get
			{
				if (this.types != null)
				{
					return this.types.Count > 0;
				}
				return this.HasImage && this.Image.HasTable(Table.TypeDef);
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x0002D37C File Offset: 0x0002B57C
		public Collection<TypeDefinition> Types
		{
			get
			{
				if (this.types != null)
				{
					return this.types;
				}
				if (this.HasImage)
				{
					return this.Read<ModuleDefinition, TypeDefinitionCollection>(ref this.types, this, (ModuleDefinition _, MetadataReader reader) => reader.ReadTypes());
				}
				Interlocked.CompareExchange<TypeDefinitionCollection>(ref this.types, new TypeDefinitionCollection(this), null);
				return this.types;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0002D3E6 File Offset: 0x0002B5E6
		public bool HasExportedTypes
		{
			get
			{
				if (this.exported_types != null)
				{
					return this.exported_types.Count > 0;
				}
				return this.HasImage && this.Image.HasTable(Table.ExportedType);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0002D418 File Offset: 0x0002B618
		public Collection<ExportedType> ExportedTypes
		{
			get
			{
				if (this.exported_types != null)
				{
					return this.exported_types;
				}
				if (this.HasImage)
				{
					return this.Read<ModuleDefinition, Collection<ExportedType>>(ref this.exported_types, this, (ModuleDefinition _, MetadataReader reader) => reader.ReadExportedTypes());
				}
				Interlocked.CompareExchange<Collection<ExportedType>>(ref this.exported_types, new Collection<ExportedType>(), null);
				return this.exported_types;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0002D484 File Offset: 0x0002B684
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x0002D4EB File Offset: 0x0002B6EB
		public MethodDefinition EntryPoint
		{
			get
			{
				if (this.entry_point_set)
				{
					return this.entry_point;
				}
				if (this.HasImage)
				{
					this.Read<ModuleDefinition, MethodDefinition>(ref this.entry_point, this, (ModuleDefinition _, MetadataReader reader) => reader.ReadEntryPoint());
				}
				else
				{
					this.entry_point = null;
				}
				this.entry_point_set = true;
				return this.entry_point;
			}
			set
			{
				this.entry_point = value;
				this.entry_point_set = true;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x0002D4FB File Offset: 0x0002B6FB
		public bool HasCustomDebugInformations
		{
			get
			{
				return this.custom_infos != null && this.custom_infos.Count > 0;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0002D515 File Offset: 0x0002B715
		public Collection<CustomDebugInformation> CustomDebugInformations
		{
			get
			{
				if (this.custom_infos == null)
				{
					Interlocked.CompareExchange<Collection<CustomDebugInformation>>(ref this.custom_infos, new Collection<CustomDebugInformation>(), null);
				}
				return this.custom_infos;
			}
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x0002D537 File Offset: 0x0002B737
		internal ModuleDefinition()
		{
			this.MetadataSystem = new MetadataSystem();
			this.token = new MetadataToken(TokenType.Module, 1);
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0002D570 File Offset: 0x0002B770
		internal ModuleDefinition(Image image)
			: this()
		{
			this.Image = image;
			this.kind = image.Kind;
			this.RuntimeVersion = image.RuntimeVersion;
			this.architecture = image.Architecture;
			this.attributes = image.Attributes;
			this.characteristics = image.DllCharacteristics;
			this.linker_version = image.LinkerVersion;
			this.subsystem_major = image.SubSystemMajor;
			this.subsystem_minor = image.SubSystemMinor;
			this.file_name = image.FileName;
			this.timestamp = image.Timestamp;
			this.reader = new MetadataReader(this);
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0002D60E File Offset: 0x0002B80E
		public void Dispose()
		{
			if (this.Image != null)
			{
				this.Image.Dispose();
			}
			if (this.symbol_reader != null)
			{
				this.symbol_reader.Dispose();
			}
			if (this.assembly_resolver.value != null)
			{
				this.assembly_resolver.Dispose();
			}
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0002D64E File Offset: 0x0002B84E
		public bool HasTypeReference(string fullName)
		{
			return this.HasTypeReference(string.Empty, fullName);
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0002D65C File Offset: 0x0002B85C
		public bool HasTypeReference(string scope, string fullName)
		{
			Mixin.CheckFullName(fullName);
			return this.HasImage && this.GetTypeReference(scope, fullName) != null;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0002D679 File Offset: 0x0002B879
		public bool TryGetTypeReference(string fullName, out TypeReference type)
		{
			return this.TryGetTypeReference(string.Empty, fullName, out type);
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0002D688 File Offset: 0x0002B888
		public bool TryGetTypeReference(string scope, string fullName, out TypeReference type)
		{
			Mixin.CheckFullName(fullName);
			if (!this.HasImage)
			{
				type = null;
				return false;
			}
			TypeReference typeReference;
			type = (typeReference = this.GetTypeReference(scope, fullName));
			return typeReference != null;
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0002D6B8 File Offset: 0x0002B8B8
		private TypeReference GetTypeReference(string scope, string fullname)
		{
			return this.Read<Row<string, string>, TypeReference>(new Row<string, string>(scope, fullname), (Row<string, string> row, MetadataReader reader) => reader.GetTypeReference(row.Col1, row.Col2));
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0002D6E6 File Offset: 0x0002B8E6
		public IEnumerable<TypeReference> GetTypeReferences()
		{
			if (!this.HasImage)
			{
				return Empty<TypeReference>.Array;
			}
			return this.Read<ModuleDefinition, IEnumerable<TypeReference>>(this, (ModuleDefinition _, MetadataReader reader) => reader.GetTypeReferences());
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0002D71C File Offset: 0x0002B91C
		public IEnumerable<MemberReference> GetMemberReferences()
		{
			if (!this.HasImage)
			{
				return Empty<MemberReference>.Array;
			}
			return this.Read<ModuleDefinition, IEnumerable<MemberReference>>(this, (ModuleDefinition _, MetadataReader reader) => reader.GetMemberReferences());
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0002D752 File Offset: 0x0002B952
		public IEnumerable<CustomAttribute> GetCustomAttributes()
		{
			if (!this.HasImage)
			{
				return Empty<CustomAttribute>.Array;
			}
			return this.Read<ModuleDefinition, IEnumerable<CustomAttribute>>(this, (ModuleDefinition _, MetadataReader reader) => reader.GetCustomAttributes());
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0002D788 File Offset: 0x0002B988
		public TypeReference GetType(string fullName, bool runtimeName)
		{
			if (!runtimeName)
			{
				return this.GetType(fullName);
			}
			return TypeParser.ParseType(this, fullName, true);
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x0002D79D File Offset: 0x0002B99D
		public TypeDefinition GetType(string fullName)
		{
			Mixin.CheckFullName(fullName);
			if (fullName.IndexOf('/') > 0)
			{
				return this.GetNestedType(fullName);
			}
			return ((TypeDefinitionCollection)this.Types).GetType(fullName);
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0002D7C9 File Offset: 0x0002B9C9
		public TypeDefinition GetType(string @namespace, string name)
		{
			Mixin.CheckName(name);
			return ((TypeDefinitionCollection)this.Types).GetType(@namespace ?? string.Empty, name);
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0002D7EC File Offset: 0x0002B9EC
		public IEnumerable<TypeDefinition> GetTypes()
		{
			return ModuleDefinition.GetTypes(this.Types);
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0002D7F9 File Offset: 0x0002B9F9
		private static IEnumerable<TypeDefinition> GetTypes(Collection<TypeDefinition> types)
		{
			int num;
			for (int i = 0; i < types.Count; i = num + 1)
			{
				TypeDefinition type = types[i];
				yield return type;
				if (type.HasNestedTypes)
				{
					foreach (TypeDefinition typeDefinition in ModuleDefinition.GetTypes(type.NestedTypes))
					{
						yield return typeDefinition;
					}
					IEnumerator<TypeDefinition> enumerator = null;
					type = null;
				}
				num = i;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x0002D80C File Offset: 0x0002BA0C
		private TypeDefinition GetNestedType(string fullname)
		{
			string[] array = fullname.Split(new char[] { '/' });
			TypeDefinition typeDefinition = this.GetType(array[0]);
			if (typeDefinition == null)
			{
				return null;
			}
			for (int i = 1; i < array.Length; i++)
			{
				TypeDefinition nestedType = typeDefinition.GetNestedType(array[i]);
				if (nestedType == null)
				{
					return null;
				}
				typeDefinition = nestedType;
			}
			return typeDefinition;
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x0002D85A File Offset: 0x0002BA5A
		internal FieldDefinition Resolve(FieldReference field)
		{
			return this.MetadataResolver.Resolve(field);
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0002D868 File Offset: 0x0002BA68
		internal MethodDefinition Resolve(MethodReference method)
		{
			return this.MetadataResolver.Resolve(method);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0002D876 File Offset: 0x0002BA76
		internal TypeDefinition Resolve(TypeReference type)
		{
			return this.MetadataResolver.Resolve(type);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x0002D884 File Offset: 0x0002BA84
		private static void CheckContext(IGenericParameterProvider context, ModuleDefinition module)
		{
			if (context == null)
			{
				return;
			}
			if (context.Module != module)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x0002D899 File Offset: 0x0002BA99
		[Obsolete("Use ImportReference", false)]
		public TypeReference Import(Type type)
		{
			return this.ImportReference(type, null);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0002D899 File Offset: 0x0002BA99
		public TypeReference ImportReference(Type type)
		{
			return this.ImportReference(type, null);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x0002D8A3 File Offset: 0x0002BAA3
		[Obsolete("Use ImportReference", false)]
		public TypeReference Import(Type type, IGenericParameterProvider context)
		{
			return this.ImportReference(type, context);
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0002D8AD File Offset: 0x0002BAAD
		public TypeReference ImportReference(Type type, IGenericParameterProvider context)
		{
			Mixin.CheckType(type);
			ModuleDefinition.CheckContext(context, this);
			return this.ReflectionImporter.ImportReference(type, context);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0002D8C9 File Offset: 0x0002BAC9
		[Obsolete("Use ImportReference", false)]
		public FieldReference Import(FieldInfo field)
		{
			return this.ImportReference(field, null);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0002D8D3 File Offset: 0x0002BAD3
		[Obsolete("Use ImportReference", false)]
		public FieldReference Import(FieldInfo field, IGenericParameterProvider context)
		{
			return this.ImportReference(field, context);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0002D8C9 File Offset: 0x0002BAC9
		public FieldReference ImportReference(FieldInfo field)
		{
			return this.ImportReference(field, null);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0002D8DD File Offset: 0x0002BADD
		public FieldReference ImportReference(FieldInfo field, IGenericParameterProvider context)
		{
			Mixin.CheckField(field);
			ModuleDefinition.CheckContext(context, this);
			return this.ReflectionImporter.ImportReference(field, context);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0002D8F9 File Offset: 0x0002BAF9
		[Obsolete("Use ImportReference", false)]
		public MethodReference Import(MethodBase method)
		{
			return this.ImportReference(method, null);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x0002D903 File Offset: 0x0002BB03
		[Obsolete("Use ImportReference", false)]
		public MethodReference Import(MethodBase method, IGenericParameterProvider context)
		{
			return this.ImportReference(method, context);
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x0002D8F9 File Offset: 0x0002BAF9
		public MethodReference ImportReference(MethodBase method)
		{
			return this.ImportReference(method, null);
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x0002D90D File Offset: 0x0002BB0D
		public MethodReference ImportReference(MethodBase method, IGenericParameterProvider context)
		{
			Mixin.CheckMethod(method);
			ModuleDefinition.CheckContext(context, this);
			return this.ReflectionImporter.ImportReference(method, context);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0002D929 File Offset: 0x0002BB29
		[Obsolete("Use ImportReference", false)]
		public TypeReference Import(TypeReference type)
		{
			return this.ImportReference(type, null);
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x0002D933 File Offset: 0x0002BB33
		[Obsolete("Use ImportReference", false)]
		public TypeReference Import(TypeReference type, IGenericParameterProvider context)
		{
			return this.ImportReference(type, context);
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0002D929 File Offset: 0x0002BB29
		public TypeReference ImportReference(TypeReference type)
		{
			return this.ImportReference(type, null);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x0002D93D File Offset: 0x0002BB3D
		public TypeReference ImportReference(TypeReference type, IGenericParameterProvider context)
		{
			Mixin.CheckType(type);
			if (type.Module == this)
			{
				return type;
			}
			ModuleDefinition.CheckContext(context, this);
			return this.MetadataImporter.ImportReference(type, context);
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0002D964 File Offset: 0x0002BB64
		[Obsolete("Use ImportReference", false)]
		public FieldReference Import(FieldReference field)
		{
			return this.ImportReference(field, null);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x0002D96E File Offset: 0x0002BB6E
		[Obsolete("Use ImportReference", false)]
		public FieldReference Import(FieldReference field, IGenericParameterProvider context)
		{
			return this.ImportReference(field, context);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0002D964 File Offset: 0x0002BB64
		public FieldReference ImportReference(FieldReference field)
		{
			return this.ImportReference(field, null);
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0002D978 File Offset: 0x0002BB78
		public FieldReference ImportReference(FieldReference field, IGenericParameterProvider context)
		{
			Mixin.CheckField(field);
			if (field.Module == this)
			{
				return field;
			}
			ModuleDefinition.CheckContext(context, this);
			return this.MetadataImporter.ImportReference(field, context);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0002D99F File Offset: 0x0002BB9F
		[Obsolete("Use ImportReference", false)]
		public MethodReference Import(MethodReference method)
		{
			return this.ImportReference(method, null);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0002D9A9 File Offset: 0x0002BBA9
		[Obsolete("Use ImportReference", false)]
		public MethodReference Import(MethodReference method, IGenericParameterProvider context)
		{
			return this.ImportReference(method, context);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0002D99F File Offset: 0x0002BB9F
		public MethodReference ImportReference(MethodReference method)
		{
			return this.ImportReference(method, null);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0002D9B3 File Offset: 0x0002BBB3
		public MethodReference ImportReference(MethodReference method, IGenericParameterProvider context)
		{
			Mixin.CheckMethod(method);
			if (method.Module == this)
			{
				return method;
			}
			ModuleDefinition.CheckContext(context, this);
			return this.MetadataImporter.ImportReference(method, context);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0002D9DA File Offset: 0x0002BBDA
		public IMetadataTokenProvider LookupToken(int token)
		{
			return this.LookupToken(new MetadataToken((uint)token));
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0002D9E8 File Offset: 0x0002BBE8
		public IMetadataTokenProvider LookupToken(MetadataToken token)
		{
			return this.Read<MetadataToken, IMetadataTokenProvider>(token, (MetadataToken t, MetadataReader reader) => reader.LookupToken(t));
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x0002DA10 File Offset: 0x0002BC10
		public void ImmediateRead()
		{
			if (!this.HasImage)
			{
				return;
			}
			this.ReadingMode = ReadingMode.Immediate;
			new ImmediateModuleReader(this.Image).ReadModule(this, true);
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x0002DA34 File Offset: 0x0002BC34
		internal object SyncRoot
		{
			get
			{
				return this.module_lock;
			}
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0002DA3C File Offset: 0x0002BC3C
		internal void Read<TItem>(TItem item, Action<TItem, MetadataReader> read)
		{
			object obj = this.module_lock;
			lock (obj)
			{
				int position = this.reader.position;
				IGenericContext context = this.reader.context;
				read(item, this.reader);
				this.reader.position = position;
				this.reader.context = context;
			}
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0002DAB4 File Offset: 0x0002BCB4
		internal TRet Read<TItem, TRet>(TItem item, Func<TItem, MetadataReader, TRet> read)
		{
			object obj = this.module_lock;
			TRet tret2;
			lock (obj)
			{
				int position = this.reader.position;
				IGenericContext context = this.reader.context;
				TRet tret = read(item, this.reader);
				this.reader.position = position;
				this.reader.context = context;
				tret2 = tret;
			}
			return tret2;
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x0002DB30 File Offset: 0x0002BD30
		internal TRet Read<TItem, TRet>(ref TRet variable, TItem item, Func<TItem, MetadataReader, TRet> read) where TRet : class
		{
			object obj = this.module_lock;
			TRet tret;
			lock (obj)
			{
				if (variable != null)
				{
					tret = variable;
				}
				else
				{
					int position = this.reader.position;
					IGenericContext context = this.reader.context;
					TRet tret2 = read(item, this.reader);
					this.reader.position = position;
					this.reader.context = context;
					tret = (variable = tret2);
				}
			}
			return tret;
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x0002DBD4 File Offset: 0x0002BDD4
		public bool HasDebugHeader
		{
			get
			{
				return this.Image != null && this.Image.DebugHeader != null;
			}
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x0002DBEE File Offset: 0x0002BDEE
		public ImageDebugHeader GetDebugHeader()
		{
			return this.Image.DebugHeader ?? new ImageDebugHeader();
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x0002DC04 File Offset: 0x0002BE04
		public static ModuleDefinition CreateModule(string name, ModuleKind kind)
		{
			return ModuleDefinition.CreateModule(name, new ModuleParameters
			{
				Kind = kind
			});
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x0002DC18 File Offset: 0x0002BE18
		public static ModuleDefinition CreateModule(string name, ModuleParameters parameters)
		{
			Mixin.CheckName(name);
			Mixin.CheckParameters(parameters);
			ModuleDefinition moduleDefinition = new ModuleDefinition
			{
				Name = name,
				kind = parameters.Kind,
				timestamp = (parameters.Timestamp ?? Mixin.GetTimestamp()),
				Runtime = parameters.Runtime,
				architecture = parameters.Architecture,
				mvid = Guid.NewGuid(),
				Attributes = ModuleAttributes.ILOnly,
				Characteristics = (ModuleCharacteristics.DynamicBase | ModuleCharacteristics.NoSEH | ModuleCharacteristics.NXCompat | ModuleCharacteristics.TerminalServerAware)
			};
			if (parameters.AssemblyResolver != null)
			{
				moduleDefinition.assembly_resolver = Disposable.NotOwned<IAssemblyResolver>(parameters.AssemblyResolver);
			}
			if (parameters.MetadataResolver != null)
			{
				moduleDefinition.metadata_resolver = parameters.MetadataResolver;
			}
			if (parameters.MetadataImporterProvider != null)
			{
				moduleDefinition.metadata_importer = parameters.MetadataImporterProvider.GetMetadataImporter(moduleDefinition);
			}
			if (parameters.ReflectionImporterProvider != null)
			{
				moduleDefinition.reflection_importer = parameters.ReflectionImporterProvider.GetReflectionImporter(moduleDefinition);
			}
			if (parameters.Kind != ModuleKind.NetModule)
			{
				AssemblyDefinition assemblyDefinition = new AssemblyDefinition();
				moduleDefinition.assembly = assemblyDefinition;
				moduleDefinition.assembly.Name = ModuleDefinition.CreateAssemblyName(name);
				assemblyDefinition.main_module = moduleDefinition;
			}
			moduleDefinition.Types.Add(new TypeDefinition(string.Empty, "<Module>", TypeAttributes.NotPublic));
			return moduleDefinition;
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x0002DD4E File Offset: 0x0002BF4E
		private static AssemblyNameDefinition CreateAssemblyName(string name)
		{
			if (name.EndsWith(".dll") || name.EndsWith(".exe"))
			{
				name = name.Substring(0, name.Length - 4);
			}
			return new AssemblyNameDefinition(name, Mixin.ZeroVersion);
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x0002DD88 File Offset: 0x0002BF88
		public void ReadSymbols()
		{
			if (string.IsNullOrEmpty(this.file_name))
			{
				throw new InvalidOperationException();
			}
			DefaultSymbolReaderProvider defaultSymbolReaderProvider = new DefaultSymbolReaderProvider(true);
			this.ReadSymbols(defaultSymbolReaderProvider.GetSymbolReader(this, this.file_name), true);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x0002DDC3 File Offset: 0x0002BFC3
		public void ReadSymbols(ISymbolReader reader)
		{
			this.ReadSymbols(reader, true);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0002DDD0 File Offset: 0x0002BFD0
		public void ReadSymbols(ISymbolReader reader, bool throwIfSymbolsAreNotMaching)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.symbol_reader = reader;
			if (this.symbol_reader.ProcessDebugHeader(this.GetDebugHeader()))
			{
				if (this.HasImage && this.ReadingMode == ReadingMode.Immediate)
				{
					new ImmediateModuleReader(this.Image).ReadSymbols(this);
				}
				return;
			}
			this.symbol_reader = null;
			if (throwIfSymbolsAreNotMaching)
			{
				throw new SymbolsNotMatchingException("Symbols were found but are not matching the assembly");
			}
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x0002DE3D File Offset: 0x0002C03D
		public static ModuleDefinition ReadModule(string fileName)
		{
			return ModuleDefinition.ReadModule(fileName, new ReaderParameters(ReadingMode.Deferred));
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x0002DE4C File Offset: 0x0002C04C
		public static ModuleDefinition ReadModule(string fileName, ReaderParameters parameters)
		{
			Stream stream = ModuleDefinition.GetFileStream(fileName, FileMode.Open, parameters.ReadWrite ? FileAccess.ReadWrite : FileAccess.Read, FileShare.Read);
			if (parameters.InMemory)
			{
				MemoryStream memoryStream = new MemoryStream(stream.CanSeek ? ((int)stream.Length) : 0);
				using (stream)
				{
					stream.CopyTo(memoryStream);
				}
				memoryStream.Position = 0L;
				stream = memoryStream;
			}
			ModuleDefinition moduleDefinition;
			try
			{
				moduleDefinition = ModuleDefinition.ReadModule(Disposable.Owned<Stream>(stream), fileName, parameters);
			}
			catch (Exception)
			{
				stream.Dispose();
				throw;
			}
			return moduleDefinition;
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0002DEE4 File Offset: 0x0002C0E4
		private static Stream GetFileStream(string fileName, FileMode mode, FileAccess access, FileShare share)
		{
			Mixin.CheckFileName(fileName);
			return new FileStream(fileName, mode, access, share);
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0002DEF5 File Offset: 0x0002C0F5
		public static ModuleDefinition ReadModule(Stream stream)
		{
			return ModuleDefinition.ReadModule(stream, new ReaderParameters(ReadingMode.Deferred));
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0002DF03 File Offset: 0x0002C103
		public static ModuleDefinition ReadModule(Stream stream, ReaderParameters parameters)
		{
			Mixin.CheckStream(stream);
			Mixin.CheckReadSeek(stream);
			return ModuleDefinition.ReadModule(Disposable.NotOwned<Stream>(stream), stream.GetFileName(), parameters);
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x0002DF23 File Offset: 0x0002C123
		private static ModuleDefinition ReadModule(Disposable<Stream> stream, string fileName, ReaderParameters parameters)
		{
			Mixin.CheckParameters(parameters);
			return ModuleReader.CreateModule(ImageReader.ReadImage(stream, fileName), parameters);
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x0002DF38 File Offset: 0x0002C138
		public void Write(string fileName)
		{
			this.Write(fileName, new WriterParameters());
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0002DF48 File Offset: 0x0002C148
		public void Write(string fileName, WriterParameters parameters)
		{
			Mixin.CheckParameters(parameters);
			Stream fileStream = ModuleDefinition.GetFileStream(fileName, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
			ModuleWriter.WriteModule(this, Disposable.Owned<Stream>(fileStream), parameters);
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0002DF72 File Offset: 0x0002C172
		public void Write()
		{
			this.Write(new WriterParameters());
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x0002DF7F File Offset: 0x0002C17F
		public void Write(WriterParameters parameters)
		{
			if (!this.HasImage)
			{
				throw new InvalidOperationException();
			}
			this.Write(this.Image.Stream.value, parameters);
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0002DFA6 File Offset: 0x0002C1A6
		public void Write(Stream stream)
		{
			this.Write(stream, new WriterParameters());
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0002DFB4 File Offset: 0x0002C1B4
		public void Write(Stream stream, WriterParameters parameters)
		{
			Mixin.CheckStream(stream);
			Mixin.CheckWriteSeek(stream);
			Mixin.CheckParameters(parameters);
			ModuleWriter.WriteModule(this, Disposable.NotOwned<Stream>(stream), parameters);
		}

		// Token: 0x04000422 RID: 1058
		internal Image Image;

		// Token: 0x04000423 RID: 1059
		internal MetadataSystem MetadataSystem;

		// Token: 0x04000424 RID: 1060
		internal ReadingMode ReadingMode;

		// Token: 0x04000425 RID: 1061
		internal ISymbolReaderProvider SymbolReaderProvider;

		// Token: 0x04000426 RID: 1062
		internal ISymbolReader symbol_reader;

		// Token: 0x04000427 RID: 1063
		internal Disposable<IAssemblyResolver> assembly_resolver;

		// Token: 0x04000428 RID: 1064
		internal IMetadataResolver metadata_resolver;

		// Token: 0x04000429 RID: 1065
		internal TypeSystem type_system;

		// Token: 0x0400042A RID: 1066
		internal readonly MetadataReader reader;

		// Token: 0x0400042B RID: 1067
		private readonly string file_name;

		// Token: 0x0400042C RID: 1068
		internal string runtime_version;

		// Token: 0x0400042D RID: 1069
		internal ModuleKind kind;

		// Token: 0x0400042E RID: 1070
		private WindowsRuntimeProjections projections;

		// Token: 0x0400042F RID: 1071
		private MetadataKind metadata_kind;

		// Token: 0x04000430 RID: 1072
		private TargetRuntime runtime;

		// Token: 0x04000431 RID: 1073
		private TargetArchitecture architecture;

		// Token: 0x04000432 RID: 1074
		private ModuleAttributes attributes;

		// Token: 0x04000433 RID: 1075
		private ModuleCharacteristics characteristics;

		// Token: 0x04000434 RID: 1076
		private Guid mvid;

		// Token: 0x04000435 RID: 1077
		internal ushort linker_version = 8;

		// Token: 0x04000436 RID: 1078
		internal ushort subsystem_major = 4;

		// Token: 0x04000437 RID: 1079
		internal ushort subsystem_minor;

		// Token: 0x04000438 RID: 1080
		internal uint timestamp;

		// Token: 0x04000439 RID: 1081
		internal AssemblyDefinition assembly;

		// Token: 0x0400043A RID: 1082
		private MethodDefinition entry_point;

		// Token: 0x0400043B RID: 1083
		private bool entry_point_set;

		// Token: 0x0400043C RID: 1084
		internal IReflectionImporter reflection_importer;

		// Token: 0x0400043D RID: 1085
		internal IMetadataImporter metadata_importer;

		// Token: 0x0400043E RID: 1086
		private Collection<CustomAttribute> custom_attributes;

		// Token: 0x0400043F RID: 1087
		private Collection<AssemblyNameReference> references;

		// Token: 0x04000440 RID: 1088
		private Collection<ModuleReference> modules;

		// Token: 0x04000441 RID: 1089
		private Collection<Resource> resources;

		// Token: 0x04000442 RID: 1090
		private Collection<ExportedType> exported_types;

		// Token: 0x04000443 RID: 1091
		private TypeDefinitionCollection types;

		// Token: 0x04000444 RID: 1092
		internal Collection<CustomDebugInformation> custom_infos;

		// Token: 0x04000445 RID: 1093
		internal MetadataBuilder metadata_builder;

		// Token: 0x04000446 RID: 1094
		private readonly object module_lock = new object();
	}
}
