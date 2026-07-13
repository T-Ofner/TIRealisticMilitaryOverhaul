using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200030F RID: 783
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_ConstructorInfo))]
	[Serializable]
	public abstract class ConstructorInfo : MethodBase, _ConstructorInfo
	{
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06002244 RID: 8772 RVA: 0x00003B29 File Offset: 0x00001D29
		[ComVisible(true)]
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Constructor;
			}
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x00081305 File Offset: 0x0007F505
		[DebuggerStepThrough]
		[DebuggerHidden]
		public object Invoke(object[] parameters)
		{
			return this.Invoke(BindingFlags.CreateInstance, null, parameters ?? EmptyArray<object>.Value, null);
		}

		// Token: 0x06002246 RID: 8774
		public abstract object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x06002247 RID: 8775 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ConstructorInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x00033A19 File Offset: 0x00031C19
		Type _ConstructorInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ConstructorInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ConstructorInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ConstructorInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0008131E File Offset: 0x0007F51E
		object _ConstructorInfo.Invoke_2(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return this.Invoke(obj, invokeAttr, binder, parameters, culture);
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x0008132D File Offset: 0x0007F52D
		object _ConstructorInfo.Invoke_3(object obj, object[] parameters)
		{
			return base.Invoke(obj, parameters);
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x00081337 File Offset: 0x0007F537
		object _ConstructorInfo.Invoke_4(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return this.Invoke(invokeAttr, binder, parameters, culture);
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x00081344 File Offset: 0x0007F544
		object _ConstructorInfo.Invoke_5(object[] parameters)
		{
			return this.Invoke(parameters);
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x0004BD58 File Offset: 0x00049F58
		public override bool Equals(object obj)
		{
			return obj == this;
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x0007EFC3 File Offset: 0x0007D1C3
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x00080649 File Offset: 0x0007E849
		public static bool operator ==(ConstructorInfo left, ConstructorInfo right)
		{
			return left == right || (!((left == null) ^ (right == null)) && left.Equals(right));
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x00080665 File Offset: 0x0007E865
		public static bool operator !=(ConstructorInfo left, ConstructorInfo right)
		{
			return left != right && (((left == null) ^ (right == null)) || !left.Equals(right));
		}

		// Token: 0x0400130A RID: 4874
		[ComVisible(true)]
		public static readonly string ConstructorName = ".ctor";

		// Token: 0x0400130B RID: 4875
		[ComVisible(true)]
		public static readonly string TypeConstructorName = ".cctor";
	}
}
