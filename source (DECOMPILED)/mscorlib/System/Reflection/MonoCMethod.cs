using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Reflection
{
	// Token: 0x0200032D RID: 813
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	internal class MonoCMethod : RuntimeConstructorInfo
	{
		// Token: 0x060023D5 RID: 9173 RVA: 0x00083113 File Offset: 0x00081313
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MonoMethodInfo.GetMethodImplementationFlags(this.mhandle);
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x00083120 File Offset: 0x00081320
		public override ParameterInfo[] GetParameters()
		{
			return MonoMethodInfo.GetParametersInfo(this.mhandle, this);
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x00083120 File Offset: 0x00081320
		internal override ParameterInfo[] GetParametersInternal()
		{
			return MonoMethodInfo.GetParametersInfo(this.mhandle, this);
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x00083130 File Offset: 0x00081330
		internal override int GetParametersCount()
		{
			ParameterInfo[] parametersInfo = MonoMethodInfo.GetParametersInfo(this.mhandle, this);
			if (parametersInfo != null)
			{
				return parametersInfo.Length;
			}
			return 0;
		}

		// Token: 0x060023D9 RID: 9177
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern object InternalInvoke(object obj, object[] parameters, out Exception exc);

		// Token: 0x060023DA RID: 9178 RVA: 0x00083152 File Offset: 0x00081352
		[DebuggerStepThrough]
		[DebuggerHidden]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			if (obj == null)
			{
				if (!base.IsStatic)
				{
					throw new TargetException("Instance constructor requires a target");
				}
			}
			else if (!this.DeclaringType.IsInstanceOfType(obj))
			{
				throw new TargetException("Constructor does not match target type");
			}
			return this.DoInvoke(obj, invokeAttr, binder, parameters, culture);
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x00083190 File Offset: 0x00081390
		private object DoInvoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			if (binder == null)
			{
				binder = Type.DefaultBinder;
			}
			ParameterInfo[] parametersInfo = MonoMethodInfo.GetParametersInfo(this.mhandle, this);
			MonoMethod.ConvertValues(binder, parameters, parametersInfo, culture, invokeAttr);
			if (obj == null && this.DeclaringType.ContainsGenericParameters)
			{
				throw new MemberAccessException("Cannot create an instance of " + this.DeclaringType + " because Type.ContainsGenericParameters is true.");
			}
			if ((invokeAttr & BindingFlags.CreateInstance) != BindingFlags.Default && this.DeclaringType.IsAbstract)
			{
				throw new MemberAccessException(string.Format("Cannot create an instance of {0} because it is an abstract class", this.DeclaringType));
			}
			return this.InternalInvoke(obj, parameters);
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x00083220 File Offset: 0x00081420
		public object InternalInvoke(object obj, object[] parameters)
		{
			object obj2 = null;
			Exception ex;
			try
			{
				obj2 = this.InternalInvoke(obj, parameters, out ex);
			}
			catch (Exception ex2)
			{
				throw new TargetInvocationException(ex2);
			}
			if (ex != null)
			{
				throw ex;
			}
			if (obj != null)
			{
				return null;
			}
			return obj2;
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x00083260 File Offset: 0x00081460
		[DebuggerHidden]
		[DebuggerStepThrough]
		public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return this.DoInvoke(null, invokeAttr, binder, parameters, culture);
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x060023DE RID: 9182 RVA: 0x0008326E File Offset: 0x0008146E
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				return new RuntimeMethodHandle(this.mhandle);
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060023DF RID: 9183 RVA: 0x0008327B File Offset: 0x0008147B
		public override MethodAttributes Attributes
		{
			get
			{
				return MonoMethodInfo.GetAttributes(this.mhandle);
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060023E0 RID: 9184 RVA: 0x00083288 File Offset: 0x00081488
		public override CallingConventions CallingConvention
		{
			get
			{
				return MonoMethodInfo.GetCallingConvention(this.mhandle);
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060023E1 RID: 9185 RVA: 0x00083295 File Offset: 0x00081495
		public override bool ContainsGenericParameters
		{
			get
			{
				return this.DeclaringType.ContainsGenericParameters;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060023E2 RID: 9186 RVA: 0x000832A2 File Offset: 0x000814A2
		public override Type ReflectedType
		{
			get
			{
				return this.reftype;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x000832AA File Offset: 0x000814AA
		public override Type DeclaringType
		{
			get
			{
				return MonoMethodInfo.GetDeclaringType(this.mhandle);
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060023E4 RID: 9188 RVA: 0x000832B7 File Offset: 0x000814B7
		public override string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return MonoMethod.get_name(this);
			}
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x000330F9 File Offset: 0x000312F9
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x0007FAF9 File Offset: 0x0007DCF9
		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x0007FB02 File Offset: 0x0007DD02
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000832CE File Offset: 0x000814CE
		public override MethodBody GetMethodBody()
		{
			return MethodBase.GetMethodBody(this.mhandle);
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x000832DC File Offset: 0x000814DC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Void ");
			stringBuilder.Append(this.Name);
			stringBuilder.Append("(");
			ParameterInfo[] parameters = this.GetParameters();
			for (int i = 0; i < parameters.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(parameters[i].ParameterType.Name);
			}
			if (this.CallingConvention == CallingConventions.Any)
			{
				stringBuilder.Append(", ...");
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x000827C4 File Offset: 0x000809C4
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return CustomAttributeData.GetCustomAttributes(this);
		}

		// Token: 0x060023EB RID: 9195
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern int get_core_clr_security_level();

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x00083374 File Offset: 0x00081574
		public override bool IsSecurityTransparent
		{
			get
			{
				return this.get_core_clr_security_level() == 0;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x0008337F File Offset: 0x0008157F
		public override bool IsSecurityCritical
		{
			get
			{
				return this.get_core_clr_security_level() > 0;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060023EE RID: 9198 RVA: 0x0008338A File Offset: 0x0008158A
		public override bool IsSecuritySafeCritical
		{
			get
			{
				return this.get_core_clr_security_level() == 1;
			}
		}

		// Token: 0x04001352 RID: 4946
		internal IntPtr mhandle;

		// Token: 0x04001353 RID: 4947
		private string name;

		// Token: 0x04001354 RID: 4948
		private Type reftype;
	}
}
