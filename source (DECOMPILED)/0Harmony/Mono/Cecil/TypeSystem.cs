using System;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000290 RID: 656
	internal abstract class TypeSystem
	{
		// Token: 0x0600106A RID: 4202 RVA: 0x00031A9E File Offset: 0x0002FC9E
		private TypeSystem(ModuleDefinition module)
		{
			this.module = module;
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x00031AAD File Offset: 0x0002FCAD
		internal static TypeSystem CreateTypeSystem(ModuleDefinition module)
		{
			if (module.IsCoreLibrary())
			{
				return new TypeSystem.CoreTypeSystem(module);
			}
			return new TypeSystem.CommonTypeSystem(module);
		}

		// Token: 0x0600106C RID: 4204
		internal abstract TypeReference LookupType(string @namespace, string name);

		// Token: 0x0600106D RID: 4205 RVA: 0x00031AC4 File Offset: 0x0002FCC4
		private TypeReference LookupSystemType(ref TypeReference reference, string name, ElementType element_type)
		{
			object syncRoot = this.module.SyncRoot;
			TypeReference typeReference;
			lock (syncRoot)
			{
				if (reference != null)
				{
					typeReference = reference;
				}
				else
				{
					TypeReference typeReference2 = this.LookupType("System", name);
					typeReference2.etype = element_type;
					TypeReference typeReference3;
					reference = (typeReference3 = typeReference2);
					typeReference = typeReference3;
				}
			}
			return typeReference;
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x00031B2C File Offset: 0x0002FD2C
		private TypeReference LookupSystemValueType(ref TypeReference typeRef, string name, ElementType element_type)
		{
			object syncRoot = this.module.SyncRoot;
			TypeReference typeReference;
			lock (syncRoot)
			{
				if (typeRef != null)
				{
					typeReference = typeRef;
				}
				else
				{
					TypeReference typeReference2 = this.LookupType("System", name);
					typeReference2.etype = element_type;
					typeReference2.KnownValueType();
					TypeReference typeReference3;
					typeRef = (typeReference3 = typeReference2);
					typeReference = typeReference3;
				}
			}
			return typeReference;
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x00031B98 File Offset: 0x0002FD98
		[Obsolete("Use CoreLibrary")]
		public IMetadataScope Corlib
		{
			get
			{
				return this.CoreLibrary;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x00031BA0 File Offset: 0x0002FDA0
		public IMetadataScope CoreLibrary
		{
			get
			{
				TypeSystem.CommonTypeSystem commonTypeSystem = this as TypeSystem.CommonTypeSystem;
				if (commonTypeSystem == null)
				{
					return this.module;
				}
				return commonTypeSystem.GetCoreLibraryReference();
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x00031BC4 File Offset: 0x0002FDC4
		public TypeReference Object
		{
			get
			{
				return this.type_object ?? this.LookupSystemType(ref this.type_object, "Object", ElementType.Object);
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x00031BE3 File Offset: 0x0002FDE3
		public TypeReference Void
		{
			get
			{
				return this.type_void ?? this.LookupSystemType(ref this.type_void, "Void", ElementType.Void);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x00031C01 File Offset: 0x0002FE01
		public TypeReference Boolean
		{
			get
			{
				return this.type_bool ?? this.LookupSystemValueType(ref this.type_bool, "Boolean", ElementType.Boolean);
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x00031C1F File Offset: 0x0002FE1F
		public TypeReference Char
		{
			get
			{
				return this.type_char ?? this.LookupSystemValueType(ref this.type_char, "Char", ElementType.Char);
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x00031C3D File Offset: 0x0002FE3D
		public TypeReference SByte
		{
			get
			{
				return this.type_sbyte ?? this.LookupSystemValueType(ref this.type_sbyte, "SByte", ElementType.I1);
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x00031C5B File Offset: 0x0002FE5B
		public TypeReference Byte
		{
			get
			{
				return this.type_byte ?? this.LookupSystemValueType(ref this.type_byte, "Byte", ElementType.U1);
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x00031C79 File Offset: 0x0002FE79
		public TypeReference Int16
		{
			get
			{
				return this.type_int16 ?? this.LookupSystemValueType(ref this.type_int16, "Int16", ElementType.I2);
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x00031C97 File Offset: 0x0002FE97
		public TypeReference UInt16
		{
			get
			{
				return this.type_uint16 ?? this.LookupSystemValueType(ref this.type_uint16, "UInt16", ElementType.U2);
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x00031CB5 File Offset: 0x0002FEB5
		public TypeReference Int32
		{
			get
			{
				return this.type_int32 ?? this.LookupSystemValueType(ref this.type_int32, "Int32", ElementType.I4);
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x00031CD3 File Offset: 0x0002FED3
		public TypeReference UInt32
		{
			get
			{
				return this.type_uint32 ?? this.LookupSystemValueType(ref this.type_uint32, "UInt32", ElementType.U4);
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x00031CF2 File Offset: 0x0002FEF2
		public TypeReference Int64
		{
			get
			{
				return this.type_int64 ?? this.LookupSystemValueType(ref this.type_int64, "Int64", ElementType.I8);
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x00031D11 File Offset: 0x0002FF11
		public TypeReference UInt64
		{
			get
			{
				return this.type_uint64 ?? this.LookupSystemValueType(ref this.type_uint64, "UInt64", ElementType.U8);
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x00031D30 File Offset: 0x0002FF30
		public TypeReference Single
		{
			get
			{
				return this.type_single ?? this.LookupSystemValueType(ref this.type_single, "Single", ElementType.R4);
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x00031D4F File Offset: 0x0002FF4F
		public TypeReference Double
		{
			get
			{
				return this.type_double ?? this.LookupSystemValueType(ref this.type_double, "Double", ElementType.R8);
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x00031D6E File Offset: 0x0002FF6E
		public TypeReference IntPtr
		{
			get
			{
				return this.type_intptr ?? this.LookupSystemValueType(ref this.type_intptr, "IntPtr", ElementType.I);
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x00031D8D File Offset: 0x0002FF8D
		public TypeReference UIntPtr
		{
			get
			{
				return this.type_uintptr ?? this.LookupSystemValueType(ref this.type_uintptr, "UIntPtr", ElementType.U);
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x00031DAC File Offset: 0x0002FFAC
		public TypeReference String
		{
			get
			{
				return this.type_string ?? this.LookupSystemType(ref this.type_string, "String", ElementType.String);
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x00031DCB File Offset: 0x0002FFCB
		public TypeReference TypedReference
		{
			get
			{
				return this.type_typedref ?? this.LookupSystemValueType(ref this.type_typedref, "TypedReference", ElementType.TypedByRef);
			}
		}

		// Token: 0x0400059E RID: 1438
		private readonly ModuleDefinition module;

		// Token: 0x0400059F RID: 1439
		private TypeReference type_object;

		// Token: 0x040005A0 RID: 1440
		private TypeReference type_void;

		// Token: 0x040005A1 RID: 1441
		private TypeReference type_bool;

		// Token: 0x040005A2 RID: 1442
		private TypeReference type_char;

		// Token: 0x040005A3 RID: 1443
		private TypeReference type_sbyte;

		// Token: 0x040005A4 RID: 1444
		private TypeReference type_byte;

		// Token: 0x040005A5 RID: 1445
		private TypeReference type_int16;

		// Token: 0x040005A6 RID: 1446
		private TypeReference type_uint16;

		// Token: 0x040005A7 RID: 1447
		private TypeReference type_int32;

		// Token: 0x040005A8 RID: 1448
		private TypeReference type_uint32;

		// Token: 0x040005A9 RID: 1449
		private TypeReference type_int64;

		// Token: 0x040005AA RID: 1450
		private TypeReference type_uint64;

		// Token: 0x040005AB RID: 1451
		private TypeReference type_single;

		// Token: 0x040005AC RID: 1452
		private TypeReference type_double;

		// Token: 0x040005AD RID: 1453
		private TypeReference type_intptr;

		// Token: 0x040005AE RID: 1454
		private TypeReference type_uintptr;

		// Token: 0x040005AF RID: 1455
		private TypeReference type_string;

		// Token: 0x040005B0 RID: 1456
		private TypeReference type_typedref;

		// Token: 0x02000291 RID: 657
		private sealed class CoreTypeSystem : TypeSystem
		{
			// Token: 0x06001083 RID: 4227 RVA: 0x00031DEA File Offset: 0x0002FFEA
			public CoreTypeSystem(ModuleDefinition module)
				: base(module)
			{
			}

			// Token: 0x06001084 RID: 4228 RVA: 0x00031DF4 File Offset: 0x0002FFF4
			internal override TypeReference LookupType(string @namespace, string name)
			{
				TypeReference typeReference = this.LookupTypeDefinition(@namespace, name) ?? this.LookupTypeForwarded(@namespace, name);
				if (typeReference != null)
				{
					return typeReference;
				}
				throw new NotSupportedException();
			}

			// Token: 0x06001085 RID: 4229 RVA: 0x00031E20 File Offset: 0x00030020
			private TypeReference LookupTypeDefinition(string @namespace, string name)
			{
				if (this.module.MetadataSystem.Types == null)
				{
					TypeSystem.CoreTypeSystem.Initialize(this.module.Types);
				}
				return this.module.Read<Row<string, string>, TypeDefinition>(new Row<string, string>(@namespace, name), delegate(Row<string, string> row, MetadataReader reader)
				{
					TypeDefinition[] types = reader.metadata.Types;
					for (int i = 0; i < types.Length; i++)
					{
						if (types[i] == null)
						{
							types[i] = reader.GetTypeDefinition((uint)(i + 1));
						}
						TypeDefinition typeDefinition = types[i];
						if (typeDefinition.Name == row.Col2 && typeDefinition.Namespace == row.Col1)
						{
							return typeDefinition;
						}
					}
					return null;
				});
			}

			// Token: 0x06001086 RID: 4230 RVA: 0x00031E80 File Offset: 0x00030080
			private TypeReference LookupTypeForwarded(string @namespace, string name)
			{
				if (!this.module.HasExportedTypes)
				{
					return null;
				}
				Collection<ExportedType> exportedTypes = this.module.ExportedTypes;
				for (int i = 0; i < exportedTypes.Count; i++)
				{
					ExportedType exportedType = exportedTypes[i];
					if (exportedType.Name == name && exportedType.Namespace == @namespace)
					{
						return exportedType.CreateReference();
					}
				}
				return null;
			}

			// Token: 0x06001087 RID: 4231 RVA: 0x000193CD File Offset: 0x000175CD
			private static void Initialize(object obj)
			{
			}
		}

		// Token: 0x02000293 RID: 659
		private sealed class CommonTypeSystem : TypeSystem
		{
			// Token: 0x0600108B RID: 4235 RVA: 0x00031DEA File Offset: 0x0002FFEA
			public CommonTypeSystem(ModuleDefinition module)
				: base(module)
			{
			}

			// Token: 0x0600108C RID: 4236 RVA: 0x00031F59 File Offset: 0x00030159
			internal override TypeReference LookupType(string @namespace, string name)
			{
				return this.CreateTypeReference(@namespace, name);
			}

			// Token: 0x0600108D RID: 4237 RVA: 0x00031F64 File Offset: 0x00030164
			public AssemblyNameReference GetCoreLibraryReference()
			{
				if (this.core_library != null)
				{
					return this.core_library;
				}
				if (this.module.TryGetCoreLibraryReference(out this.core_library))
				{
					return this.core_library;
				}
				this.core_library = new AssemblyNameReference
				{
					Name = "mscorlib",
					Version = this.GetCorlibVersion(),
					PublicKeyToken = new byte[] { 183, 122, 92, 86, 25, 52, 224, 137 }
				};
				this.module.AssemblyReferences.Add(this.core_library);
				return this.core_library;
			}

			// Token: 0x0600108E RID: 4238 RVA: 0x00031FF4 File Offset: 0x000301F4
			private Version GetCorlibVersion()
			{
				switch (this.module.Runtime)
				{
				case TargetRuntime.Net_1_0:
				case TargetRuntime.Net_1_1:
					return new Version(1, 0, 0, 0);
				case TargetRuntime.Net_2_0:
					return new Version(2, 0, 0, 0);
				case TargetRuntime.Net_4_0:
					return new Version(4, 0, 0, 0);
				default:
					throw new NotSupportedException();
				}
			}

			// Token: 0x0600108F RID: 4239 RVA: 0x00032048 File Offset: 0x00030248
			private TypeReference CreateTypeReference(string @namespace, string name)
			{
				return new TypeReference(@namespace, name, this.module, this.GetCoreLibraryReference());
			}

			// Token: 0x040005B3 RID: 1459
			private AssemblyNameReference core_library;
		}
	}
}
