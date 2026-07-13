using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200031A RID: 794
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_FieldInfo))]
	[ComVisible(true)]
	[Serializable]
	public abstract class FieldInfo : MemberInfo, _FieldInfo
	{
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060022B6 RID: 8886
		public abstract FieldAttributes Attributes { get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060022B7 RID: 8887
		public abstract RuntimeFieldHandle FieldHandle { get; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060022B9 RID: 8889
		public abstract Type FieldType { get; }

		// Token: 0x060022BA RID: 8890
		public abstract object GetValue(object obj);

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060022BB RID: 8891 RVA: 0x00028BDC File Offset: 0x00026DDC
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Field;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060022BC RID: 8892 RVA: 0x00081E45 File Offset: 0x00080045
		public bool IsLiteral
		{
			get
			{
				return (this.Attributes & FieldAttributes.Literal) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060022BD RID: 8893 RVA: 0x00081E53 File Offset: 0x00080053
		public bool IsStatic
		{
			get
			{
				return (this.Attributes & FieldAttributes.Static) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060022BE RID: 8894 RVA: 0x00081E61 File Offset: 0x00080061
		public bool IsInitOnly
		{
			get
			{
				return (this.Attributes & FieldAttributes.InitOnly) > FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060022BF RID: 8895 RVA: 0x00081E6F File Offset: 0x0008006F
		public bool IsPublic
		{
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Public;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060022C0 RID: 8896 RVA: 0x00081E7C File Offset: 0x0008007C
		public bool IsPrivate
		{
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Private;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060022C1 RID: 8897 RVA: 0x00081E89 File Offset: 0x00080089
		public bool IsFamily
		{
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Family;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060022C2 RID: 8898 RVA: 0x00081E96 File Offset: 0x00080096
		public bool IsAssembly
		{
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Assembly;
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060022C3 RID: 8899 RVA: 0x00081EA3 File Offset: 0x000800A3
		public bool IsFamilyAndAssembly
		{
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.FamANDAssem;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060022C4 RID: 8900 RVA: 0x00081EB0 File Offset: 0x000800B0
		public bool IsFamilyOrAssembly
		{
			get
			{
				return (this.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.FamORAssem;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060022C5 RID: 8901 RVA: 0x00081EBD File Offset: 0x000800BD
		public bool IsPinvokeImpl
		{
			get
			{
				return (this.Attributes & FieldAttributes.PinvokeImpl) == FieldAttributes.PinvokeImpl;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060022C6 RID: 8902 RVA: 0x00081ED2 File Offset: 0x000800D2
		public bool IsSpecialName
		{
			get
			{
				return (this.Attributes & FieldAttributes.SpecialName) == FieldAttributes.SpecialName;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060022C7 RID: 8903 RVA: 0x00081EE7 File Offset: 0x000800E7
		public bool IsNotSerialized
		{
			get
			{
				return (this.Attributes & FieldAttributes.NotSerialized) == FieldAttributes.NotSerialized;
			}
		}

		// Token: 0x060022C8 RID: 8904
		public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

		// Token: 0x060022C9 RID: 8905 RVA: 0x00081EFC File Offset: 0x000800FC
		[DebuggerHidden]
		[DebuggerStepThrough]
		public void SetValue(object obj, object value)
		{
			this.SetValue(obj, value, BindingFlags.Default, null, null);
		}

		// Token: 0x060022CA RID: 8906
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern FieldInfo internal_from_handle_type(IntPtr field_handle, IntPtr type_handle);

		// Token: 0x060022CB RID: 8907 RVA: 0x00081F09 File Offset: 0x00080109
		public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle)
		{
			if (handle.Value == IntPtr.Zero)
			{
				throw new ArgumentException("The handle is invalid.");
			}
			return FieldInfo.internal_from_handle_type(handle.Value, IntPtr.Zero);
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x00081F3C File Offset: 0x0008013C
		[ComVisible(false)]
		public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle, RuntimeTypeHandle declaringType)
		{
			if (handle.Value == IntPtr.Zero)
			{
				throw new ArgumentException("The handle is invalid.");
			}
			FieldInfo fieldInfo = FieldInfo.internal_from_handle_type(handle.Value, declaringType.Value);
			if (fieldInfo == null)
			{
				throw new ArgumentException("The field handle and the type handle are incompatible.");
			}
			return fieldInfo;
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x00081F8E File Offset: 0x0008018E
		internal virtual int GetFieldOffset()
		{
			throw new SystemException("This method should not be called");
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x00081F9A File Offset: 0x0008019A
		[CLSCompliant(false)]
		public virtual object GetValueDirect(TypedReference obj)
		{
			throw new NotSupportedException(Environment.GetResourceString("This non-CLS method is not implemented."));
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x00081F9A File Offset: 0x0008019A
		[CLSCompliant(false)]
		public virtual void SetValueDirect(TypedReference obj, object value)
		{
			throw new NotSupportedException(Environment.GetResourceString("This non-CLS method is not implemented."));
		}

		// Token: 0x060022D0 RID: 8912
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern MarshalAsAttribute get_marshal_info();

		// Token: 0x060022D1 RID: 8913 RVA: 0x00081FAC File Offset: 0x000801AC
		internal object[] GetPseudoCustomAttributes()
		{
			int num = 0;
			if (this.IsNotSerialized)
			{
				num++;
			}
			if (this.DeclaringType.IsExplicitLayout)
			{
				num++;
			}
			MarshalAsAttribute marshal_info = this.get_marshal_info();
			if (marshal_info != null)
			{
				num++;
			}
			if (num == 0)
			{
				return null;
			}
			object[] array = new object[num];
			num = 0;
			if (this.IsNotSerialized)
			{
				array[num++] = new NonSerializedAttribute();
			}
			if (this.DeclaringType.IsExplicitLayout)
			{
				array[num++] = new FieldOffsetAttribute(this.GetFieldOffset());
			}
			if (marshal_info != null)
			{
				array[num++] = marshal_info;
			}
			return array;
		}

		// Token: 0x060022D2 RID: 8914
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Type[] GetTypeModifiers(bool optional);

		// Token: 0x060022D3 RID: 8915 RVA: 0x00082034 File Offset: 0x00080234
		public virtual Type[] GetOptionalCustomModifiers()
		{
			Type[] typeModifiers = this.GetTypeModifiers(true);
			if (typeModifiers == null)
			{
				return Type.EmptyTypes;
			}
			return typeModifiers;
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x00082054 File Offset: 0x00080254
		public virtual Type[] GetRequiredCustomModifiers()
		{
			Type[] typeModifiers = this.GetTypeModifiers(false);
			if (typeModifiers == null)
			{
				return Type.EmptyTypes;
			}
			return typeModifiers;
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x00082073 File Offset: 0x00080273
		public virtual object GetRawConstantValue()
		{
			throw new NotSupportedException("This non-CLS method is not implemented.");
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x0004BD58 File Offset: 0x00049F58
		public override bool Equals(object obj)
		{
			return obj == this;
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x0007EC31 File Offset: 0x0007CE31
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x00080649 File Offset: 0x0007E849
		public static bool operator ==(FieldInfo left, FieldInfo right)
		{
			return left == right || (!((left == null) ^ (right == null)) && left.Equals(right));
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x00080665 File Offset: 0x0007E865
		public static bool operator !=(FieldInfo left, FieldInfo right)
		{
			return left != right && (((left == null) ^ (right == null)) || !left.Equals(right));
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060022DA RID: 8922 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual bool IsSecurityCritical
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060022DB RID: 8923 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual bool IsSecuritySafeCritical
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060022DC RID: 8924 RVA: 0x00014B5A File Offset: 0x00012D5A
		public virtual bool IsSecurityTransparent
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x0002126B File Offset: 0x0001F46B
		void _FieldInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x00033A19 File Offset: 0x00031C19
		Type _FieldInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x0002126B File Offset: 0x0001F46B
		void _FieldInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x0002126B File Offset: 0x0001F46B
		void _FieldInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x0002126B File Offset: 0x0001F46B
		void _FieldInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}
	}
}
