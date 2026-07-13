using System;
using System.Runtime.Serialization;
using System.Text;

namespace System.Reflection
{
	// Token: 0x0200032A RID: 810
	internal abstract class RuntimeMethodInfo : MethodInfo, ISerializable
	{
		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06002399 RID: 9113 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x00082B9D File Offset: 0x00080D9D
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x0600239B RID: 9115 RVA: 0x000825E7 File Offset: 0x000807E7
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x00082BA8 File Offset: 0x00080DA8
		internal override string FormatNameAndSig(bool serialization)
		{
			StringBuilder stringBuilder = new StringBuilder(this.Name);
			TypeNameFormatFlags typeNameFormatFlags = (serialization ? TypeNameFormatFlags.FormatSerialization : TypeNameFormatFlags.FormatBasic);
			if (this.IsGenericMethod)
			{
				stringBuilder.Append(RuntimeMethodHandle.ConstructInstantiation(this, typeNameFormatFlags));
			}
			stringBuilder.Append("(");
			ParameterInfo.FormatParameters(stringBuilder, this.GetParametersNoCopy(), this.CallingConvention, serialization);
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x00082C14 File Offset: 0x00080E14
		public override Delegate CreateDelegate(Type delegateType)
		{
			return Delegate.CreateDelegate(delegateType, this);
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x00082C1D File Offset: 0x00080E1D
		public override Delegate CreateDelegate(Type delegateType, object target)
		{
			return Delegate.CreateDelegate(delegateType, target, this);
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x00082C27 File Offset: 0x00080E27
		public override string ToString()
		{
			return this.ReturnType.FormatTypeName() + " " + this.FormatNameAndSig(false);
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x00082C45 File Offset: 0x00080E45
		internal RuntimeModule GetRuntimeModule()
		{
			return ((RuntimeType)this.DeclaringType).GetRuntimeModule();
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x00082C58 File Offset: 0x00080E58
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, this.ToString(), this.SerializationToString(), MemberTypes.Method, (this.IsGenericMethod & !this.IsGenericMethodDefinition) ? this.GetGenericArguments() : null);
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x00082CAD File Offset: 0x00080EAD
		internal string SerializationToString()
		{
			return this.ReturnType.FormatTypeName(true) + " " + this.FormatNameAndSig(true);
		}
	}
}
