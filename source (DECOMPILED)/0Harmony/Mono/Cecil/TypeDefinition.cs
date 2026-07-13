using System;
using System.Threading;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000284 RID: 644
	internal sealed class TypeDefinition : TypeReference, IMemberDefinition, ICustomAttributeProvider, IMetadataTokenProvider, ISecurityDeclarationProvider
	{
		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0002F156 File Offset: 0x0002D356
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x0002F15E File Offset: 0x0002D35E
		public TypeAttributes Attributes
		{
			get
			{
				return (TypeAttributes)this.attributes;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && (uint)((ushort)value) != this.attributes)
				{
					throw new InvalidOperationException();
				}
				this.attributes = (uint)value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0002F17F File Offset: 0x0002D37F
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x0002F187 File Offset: 0x0002D387
		public TypeReference BaseType
		{
			get
			{
				return this.base_type;
			}
			set
			{
				this.base_type = value;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0002F190 File Offset: 0x0002D390
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0002F198 File Offset: 0x0002D398
		public override string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && value != base.Name)
				{
					throw new InvalidOperationException();
				}
				base.Name = value;
			}
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x0002F1C0 File Offset: 0x0002D3C0
		private void ResolveLayout()
		{
			if (!base.HasImage)
			{
				this.packing_size = -1;
				this.class_size = -1;
				return;
			}
			object syncRoot = this.Module.SyncRoot;
			lock (syncRoot)
			{
				if (this.packing_size == -2 && this.class_size == -2)
				{
					Row<short, int> row = this.Module.Read<TypeDefinition, Row<short, int>>(this, (TypeDefinition type, MetadataReader reader) => reader.ReadTypeLayout(type));
					this.packing_size = row.Col1;
					this.class_size = row.Col2;
				}
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0002F270 File Offset: 0x0002D470
		public bool HasLayoutInfo
		{
			get
			{
				if (this.packing_size >= 0 || this.class_size >= 0)
				{
					return true;
				}
				this.ResolveLayout();
				return this.packing_size >= 0 || this.class_size >= 0;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x0002F2A3 File Offset: 0x0002D4A3
		// (set) Token: 0x06000F82 RID: 3970 RVA: 0x0002F2CC File Offset: 0x0002D4CC
		public short PackingSize
		{
			get
			{
				if (this.packing_size >= 0)
				{
					return this.packing_size;
				}
				this.ResolveLayout();
				if (this.packing_size < 0)
				{
					return -1;
				}
				return this.packing_size;
			}
			set
			{
				this.packing_size = value;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0002F2D5 File Offset: 0x0002D4D5
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x0002F2FE File Offset: 0x0002D4FE
		public int ClassSize
		{
			get
			{
				if (this.class_size >= 0)
				{
					return this.class_size;
				}
				this.ResolveLayout();
				if (this.class_size < 0)
				{
					return -1;
				}
				return this.class_size;
			}
			set
			{
				this.class_size = value;
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x0002F308 File Offset: 0x0002D508
		public bool HasInterfaces
		{
			get
			{
				if (this.interfaces != null)
				{
					return this.interfaces.Count > 0;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, bool>(this, (TypeDefinition type, MetadataReader reader) => reader.HasInterfaces(type));
				}
				return false;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x0002F364 File Offset: 0x0002D564
		public Collection<InterfaceImplementation> Interfaces
		{
			get
			{
				if (this.interfaces != null)
				{
					return this.interfaces;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, InterfaceImplementationCollection>(ref this.interfaces, this, (TypeDefinition type, MetadataReader reader) => reader.ReadInterfaces(type));
				}
				Interlocked.CompareExchange<InterfaceImplementationCollection>(ref this.interfaces, new InterfaceImplementationCollection(this), null);
				return this.interfaces;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0002F3D4 File Offset: 0x0002D5D4
		public bool HasNestedTypes
		{
			get
			{
				if (this.nested_types != null)
				{
					return this.nested_types.Count > 0;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, bool>(this, (TypeDefinition type, MetadataReader reader) => reader.HasNestedTypes(type));
				}
				return false;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x0002F430 File Offset: 0x0002D630
		public Collection<TypeDefinition> NestedTypes
		{
			get
			{
				if (this.nested_types != null)
				{
					return this.nested_types;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, Collection<TypeDefinition>>(ref this.nested_types, this, (TypeDefinition type, MetadataReader reader) => reader.ReadNestedTypes(type));
				}
				Interlocked.CompareExchange<Collection<TypeDefinition>>(ref this.nested_types, new MemberDefinitionCollection<TypeDefinition>(this), null);
				return this.nested_types;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x0002F49F File Offset: 0x0002D69F
		public bool HasMethods
		{
			get
			{
				if (this.methods != null)
				{
					return this.methods.Count > 0;
				}
				return base.HasImage && this.methods_range.Length > 0U;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000F8A RID: 3978 RVA: 0x0002F4D0 File Offset: 0x0002D6D0
		public Collection<MethodDefinition> Methods
		{
			get
			{
				if (this.methods != null)
				{
					return this.methods;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, Collection<MethodDefinition>>(ref this.methods, this, (TypeDefinition type, MetadataReader reader) => reader.ReadMethods(type));
				}
				Interlocked.CompareExchange<Collection<MethodDefinition>>(ref this.methods, new MemberDefinitionCollection<MethodDefinition>(this), null);
				return this.methods;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x0002F53F File Offset: 0x0002D73F
		public bool HasFields
		{
			get
			{
				if (this.fields != null)
				{
					return this.fields.Count > 0;
				}
				return base.HasImage && this.fields_range.Length > 0U;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x0002F570 File Offset: 0x0002D770
		public Collection<FieldDefinition> Fields
		{
			get
			{
				if (this.fields != null)
				{
					return this.fields;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, Collection<FieldDefinition>>(ref this.fields, this, (TypeDefinition type, MetadataReader reader) => reader.ReadFields(type));
				}
				Interlocked.CompareExchange<Collection<FieldDefinition>>(ref this.fields, new MemberDefinitionCollection<FieldDefinition>(this), null);
				return this.fields;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x0002F5E0 File Offset: 0x0002D7E0
		public bool HasEvents
		{
			get
			{
				if (this.events != null)
				{
					return this.events.Count > 0;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, bool>(this, (TypeDefinition type, MetadataReader reader) => reader.HasEvents(type));
				}
				return false;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x0002F63C File Offset: 0x0002D83C
		public Collection<EventDefinition> Events
		{
			get
			{
				if (this.events != null)
				{
					return this.events;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, Collection<EventDefinition>>(ref this.events, this, (TypeDefinition type, MetadataReader reader) => reader.ReadEvents(type));
				}
				Interlocked.CompareExchange<Collection<EventDefinition>>(ref this.events, new MemberDefinitionCollection<EventDefinition>(this), null);
				return this.events;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x0002F6AC File Offset: 0x0002D8AC
		public bool HasProperties
		{
			get
			{
				if (this.properties != null)
				{
					return this.properties.Count > 0;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, bool>(this, (TypeDefinition type, MetadataReader reader) => reader.HasProperties(type));
				}
				return false;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x0002F708 File Offset: 0x0002D908
		public Collection<PropertyDefinition> Properties
		{
			get
			{
				if (this.properties != null)
				{
					return this.properties;
				}
				if (base.HasImage)
				{
					return this.Module.Read<TypeDefinition, Collection<PropertyDefinition>>(ref this.properties, this, (TypeDefinition type, MetadataReader reader) => reader.ReadProperties(type));
				}
				Interlocked.CompareExchange<Collection<PropertyDefinition>>(ref this.properties, new MemberDefinitionCollection<PropertyDefinition>(this), null);
				return this.properties;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x0002F777 File Offset: 0x0002D977
		public bool HasSecurityDeclarations
		{
			get
			{
				if (this.security_declarations != null)
				{
					return this.security_declarations.Count > 0;
				}
				return this.GetHasSecurityDeclarations(this.Module);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x0002F79C File Offset: 0x0002D99C
		public Collection<SecurityDeclaration> SecurityDeclarations
		{
			get
			{
				return this.security_declarations ?? this.GetSecurityDeclarations(ref this.security_declarations, this.Module);
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x0002F7BA File Offset: 0x0002D9BA
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.GetHasCustomAttributes(this.Module);
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x0002F7DF File Offset: 0x0002D9DF
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.Module);
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x0002F7FD File Offset: 0x0002D9FD
		public override bool HasGenericParameters
		{
			get
			{
				if (this.generic_parameters != null)
				{
					return this.generic_parameters.Count > 0;
				}
				return this.GetHasGenericParameters(this.Module);
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x0002F822 File Offset: 0x0002DA22
		public override Collection<GenericParameter> GenericParameters
		{
			get
			{
				return this.generic_parameters ?? this.GetGenericParameters(ref this.generic_parameters, this.Module);
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x0002F840 File Offset: 0x0002DA40
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x0002F84F File Offset: 0x0002DA4F
		public bool IsNotPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 0U, value);
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x0002F865 File Offset: 0x0002DA65
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x0002F874 File Offset: 0x0002DA74
		public bool IsPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 1U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 1U, value);
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0002F88A File Offset: 0x0002DA8A
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x0002F899 File Offset: 0x0002DA99
		public bool IsNestedPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 2U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 2U, value);
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0002F8AF File Offset: 0x0002DAAF
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x0002F8BE File Offset: 0x0002DABE
		public bool IsNestedPrivate
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 3U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 3U, value);
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0002F8D4 File Offset: 0x0002DAD4
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x0002F8E3 File Offset: 0x0002DAE3
		public bool IsNestedFamily
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 4U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 4U, value);
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x0002F8F9 File Offset: 0x0002DAF9
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x0002F908 File Offset: 0x0002DB08
		public bool IsNestedAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 5U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 5U, value);
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x0002F91E File Offset: 0x0002DB1E
		// (set) Token: 0x06000FA4 RID: 4004 RVA: 0x0002F92D File Offset: 0x0002DB2D
		public bool IsNestedFamilyAndAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 6U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 6U, value);
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x0002F943 File Offset: 0x0002DB43
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x0002F952 File Offset: 0x0002DB52
		public bool IsNestedFamilyOrAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 7U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 7U, value);
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x0002F968 File Offset: 0x0002DB68
		// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x0002F978 File Offset: 0x0002DB78
		public bool IsAutoLayout
		{
			get
			{
				return this.attributes.GetMaskedAttributes(24U, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(24U, 0U, value);
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x0002F98F File Offset: 0x0002DB8F
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x0002F99F File Offset: 0x0002DB9F
		public bool IsSequentialLayout
		{
			get
			{
				return this.attributes.GetMaskedAttributes(24U, 8U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(24U, 8U, value);
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x0002F9B6 File Offset: 0x0002DBB6
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x0002F9C7 File Offset: 0x0002DBC7
		public bool IsExplicitLayout
		{
			get
			{
				return this.attributes.GetMaskedAttributes(24U, 16U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(24U, 16U, value);
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0002F9DF File Offset: 0x0002DBDF
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x0002F9EF File Offset: 0x0002DBEF
		public bool IsClass
		{
			get
			{
				return this.attributes.GetMaskedAttributes(32U, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(32U, 0U, value);
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0002FA06 File Offset: 0x0002DC06
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x0002FA17 File Offset: 0x0002DC17
		public bool IsInterface
		{
			get
			{
				return this.attributes.GetMaskedAttributes(32U, 32U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(32U, 32U, value);
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x0002FA2F File Offset: 0x0002DC2F
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x0002FA41 File Offset: 0x0002DC41
		public bool IsAbstract
		{
			get
			{
				return this.attributes.GetAttributes(128U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(128U, value);
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0002FA5A File Offset: 0x0002DC5A
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x0002FA6C File Offset: 0x0002DC6C
		public bool IsSealed
		{
			get
			{
				return this.attributes.GetAttributes(256U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(256U, value);
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0002FA85 File Offset: 0x0002DC85
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0002FA97 File Offset: 0x0002DC97
		public bool IsSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(1024U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1024U, value);
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0002FAB0 File Offset: 0x0002DCB0
		// (set) Token: 0x06000FB8 RID: 4024 RVA: 0x0002FAC2 File Offset: 0x0002DCC2
		public bool IsImport
		{
			get
			{
				return this.attributes.GetAttributes(4096U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(4096U, value);
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0002FADB File Offset: 0x0002DCDB
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x0002FAED File Offset: 0x0002DCED
		public bool IsSerializable
		{
			get
			{
				return this.attributes.GetAttributes(8192U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(8192U, value);
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x0002FB06 File Offset: 0x0002DD06
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x0002FB18 File Offset: 0x0002DD18
		public bool IsWindowsRuntime
		{
			get
			{
				return this.attributes.GetAttributes(16384U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(16384U, value);
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0002FB31 File Offset: 0x0002DD31
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0002FB44 File Offset: 0x0002DD44
		public bool IsAnsiClass
		{
			get
			{
				return this.attributes.GetMaskedAttributes(196608U, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(196608U, 0U, value);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x0002FB5E File Offset: 0x0002DD5E
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x0002FB75 File Offset: 0x0002DD75
		public bool IsUnicodeClass
		{
			get
			{
				return this.attributes.GetMaskedAttributes(196608U, 65536U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(196608U, 65536U, value);
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0002FB93 File Offset: 0x0002DD93
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x0002FBAA File Offset: 0x0002DDAA
		public bool IsAutoClass
		{
			get
			{
				return this.attributes.GetMaskedAttributes(196608U, 131072U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(196608U, 131072U, value);
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0002FBC8 File Offset: 0x0002DDC8
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0002FBDA File Offset: 0x0002DDDA
		public bool IsBeforeFieldInit
		{
			get
			{
				return this.attributes.GetAttributes(1048576U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1048576U, value);
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0002FBF3 File Offset: 0x0002DDF3
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0002FC05 File Offset: 0x0002DE05
		public bool IsRuntimeSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(2048U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(2048U, value);
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0002FC1E File Offset: 0x0002DE1E
		// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x0002FC30 File Offset: 0x0002DE30
		public bool HasSecurity
		{
			get
			{
				return this.attributes.GetAttributes(262144U);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(262144U, value);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0002FC49 File Offset: 0x0002DE49
		public bool IsEnum
		{
			get
			{
				return this.base_type != null && this.base_type.IsTypeOf("System", "Enum");
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x0002FC6C File Offset: 0x0002DE6C
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x00003BBE File Offset: 0x00001DBE
		public override bool IsValueType
		{
			get
			{
				return this.base_type != null && (this.base_type.IsTypeOf("System", "Enum") || (this.base_type.IsTypeOf("System", "ValueType") && !this.IsTypeOf("System", "Enum")));
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x0002FCC8 File Offset: 0x0002DEC8
		public override bool IsPrimitive
		{
			get
			{
				ElementType elementType;
				return MetadataSystem.TryGetPrimitiveElementType(this, out elementType) && elementType.IsPrimitive();
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0002FCE8 File Offset: 0x0002DEE8
		public override MetadataType MetadataType
		{
			get
			{
				ElementType elementType;
				if (MetadataSystem.TryGetPrimitiveElementType(this, out elementType))
				{
					return (MetadataType)elementType;
				}
				return base.MetadataType;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsDefinition
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0002FD07 File Offset: 0x0002DF07
		// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x0002FD14 File Offset: 0x0002DF14
		public new TypeDefinition DeclaringType
		{
			get
			{
				return (TypeDefinition)base.DeclaringType;
			}
			set
			{
				base.DeclaringType = value;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x0002FD1D File Offset: 0x0002DF1D
		// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x00028152 File Offset: 0x00026352
		internal new TypeDefinitionProjection WindowsRuntimeProjection
		{
			get
			{
				return (TypeDefinitionProjection)this.projection;
			}
			set
			{
				this.projection = value;
			}
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0002FD2A File Offset: 0x0002DF2A
		public TypeDefinition(string @namespace, string name, TypeAttributes attributes)
			: base(@namespace, name)
		{
			this.attributes = (uint)attributes;
			this.token = new MetadataToken(TokenType.TypeDef);
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0002FD5B File Offset: 0x0002DF5B
		public TypeDefinition(string @namespace, string name, TypeAttributes attributes, TypeReference baseType)
			: this(@namespace, name, attributes)
		{
			this.BaseType = baseType;
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0002FD70 File Offset: 0x0002DF70
		protected override void ClearFullName()
		{
			base.ClearFullName();
			if (!this.HasNestedTypes)
			{
				return;
			}
			Collection<TypeDefinition> nestedTypes = this.NestedTypes;
			for (int i = 0; i < nestedTypes.Count; i++)
			{
				nestedTypes[i].ClearFullName();
			}
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x000190F4 File Offset: 0x000172F4
		public override TypeDefinition Resolve()
		{
			return this;
		}

		// Token: 0x04000547 RID: 1351
		private uint attributes;

		// Token: 0x04000548 RID: 1352
		private TypeReference base_type;

		// Token: 0x04000549 RID: 1353
		internal Range fields_range;

		// Token: 0x0400054A RID: 1354
		internal Range methods_range;

		// Token: 0x0400054B RID: 1355
		private short packing_size = -2;

		// Token: 0x0400054C RID: 1356
		private int class_size = -2;

		// Token: 0x0400054D RID: 1357
		private InterfaceImplementationCollection interfaces;

		// Token: 0x0400054E RID: 1358
		private Collection<TypeDefinition> nested_types;

		// Token: 0x0400054F RID: 1359
		private Collection<MethodDefinition> methods;

		// Token: 0x04000550 RID: 1360
		private Collection<FieldDefinition> fields;

		// Token: 0x04000551 RID: 1361
		private Collection<EventDefinition> events;

		// Token: 0x04000552 RID: 1362
		private Collection<PropertyDefinition> properties;

		// Token: 0x04000553 RID: 1363
		private Collection<CustomAttribute> custom_attributes;

		// Token: 0x04000554 RID: 1364
		private Collection<SecurityDeclaration> security_declarations;
	}
}
