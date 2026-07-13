using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Reflection.Emit
{
	// Token: 0x0200036A RID: 874
	[StructLayout(LayoutKind.Sequential)]
	internal class MethodOnTypeBuilderInst : MethodInfo
	{
		// Token: 0x060027A3 RID: 10147 RVA: 0x0008CB1D File Offset: 0x0008AD1D
		public MethodOnTypeBuilderInst(TypeBuilderInstantiation instantiation, MethodInfo base_method)
		{
			this.instantiation = instantiation;
			this.base_method = base_method;
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x0008CB34 File Offset: 0x0008AD34
		internal MethodOnTypeBuilderInst(MethodOnTypeBuilderInst gmd, Type[] typeArguments)
		{
			this.instantiation = gmd.instantiation;
			this.base_method = gmd.base_method;
			this.method_arguments = new Type[typeArguments.Length];
			typeArguments.CopyTo(this.method_arguments, 0);
			this.generic_method_definition = gmd;
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x0008CB84 File Offset: 0x0008AD84
		internal MethodOnTypeBuilderInst(MethodInfo method, Type[] typeArguments)
		{
			this.instantiation = method.DeclaringType;
			this.base_method = MethodOnTypeBuilderInst.ExtractBaseMethod(method);
			this.method_arguments = new Type[typeArguments.Length];
			typeArguments.CopyTo(this.method_arguments, 0);
			if (this.base_method != method)
			{
				this.generic_method_definition = method;
			}
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x0008CBE0 File Offset: 0x0008ADE0
		private static MethodInfo ExtractBaseMethod(MethodInfo info)
		{
			if (info is MethodBuilder)
			{
				return info;
			}
			if (info is MethodOnTypeBuilderInst)
			{
				return ((MethodOnTypeBuilderInst)info).base_method;
			}
			if (info.IsGenericMethod)
			{
				info = info.GetGenericMethodDefinition();
			}
			Type declaringType = info.DeclaringType;
			if (!declaringType.IsGenericType || declaringType.IsGenericTypeDefinition)
			{
				return info;
			}
			return (MethodInfo)declaringType.Module.ResolveMethod(info.MetadataToken);
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x0008CC4A File Offset: 0x0008AE4A
		internal Type[] GetTypeArgs()
		{
			if (!this.instantiation.IsGenericType || this.instantiation.IsGenericParameter)
			{
				return null;
			}
			return this.instantiation.GetGenericArguments();
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x0008CC74 File Offset: 0x0008AE74
		internal MethodInfo RuntimeResolve()
		{
			MethodInfo methodInfo = this.instantiation.InternalResolve().GetMethod(this.base_method);
			if (this.method_arguments != null)
			{
				Type[] array = new Type[this.method_arguments.Length];
				for (int i = 0; i < this.method_arguments.Length; i++)
				{
					array[i] = this.method_arguments[i].InternalResolve();
				}
				methodInfo = methodInfo.MakeGenericMethod(array);
			}
			return methodInfo;
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x0008CCDA File Offset: 0x0008AEDA
		public override Type DeclaringType
		{
			get
			{
				return this.instantiation;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060027AA RID: 10154 RVA: 0x0008CCE2 File Offset: 0x0008AEE2
		public override string Name
		{
			get
			{
				return this.base_method.Name;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x0008CCDA File Offset: 0x0008AEDA
		public override Type ReflectedType
		{
			get
			{
				return this.instantiation;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060027AC RID: 10156 RVA: 0x0008CCEF File Offset: 0x0008AEEF
		public override Type ReturnType
		{
			get
			{
				return this.base_method.ReturnType;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x0008CCFC File Offset: 0x0008AEFC
		public override Module Module
		{
			get
			{
				return this.base_method.Module;
			}
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060027B0 RID: 10160 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x0008CD0C File Offset: 0x0008AF0C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(this.ReturnType.ToString());
			stringBuilder.Append(" ");
			stringBuilder.Append(this.base_method.Name);
			stringBuilder.Append("(");
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x0008CD64 File Offset: 0x0008AF64
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.base_method.GetMethodImplementationFlags();
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x0007FAD2 File Offset: 0x0007DCD2
		public override ParameterInfo[] GetParameters()
		{
			return this.GetParametersInternal();
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x00014B5A File Offset: 0x00012D5A
		internal override ParameterInfo[] GetParametersInternal()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060027B5 RID: 10165 RVA: 0x00086DC2 File Offset: 0x00084FC2
		public override int MetadataToken
		{
			get
			{
				return base.MetadataToken;
			}
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x0008CD71 File Offset: 0x0008AF71
		internal override int GetParametersCount()
		{
			return this.base_method.GetParametersCount();
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060027B8 RID: 10168 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x0008CD7E File Offset: 0x0008AF7E
		public override MethodAttributes Attributes
		{
			get
			{
				return this.base_method.Attributes;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060027BA RID: 10170 RVA: 0x0008CD8B File Offset: 0x0008AF8B
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.base_method.CallingConvention;
			}
		}

		// Token: 0x060027BB RID: 10171 RVA: 0x0008CD98 File Offset: 0x0008AF98
		public override MethodInfo MakeGenericMethod(params Type[] methodInstantiation)
		{
			if (!this.base_method.IsGenericMethodDefinition || this.method_arguments != null)
			{
				throw new InvalidOperationException("Method is not a generic method definition");
			}
			if (methodInstantiation == null)
			{
				throw new ArgumentNullException("methodInstantiation");
			}
			if (this.base_method.GetGenericArguments().Length != methodInstantiation.Length)
			{
				throw new ArgumentException("Incorrect length", "methodInstantiation");
			}
			for (int i = 0; i < methodInstantiation.Length; i++)
			{
				if (methodInstantiation[i] == null)
				{
					throw new ArgumentNullException("methodInstantiation");
				}
			}
			return new MethodOnTypeBuilderInst(this, methodInstantiation);
		}

		// Token: 0x060027BC RID: 10172 RVA: 0x0008CE24 File Offset: 0x0008B024
		public override Type[] GetGenericArguments()
		{
			if (!this.base_method.IsGenericMethodDefinition)
			{
				return null;
			}
			Type[] array = this.method_arguments ?? this.base_method.GetGenericArguments();
			Type[] array2 = new Type[array.Length];
			array.CopyTo(array2, 0);
			return array2;
		}

		// Token: 0x060027BD RID: 10173 RVA: 0x0008CE66 File Offset: 0x0008B066
		public override MethodInfo GetGenericMethodDefinition()
		{
			return this.generic_method_definition ?? this.base_method;
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060027BE RID: 10174 RVA: 0x0008CE78 File Offset: 0x0008B078
		public override bool ContainsGenericParameters
		{
			get
			{
				if (this.base_method.ContainsGenericParameters)
				{
					return true;
				}
				if (!this.base_method.IsGenericMethodDefinition)
				{
					throw new NotSupportedException();
				}
				if (this.method_arguments == null)
				{
					return true;
				}
				Type[] array = this.method_arguments;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].ContainsGenericParameters)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x0008CED3 File Offset: 0x0008B0D3
		public override bool IsGenericMethodDefinition
		{
			get
			{
				return this.base_method.IsGenericMethodDefinition && this.method_arguments == null;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060027C0 RID: 10176 RVA: 0x0008CEED File Offset: 0x0008B0ED
		public override bool IsGenericMethod
		{
			get
			{
				return this.base_method.IsGenericMethodDefinition;
			}
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override MethodInfo GetBaseDefinition()
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060027C2 RID: 10178 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override ParameterInfo ReturnParameter
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060027C3 RID: 10179 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override ICustomAttributeProvider ReturnTypeCustomAttributes
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x04001480 RID: 5248
		private Type instantiation;

		// Token: 0x04001481 RID: 5249
		private MethodInfo base_method;

		// Token: 0x04001482 RID: 5250
		private Type[] method_arguments;

		// Token: 0x04001483 RID: 5251
		private MethodInfo generic_method_definition;
	}
}
