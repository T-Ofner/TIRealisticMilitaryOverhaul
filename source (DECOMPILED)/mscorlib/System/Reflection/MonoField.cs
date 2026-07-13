using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000328 RID: 808
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	internal class MonoField : RtFieldInfo
	{
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x00082922 File Offset: 0x00080B22
		public override FieldAttributes Attributes
		{
			get
			{
				return this.attrs;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06002374 RID: 9076 RVA: 0x0008292A File Offset: 0x00080B2A
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				return this.fhandle;
			}
		}

		// Token: 0x06002375 RID: 9077
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Type ResolveType();

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06002376 RID: 9078 RVA: 0x00082932 File Offset: 0x00080B32
		public override Type FieldType
		{
			get
			{
				if (this.type == null)
				{
					this.type = this.ResolveType();
				}
				return this.type;
			}
		}

		// Token: 0x06002377 RID: 9079
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Type GetParentType(bool declaring);

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06002378 RID: 9080 RVA: 0x00082954 File Offset: 0x00080B54
		public override Type ReflectedType
		{
			get
			{
				return this.GetParentType(false);
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x0008295D File Offset: 0x00080B5D
		public override Type DeclaringType
		{
			get
			{
				return this.GetParentType(true);
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x00082966 File Offset: 0x00080B66
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x000330F9 File Offset: 0x000312F9
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x0007FAF9 File Offset: 0x0007DCF9
		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x0007FB02 File Offset: 0x0007DD02
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		// Token: 0x0600237E RID: 9086
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal override extern int GetFieldOffset();

		// Token: 0x0600237F RID: 9087
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern object GetValueInternal(object obj);

		// Token: 0x06002380 RID: 9088 RVA: 0x00082970 File Offset: 0x00080B70
		public override object GetValue(object obj)
		{
			if (!base.IsStatic)
			{
				if (obj == null)
				{
					throw new TargetException("Non-static field requires a target");
				}
				if (!this.DeclaringType.IsAssignableFrom(obj.GetType()))
				{
					throw new ArgumentException(string.Format("Field {0} defined on type {1} is not a field on the target object which is of type {2}.", this.Name, this.DeclaringType, obj.GetType()), "obj");
				}
			}
			if (!base.IsLiteral)
			{
				this.CheckGeneric();
			}
			return this.GetValueInternal(obj);
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x000829E2 File Offset: 0x00080BE2
		public override string ToString()
		{
			return string.Format("{0} {1}", this.FieldType, this.name);
		}

		// Token: 0x06002382 RID: 9090
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetValueInternal(FieldInfo fi, object obj, object value);

		// Token: 0x06002383 RID: 9091 RVA: 0x000829FC File Offset: 0x00080BFC
		public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			if (!base.IsStatic)
			{
				if (obj == null)
				{
					throw new TargetException("Non-static field requires a target");
				}
				if (!this.DeclaringType.IsAssignableFrom(obj.GetType()))
				{
					throw new ArgumentException(string.Format("Field {0} defined on type {1} is not a field on the target object which is of type {2}.", this.Name, this.DeclaringType, obj.GetType()), "obj");
				}
			}
			if (base.IsLiteral)
			{
				throw new FieldAccessException("Cannot set a constant field");
			}
			if (binder == null)
			{
				binder = Type.DefaultBinder;
			}
			this.CheckGeneric();
			if (val != null)
			{
				val = ((RuntimeType)this.FieldType).CheckValue(val, binder, culture, invokeAttr);
			}
			MonoField.SetValueInternal(this, obj, val);
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x00082AA0 File Offset: 0x00080CA0
		internal MonoField Clone(string newName)
		{
			return new MonoField
			{
				name = newName,
				type = this.type,
				attrs = this.attrs,
				klass = this.klass,
				fhandle = this.fhandle
			};
		}

		// Token: 0x06002385 RID: 9093
		[MethodImpl(MethodImplOptions.InternalCall)]
		public override extern object GetRawConstantValue();

		// Token: 0x06002386 RID: 9094 RVA: 0x000827C4 File Offset: 0x000809C4
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return CustomAttributeData.GetCustomAttributes(this);
		}

		// Token: 0x06002387 RID: 9095 RVA: 0x00082ADE File Offset: 0x00080CDE
		private void CheckGeneric()
		{
			if (this.DeclaringType.ContainsGenericParameters)
			{
				throw new InvalidOperationException("Late bound operations cannot be performed on fields with types for which Type.ContainsGenericParameters is true.");
			}
		}

		// Token: 0x06002388 RID: 9096
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern int get_core_clr_security_level();

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06002389 RID: 9097 RVA: 0x00082AF8 File Offset: 0x00080CF8
		public override bool IsSecurityTransparent
		{
			get
			{
				return this.get_core_clr_security_level() == 0;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x0600238A RID: 9098 RVA: 0x00082B03 File Offset: 0x00080D03
		public override bool IsSecurityCritical
		{
			get
			{
				return this.get_core_clr_security_level() > 0;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x0600238B RID: 9099 RVA: 0x00082B0E File Offset: 0x00080D0E
		public override bool IsSecuritySafeCritical
		{
			get
			{
				return this.get_core_clr_security_level() == 1;
			}
		}

		// Token: 0x04001345 RID: 4933
		internal IntPtr klass;

		// Token: 0x04001346 RID: 4934
		internal RuntimeFieldHandle fhandle;

		// Token: 0x04001347 RID: 4935
		private string name;

		// Token: 0x04001348 RID: 4936
		private Type type;

		// Token: 0x04001349 RID: 4937
		private FieldAttributes attrs;
	}
}
