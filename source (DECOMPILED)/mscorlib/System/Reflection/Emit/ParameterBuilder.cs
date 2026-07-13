using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x02000376 RID: 886
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_ParameterBuilder))]
	[StructLayout(LayoutKind.Sequential)]
	public class ParameterBuilder : _ParameterBuilder
	{
		// Token: 0x06002859 RID: 10329 RVA: 0x000908AC File Offset: 0x0008EAAC
		internal ParameterBuilder(MethodBase mb, int pos, ParameterAttributes attributes, string strParamName)
		{
			this.name = strParamName;
			this.position = pos;
			this.attrs = attributes;
			this.methodb = mb;
			if (mb is DynamicMethod)
			{
				this.table_idx = 0;
				return;
			}
			this.table_idx = mb.get_next_table_index(this, 8, true);
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x0600285A RID: 10330 RVA: 0x000908FB File Offset: 0x0008EAFB
		public virtual int Attributes
		{
			get
			{
				return (int)this.attrs;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x0600285B RID: 10331 RVA: 0x00090903 File Offset: 0x0008EB03
		public bool IsIn
		{
			get
			{
				return (this.attrs & ParameterAttributes.In) > ParameterAttributes.None;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x0600285C RID: 10332 RVA: 0x00090910 File Offset: 0x0008EB10
		public bool IsOut
		{
			get
			{
				return (this.attrs & ParameterAttributes.Out) > ParameterAttributes.None;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x0600285D RID: 10333 RVA: 0x0009091D File Offset: 0x0008EB1D
		public bool IsOptional
		{
			get
			{
				return (this.attrs & ParameterAttributes.Optional) > ParameterAttributes.None;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600285E RID: 10334 RVA: 0x0009092B File Offset: 0x0008EB2B
		public virtual string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x00090933 File Offset: 0x0008EB33
		public virtual int Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x0009093B File Offset: 0x0008EB3B
		public virtual ParameterToken GetToken()
		{
			return new ParameterToken(8 | this.table_idx);
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x0009094C File Offset: 0x0008EB4C
		public virtual void SetConstant(object defaultValue)
		{
			if (this.position > 0)
			{
				Type parameterType = this.methodb.GetParameterType(this.position - 1);
				if (defaultValue != null && parameterType != defaultValue.GetType() && (!parameterType.IsEnum || parameterType.UnderlyingSystemType != defaultValue.GetType()))
				{
					throw new ArgumentException("Constant does not match the defined type.");
				}
				if (parameterType.IsValueType && !parameterType.IsPrimitive && !parameterType.IsEnum && parameterType != typeof(DateTime))
				{
					throw new ArgumentException(parameterType + " is not a supported constant type.");
				}
			}
			this.def_value = defaultValue;
			this.attrs |= ParameterAttributes.HasDefault;
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x00090A04 File Offset: 0x0008EC04
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			string fullName = customBuilder.Ctor.ReflectedType.FullName;
			if (fullName == "System.Runtime.InteropServices.InAttribute")
			{
				this.attrs |= ParameterAttributes.In;
				return;
			}
			if (fullName == "System.Runtime.InteropServices.OutAttribute")
			{
				this.attrs |= ParameterAttributes.Out;
				return;
			}
			if (fullName == "System.Runtime.InteropServices.OptionalAttribute")
			{
				this.attrs |= ParameterAttributes.Optional;
				return;
			}
			if (fullName == "System.Runtime.InteropServices.MarshalAsAttribute")
			{
				this.attrs |= ParameterAttributes.HasFieldMarshal;
				this.marshal_info = CustomAttributeBuilder.get_umarshal(customBuilder, false);
				return;
			}
			if (fullName == "System.Runtime.InteropServices.DefaultParameterValueAttribute")
			{
				CustomAttributeBuilder.CustomAttributeInfo customAttributeInfo = CustomAttributeBuilder.decode_cattr(customBuilder);
				this.SetConstant(customAttributeInfo.ctorArgs[0]);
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

		// Token: 0x06002863 RID: 10339 RVA: 0x00090B14 File Offset: 0x0008ED14
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			this.SetCustomAttribute(new CustomAttributeBuilder(con, binaryAttribute));
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x00090B23 File Offset: 0x0008ED23
		[Obsolete("An alternate API is available: Emit the MarshalAs custom attribute instead.")]
		public virtual void SetMarshal(UnmanagedMarshal unmanagedMarshal)
		{
			this.marshal_info = unmanagedMarshal;
			this.attrs |= ParameterAttributes.HasFieldMarshal;
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ParameterBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ParameterBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ParameterBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ParameterBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal ParameterBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040015B9 RID: 5561
		private MethodBase methodb;

		// Token: 0x040015BA RID: 5562
		private string name;

		// Token: 0x040015BB RID: 5563
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x040015BC RID: 5564
		private UnmanagedMarshal marshal_info;

		// Token: 0x040015BD RID: 5565
		private ParameterAttributes attrs;

		// Token: 0x040015BE RID: 5566
		private int position;

		// Token: 0x040015BF RID: 5567
		private int table_idx;

		// Token: 0x040015C0 RID: 5568
		private object def_value;
	}
}
