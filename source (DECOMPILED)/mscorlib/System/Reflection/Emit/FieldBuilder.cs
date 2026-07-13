using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x02000359 RID: 857
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_FieldBuilder))]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class FieldBuilder : FieldInfo, _FieldBuilder
	{
		// Token: 0x0600266A RID: 9834 RVA: 0x000890C4 File Offset: 0x000872C4
		internal FieldBuilder(TypeBuilder tb, string fieldName, Type type, FieldAttributes attributes, Type[] modReq, Type[] modOpt)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.attrs = attributes;
			this.name = fieldName;
			this.type = type;
			this.modReq = modReq;
			this.modOpt = modOpt;
			this.offset = -1;
			this.typeb = tb;
			this.table_idx = tb.get_next_table_index(this, 4, true);
			((ModuleBuilder)tb.Module).RegisterToken(this, this.GetToken().Token);
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600266B RID: 9835 RVA: 0x0008914D File Offset: 0x0008734D
		public override FieldAttributes Attributes
		{
			get
			{
				return this.attrs;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x0600266C RID: 9836 RVA: 0x00089155 File Offset: 0x00087355
		public override Type DeclaringType
		{
			get
			{
				return this.typeb;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600266D RID: 9837 RVA: 0x0008915D File Offset: 0x0008735D
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				throw this.CreateNotSupportedException();
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x00089165 File Offset: 0x00087365
		public override Type FieldType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x0600266F RID: 9839 RVA: 0x0008916D File Offset: 0x0008736D
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x00089155 File Offset: 0x00087355
		public override Type ReflectedType
		{
			get
			{
				return this.typeb;
			}
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x00089175 File Offset: 0x00087375
		public override object[] GetCustomAttributes(bool inherit)
		{
			if (this.typeb.is_created)
			{
				return MonoCustomAttrs.GetCustomAttributes(this, inherit);
			}
			throw this.CreateNotSupportedException();
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x00089192 File Offset: 0x00087392
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			if (this.typeb.is_created)
			{
				return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
			}
			throw this.CreateNotSupportedException();
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x000891B0 File Offset: 0x000873B0
		public FieldToken GetToken()
		{
			return new FieldToken(this.MetadataToken);
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x0008915D File Offset: 0x0008735D
		public override object GetValue(object obj)
		{
			throw this.CreateNotSupportedException();
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x0008915D File Offset: 0x0008735D
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw this.CreateNotSupportedException();
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal override int GetFieldOffset()
		{
			return 0;
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x000891BD File Offset: 0x000873BD
		internal void SetRVAData(byte[] data)
		{
			this.rva_data = (byte[])data.Clone();
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x000891D0 File Offset: 0x000873D0
		public void SetConstant(object defaultValue)
		{
			this.RejectIfCreated();
			this.def_value = defaultValue;
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x000891E0 File Offset: 0x000873E0
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			this.RejectIfCreated();
			if (customBuilder == null)
			{
				throw new ArgumentNullException("customBuilder");
			}
			string fullName = customBuilder.Ctor.ReflectedType.FullName;
			if (fullName == "System.Runtime.InteropServices.FieldOffsetAttribute")
			{
				byte[] data = customBuilder.Data;
				this.offset = (int)data[2];
				this.offset |= (int)data[3] << 8;
				this.offset |= (int)data[4] << 16;
				this.offset |= (int)data[5] << 24;
				return;
			}
			if (fullName == "System.NonSerializedAttribute")
			{
				this.attrs |= FieldAttributes.NotSerialized;
				return;
			}
			if (fullName == "System.Runtime.CompilerServices.SpecialNameAttribute")
			{
				this.attrs |= FieldAttributes.SpecialName;
				return;
			}
			if (fullName == "System.Runtime.InteropServices.MarshalAsAttribute")
			{
				this.attrs |= FieldAttributes.HasFieldMarshal;
				this.marshal_info = CustomAttributeBuilder.get_umarshal(customBuilder, true);
				return;
			}
			if (this.cattrs != null)
			{
				CustomAttributeBuilder[] array = new CustomAttributeBuilder[this.cattrs.Length + 1];
				this.cattrs.CopyTo(array, 0);
				array[this.cattrs.Length] = customBuilder;
				this.cattrs = array;
				return;
			}
			this.cattrs = new CustomAttributeBuilder[1];
			this.cattrs[0] = customBuilder;
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x00089322 File Offset: 0x00087522
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			this.RejectIfCreated();
			this.SetCustomAttribute(new CustomAttributeBuilder(con, binaryAttribute));
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x00089337 File Offset: 0x00087537
		[Obsolete("An alternate API is available: Emit the MarshalAs custom attribute instead.")]
		public void SetMarshal(UnmanagedMarshal unmanagedMarshal)
		{
			this.RejectIfCreated();
			this.marshal_info = unmanagedMarshal;
			this.attrs |= FieldAttributes.HasFieldMarshal;
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x00089358 File Offset: 0x00087558
		public void SetOffset(int iOffset)
		{
			this.RejectIfCreated();
			if (iOffset < 0)
			{
				throw new ArgumentException("Negative field offset is not allowed");
			}
			this.offset = iOffset;
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x0008915D File Offset: 0x0008735D
		public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			throw this.CreateNotSupportedException();
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x00086082 File Offset: 0x00084282
		private Exception CreateNotSupportedException()
		{
			return new NotSupportedException("The invoked member is not supported in a dynamic module.");
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x00089376 File Offset: 0x00087576
		private void RejectIfCreated()
		{
			if (this.typeb.is_created)
			{
				throw new InvalidOperationException("Unable to change after type has been created.");
			}
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x00089390 File Offset: 0x00087590
		internal void ResolveUserTypes()
		{
			this.type = TypeBuilder.ResolveUserType(this.type);
			TypeBuilder.ResolveUserTypes(this.modReq);
			TypeBuilder.ResolveUserTypes(this.modOpt);
			if (this.marshal_info != null)
			{
				this.marshal_info.marshaltyperef = TypeBuilder.ResolveUserType(this.marshal_info.marshaltyperef);
			}
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x000893E8 File Offset: 0x000875E8
		internal FieldInfo RuntimeResolve()
		{
			RuntimeTypeHandle runtimeTypeHandle = new RuntimeTypeHandle(this.typeb.CreateType() as RuntimeType);
			return FieldInfo.GetFieldFromHandle(this.handle, runtimeTypeHandle);
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x00089418 File Offset: 0x00087618
		public override Module Module
		{
			get
			{
				return base.Module;
			}
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x0002126B File Offset: 0x0001F46B
		void _FieldBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x0002126B File Offset: 0x0001F46B
		void _FieldBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x0002126B File Offset: 0x0001F46B
		void _FieldBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x0002126B File Offset: 0x0001F46B
		void _FieldBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal FieldBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400140A RID: 5130
		private FieldAttributes attrs;

		// Token: 0x0400140B RID: 5131
		private Type type;

		// Token: 0x0400140C RID: 5132
		private string name;

		// Token: 0x0400140D RID: 5133
		private object def_value;

		// Token: 0x0400140E RID: 5134
		private int offset;

		// Token: 0x0400140F RID: 5135
		private int table_idx;

		// Token: 0x04001410 RID: 5136
		internal TypeBuilder typeb;

		// Token: 0x04001411 RID: 5137
		private byte[] rva_data;

		// Token: 0x04001412 RID: 5138
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x04001413 RID: 5139
		private UnmanagedMarshal marshal_info;

		// Token: 0x04001414 RID: 5140
		private RuntimeFieldHandle handle;

		// Token: 0x04001415 RID: 5141
		private Type[] modReq;

		// Token: 0x04001416 RID: 5142
		private Type[] modOpt;
	}
}
