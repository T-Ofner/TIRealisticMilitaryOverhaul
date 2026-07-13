using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mono;

namespace System.Reflection
{
	// Token: 0x0200033D RID: 829
	[ComDefaultInterface(typeof(_PropertyInfo))]
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[Serializable]
	public abstract class PropertyInfo : MemberInfo, _PropertyInfo
	{
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x0600247F RID: 9343
		public abstract PropertyAttributes Attributes { get; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06002480 RID: 9344
		public abstract bool CanRead { get; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06002481 RID: 9345
		public abstract bool CanWrite { get; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06002482 RID: 9346 RVA: 0x000843BC File Offset: 0x000825BC
		public virtual MethodInfo GetMethod
		{
			get
			{
				return this.GetGetMethod(true);
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06002483 RID: 9347 RVA: 0x000843C5 File Offset: 0x000825C5
		public virtual MethodInfo SetMethod
		{
			get
			{
				return this.GetSetMethod(true);
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06002484 RID: 9348 RVA: 0x000843CE File Offset: 0x000825CE
		public bool IsSpecialName
		{
			get
			{
				return (this.Attributes & PropertyAttributes.SpecialName) > PropertyAttributes.None;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x000393E2 File Offset: 0x000375E2
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Property;
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06002486 RID: 9350
		public abstract Type PropertyType { get; }

		// Token: 0x06002488 RID: 9352 RVA: 0x000843DF File Offset: 0x000825DF
		public MethodInfo[] GetAccessors()
		{
			return this.GetAccessors(false);
		}

		// Token: 0x06002489 RID: 9353
		public abstract MethodInfo[] GetAccessors(bool nonPublic);

		// Token: 0x0600248A RID: 9354 RVA: 0x000843E8 File Offset: 0x000825E8
		public MethodInfo GetGetMethod()
		{
			return this.GetGetMethod(false);
		}

		// Token: 0x0600248B RID: 9355
		public abstract MethodInfo GetGetMethod(bool nonPublic);

		// Token: 0x0600248C RID: 9356
		public abstract ParameterInfo[] GetIndexParameters();

		// Token: 0x0600248D RID: 9357 RVA: 0x000843F1 File Offset: 0x000825F1
		public MethodInfo GetSetMethod()
		{
			return this.GetSetMethod(false);
		}

		// Token: 0x0600248E RID: 9358
		public abstract MethodInfo GetSetMethod(bool nonPublic);

		// Token: 0x0600248F RID: 9359 RVA: 0x000843FA File Offset: 0x000825FA
		[DebuggerStepThrough]
		[DebuggerHidden]
		public virtual object GetValue(object obj, object[] index)
		{
			return this.GetValue(obj, BindingFlags.Default, null, index, null);
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x00084407 File Offset: 0x00082607
		[DebuggerStepThrough]
		[DebuggerHidden]
		public object GetValue(object obj)
		{
			return this.GetValue(obj, BindingFlags.Default, null, null, null);
		}

		// Token: 0x06002491 RID: 9361
		public abstract object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

		// Token: 0x06002492 RID: 9362 RVA: 0x00084414 File Offset: 0x00082614
		[DebuggerStepThrough]
		[DebuggerHidden]
		public virtual void SetValue(object obj, object value, object[] index)
		{
			this.SetValue(obj, value, BindingFlags.Default, null, index, null);
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x00084422 File Offset: 0x00082622
		[DebuggerHidden]
		[DebuggerStepThrough]
		public void SetValue(object obj, object value)
		{
			this.SetValue(obj, value, BindingFlags.Default, null, null, null);
		}

		// Token: 0x06002494 RID: 9364
		public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

		// Token: 0x06002495 RID: 9365 RVA: 0x00084430 File Offset: 0x00082630
		public virtual Type[] GetOptionalCustomModifiers()
		{
			return Type.EmptyTypes;
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x00084430 File Offset: 0x00082630
		public virtual Type[] GetRequiredCustomModifiers()
		{
			return Type.EmptyTypes;
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x00084437 File Offset: 0x00082637
		private static NotImplementedException CreateNIE()
		{
			return new NotImplementedException();
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x0008443E File Offset: 0x0008263E
		public virtual object GetConstantValue()
		{
			throw PropertyInfo.CreateNIE();
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x0008443E File Offset: 0x0008263E
		public virtual object GetRawConstantValue()
		{
			throw PropertyInfo.CreateNIE();
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x0004BD58 File Offset: 0x00049F58
		public override bool Equals(object obj)
		{
			return obj == this;
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x0007EC31 File Offset: 0x0007CE31
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x00080649 File Offset: 0x0007E849
		public static bool operator ==(PropertyInfo left, PropertyInfo right)
		{
			return left == right || (!((left == null) ^ (right == null)) && left.Equals(right));
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x00080665 File Offset: 0x0007E865
		public static bool operator !=(PropertyInfo left, PropertyInfo right)
		{
			return left != right && (((left == null) ^ (right == null)) || !left.Equals(right));
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x0002126B File Offset: 0x0001F46B
		void _PropertyInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x00033A19 File Offset: 0x00031C19
		Type _PropertyInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x0002126B File Offset: 0x0001F46B
		void _PropertyInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x0002126B File Offset: 0x0001F46B
		void _PropertyInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x0002126B File Offset: 0x0001F46B
		void _PropertyInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024A3 RID: 9379
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern PropertyInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle);

		// Token: 0x060024A4 RID: 9380 RVA: 0x00084448 File Offset: 0x00082648
		internal static PropertyInfo GetPropertyFromHandle(RuntimePropertyHandle handle, RuntimeTypeHandle reflectedType)
		{
			if (handle.Value == IntPtr.Zero)
			{
				throw new ArgumentException("The handle is invalid.");
			}
			PropertyInfo propertyInfo = PropertyInfo.internal_from_handle_type(handle.Value, reflectedType.Value);
			if (propertyInfo == null)
			{
				throw new ArgumentException("The property handle and the type handle are incompatible.");
			}
			return propertyInfo;
		}
	}
}
