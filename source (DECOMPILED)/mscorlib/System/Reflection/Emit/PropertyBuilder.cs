using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x02000378 RID: 888
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_PropertyBuilder))]
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class PropertyBuilder : PropertyInfo, _PropertyBuilder
	{
		// Token: 0x06002872 RID: 10354 RVA: 0x00090BBC File Offset: 0x0008EDBC
		internal PropertyBuilder(TypeBuilder tb, string name, PropertyAttributes attributes, CallingConventions callingConvention, Type returnType, Type[] returnModReq, Type[] returnModOpt, Type[] parameterTypes, Type[][] paramModReq, Type[][] paramModOpt)
		{
			this.name = name;
			this.attrs = attributes;
			this.callingConvention = callingConvention;
			this.type = returnType;
			this.returnModReq = returnModReq;
			this.returnModOpt = returnModOpt;
			this.paramModReq = paramModReq;
			this.paramModOpt = paramModOpt;
			if (parameterTypes != null)
			{
				this.parameters = new Type[parameterTypes.Length];
				Array.Copy(parameterTypes, this.parameters, this.parameters.Length);
			}
			this.typeb = tb;
			this.table_idx = tb.get_next_table_index(this, 23, true);
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x00090C4C File Offset: 0x0008EE4C
		public override PropertyAttributes Attributes
		{
			get
			{
				return this.attrs;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06002874 RID: 10356 RVA: 0x00090C54 File Offset: 0x0008EE54
		public override bool CanRead
		{
			get
			{
				return this.get_method != null;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x00090C62 File Offset: 0x0008EE62
		public override bool CanWrite
		{
			get
			{
				return this.set_method != null;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002876 RID: 10358 RVA: 0x00090C70 File Offset: 0x0008EE70
		public override Type DeclaringType
		{
			get
			{
				return this.typeb;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x00090C78 File Offset: 0x0008EE78
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x00090C80 File Offset: 0x0008EE80
		public PropertyToken PropertyToken
		{
			get
			{
				return default(PropertyToken);
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x00090C96 File Offset: 0x0008EE96
		public override Type PropertyType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x00090C70 File Offset: 0x0008EE70
		public override Type ReflectedType
		{
			get
			{
				return this.typeb;
			}
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x00002194 File Offset: 0x00000394
		public void AddOtherMethod(MethodBuilder mdBuilder)
		{
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x0000A42E File Offset: 0x0000862E
		public override MethodInfo[] GetAccessors(bool nonPublic)
		{
			return null;
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x00090C9E File Offset: 0x0008EE9E
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x00090C9E File Offset: 0x0008EE9E
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x00090CA6 File Offset: 0x0008EEA6
		public override MethodInfo GetGetMethod(bool nonPublic)
		{
			return this.get_method;
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x00090C9E File Offset: 0x0008EE9E
		public override ParameterInfo[] GetIndexParameters()
		{
			throw this.not_supported();
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x00090CAE File Offset: 0x0008EEAE
		public override MethodInfo GetSetMethod(bool nonPublic)
		{
			return this.set_method;
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x0000A42E File Offset: 0x0000862E
		public override object GetValue(object obj, object[] index)
		{
			return null;
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x00090C9E File Offset: 0x0008EE9E
		public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
			throw this.not_supported();
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x00090C9E File Offset: 0x0008EE9E
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x00090CB6 File Offset: 0x0008EEB6
		public void SetConstant(object defaultValue)
		{
			this.def_value = defaultValue;
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x00090CC0 File Offset: 0x0008EEC0
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			if (customBuilder.Ctor.ReflectedType.FullName == "System.Runtime.CompilerServices.SpecialNameAttribute")
			{
				this.attrs |= PropertyAttributes.SpecialName;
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

		// Token: 0x06002887 RID: 10375 RVA: 0x00090D49 File Offset: 0x0008EF49
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			this.SetCustomAttribute(new CustomAttributeBuilder(con, binaryAttribute));
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x00090D58 File Offset: 0x0008EF58
		public void SetGetMethod(MethodBuilder mdBuilder)
		{
			this.get_method = mdBuilder;
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x00090D61 File Offset: 0x0008EF61
		public void SetSetMethod(MethodBuilder mdBuilder)
		{
			this.set_method = mdBuilder;
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x00002194 File Offset: 0x00000394
		public override void SetValue(object obj, object value, object[] index)
		{
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x00002194 File Offset: 0x00000394
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600288C RID: 10380 RVA: 0x00089418 File Offset: 0x00087618
		public override Module Module
		{
			get
			{
				return base.Module;
			}
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x0002126B File Offset: 0x0001F46B
		void _PropertyBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x0002126B File Offset: 0x0001F46B
		void _PropertyBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x0002126B File Offset: 0x0001F46B
		void _PropertyBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x0002126B File Offset: 0x0001F46B
		void _PropertyBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x00086082 File Offset: 0x00084282
		private Exception not_supported()
		{
			return new NotSupportedException("The invoked member is not supported in a dynamic module.");
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal PropertyBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040015C3 RID: 5571
		private PropertyAttributes attrs;

		// Token: 0x040015C4 RID: 5572
		private string name;

		// Token: 0x040015C5 RID: 5573
		private Type type;

		// Token: 0x040015C6 RID: 5574
		private Type[] parameters;

		// Token: 0x040015C7 RID: 5575
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x040015C8 RID: 5576
		private object def_value;

		// Token: 0x040015C9 RID: 5577
		private MethodBuilder set_method;

		// Token: 0x040015CA RID: 5578
		private MethodBuilder get_method;

		// Token: 0x040015CB RID: 5579
		private int table_idx;

		// Token: 0x040015CC RID: 5580
		internal TypeBuilder typeb;

		// Token: 0x040015CD RID: 5581
		private Type[] returnModReq;

		// Token: 0x040015CE RID: 5582
		private Type[] returnModOpt;

		// Token: 0x040015CF RID: 5583
		private Type[][] paramModReq;

		// Token: 0x040015D0 RID: 5584
		private Type[][] paramModOpt;

		// Token: 0x040015D1 RID: 5585
		private CallingConventions callingConvention;
	}
}
