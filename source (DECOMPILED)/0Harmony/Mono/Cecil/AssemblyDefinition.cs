using System;
using System.IO;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x020001C8 RID: 456
	internal sealed class AssemblyDefinition : ICustomAttributeProvider, IMetadataTokenProvider, ISecurityDeclarationProvider, IDisposable
	{
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x0001B923 File Offset: 0x00019B23
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x0001B92B File Offset: 0x00019B2B
		public AssemblyNameDefinition Name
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

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0001B934 File Offset: 0x00019B34
		public string FullName
		{
			get
			{
				if (this.name == null)
				{
					return string.Empty;
				}
				return this.name.FullName;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x0001B94F File Offset: 0x00019B4F
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x000193CD File Offset: 0x000175CD
		public MetadataToken MetadataToken
		{
			get
			{
				return new MetadataToken(TokenType.Assembly, 1);
			}
			set
			{
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x0001B95C File Offset: 0x00019B5C
		public Collection<ModuleDefinition> Modules
		{
			get
			{
				if (this.modules != null)
				{
					return this.modules;
				}
				if (this.main_module.HasImage)
				{
					return this.main_module.Read<AssemblyDefinition, Collection<ModuleDefinition>>(ref this.modules, this, (AssemblyDefinition _, MetadataReader reader) => reader.ReadModules());
				}
				Interlocked.CompareExchange<Collection<ModuleDefinition>>(ref this.modules, new Collection<ModuleDefinition>(1) { this.main_module }, null);
				return this.modules;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0001B9DC File Offset: 0x00019BDC
		public ModuleDefinition MainModule
		{
			get
			{
				return this.main_module;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x0001B9E4 File Offset: 0x00019BE4
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x0001B9F1 File Offset: 0x00019BF1
		public MethodDefinition EntryPoint
		{
			get
			{
				return this.main_module.EntryPoint;
			}
			set
			{
				this.main_module.EntryPoint = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x0001B9FF File Offset: 0x00019BFF
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.GetHasCustomAttributes(this.main_module);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0001BA24 File Offset: 0x00019C24
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.main_module);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x0001BA42 File Offset: 0x00019C42
		public bool HasSecurityDeclarations
		{
			get
			{
				if (this.security_declarations != null)
				{
					return this.security_declarations.Count > 0;
				}
				return this.GetHasSecurityDeclarations(this.main_module);
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x0001BA67 File Offset: 0x00019C67
		public Collection<SecurityDeclaration> SecurityDeclarations
		{
			get
			{
				return this.security_declarations ?? this.GetSecurityDeclarations(ref this.security_declarations, this.main_module);
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00002B15 File Offset: 0x00000D15
		internal AssemblyDefinition()
		{
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0001BA88 File Offset: 0x00019C88
		public void Dispose()
		{
			if (this.modules == null)
			{
				this.main_module.Dispose();
				return;
			}
			Collection<ModuleDefinition> collection = this.Modules;
			for (int i = 0; i < collection.Count; i++)
			{
				collection[i].Dispose();
			}
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0001BACD File Offset: 0x00019CCD
		public static AssemblyDefinition CreateAssembly(AssemblyNameDefinition assemblyName, string moduleName, ModuleKind kind)
		{
			return AssemblyDefinition.CreateAssembly(assemblyName, moduleName, new ModuleParameters
			{
				Kind = kind
			});
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0001BAE4 File Offset: 0x00019CE4
		public static AssemblyDefinition CreateAssembly(AssemblyNameDefinition assemblyName, string moduleName, ModuleParameters parameters)
		{
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			if (moduleName == null)
			{
				throw new ArgumentNullException("moduleName");
			}
			Mixin.CheckParameters(parameters);
			if (parameters.Kind == ModuleKind.NetModule)
			{
				throw new ArgumentException("kind");
			}
			AssemblyDefinition assembly = ModuleDefinition.CreateModule(moduleName, parameters).Assembly;
			assembly.Name = assemblyName;
			return assembly;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0001BB3A File Offset: 0x00019D3A
		public static AssemblyDefinition ReadAssembly(string fileName)
		{
			return AssemblyDefinition.ReadAssembly(ModuleDefinition.ReadModule(fileName));
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0001BB47 File Offset: 0x00019D47
		public static AssemblyDefinition ReadAssembly(string fileName, ReaderParameters parameters)
		{
			return AssemblyDefinition.ReadAssembly(ModuleDefinition.ReadModule(fileName, parameters));
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0001BB55 File Offset: 0x00019D55
		public static AssemblyDefinition ReadAssembly(Stream stream)
		{
			return AssemblyDefinition.ReadAssembly(ModuleDefinition.ReadModule(stream));
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0001BB62 File Offset: 0x00019D62
		public static AssemblyDefinition ReadAssembly(Stream stream, ReaderParameters parameters)
		{
			return AssemblyDefinition.ReadAssembly(ModuleDefinition.ReadModule(stream, parameters));
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0001BB70 File Offset: 0x00019D70
		private static AssemblyDefinition ReadAssembly(ModuleDefinition module)
		{
			AssemblyDefinition assembly = module.Assembly;
			if (assembly == null)
			{
				throw new ArgumentException();
			}
			return assembly;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0001BB81 File Offset: 0x00019D81
		public void Write(string fileName)
		{
			this.Write(fileName, new WriterParameters());
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0001BB8F File Offset: 0x00019D8F
		public void Write(string fileName, WriterParameters parameters)
		{
			this.main_module.Write(fileName, parameters);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0001BB9E File Offset: 0x00019D9E
		public void Write()
		{
			this.main_module.Write();
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0001BBAB File Offset: 0x00019DAB
		public void Write(WriterParameters parameters)
		{
			this.main_module.Write(parameters);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0001BBB9 File Offset: 0x00019DB9
		public void Write(Stream stream)
		{
			this.Write(stream, new WriterParameters());
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0001BBC7 File Offset: 0x00019DC7
		public void Write(Stream stream, WriterParameters parameters)
		{
			this.main_module.Write(stream, parameters);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0001BBD6 File Offset: 0x00019DD6
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000287 RID: 647
		private AssemblyNameDefinition name;

		// Token: 0x04000288 RID: 648
		internal ModuleDefinition main_module;

		// Token: 0x04000289 RID: 649
		private Collection<ModuleDefinition> modules;

		// Token: 0x0400028A RID: 650
		private Collection<CustomAttribute> custom_attributes;

		// Token: 0x0400028B RID: 651
		private Collection<SecurityDeclaration> security_declarations;
	}
}
