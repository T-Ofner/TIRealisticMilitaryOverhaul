using System;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x0200032C RID: 812
	internal abstract class RuntimeConstructorInfo : ConstructorInfo, ISerializable
	{
		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060023CD RID: 9165 RVA: 0x0008309B File Offset: 0x0008129B
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000830A3 File Offset: 0x000812A3
		internal RuntimeModule GetRuntimeModule()
		{
			return RuntimeTypeHandle.GetModule((RuntimeType)this.DeclaringType);
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060023CF RID: 9167 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x000825E7 File Offset: 0x000807E7
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000830B5 File Offset: 0x000812B5
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, this.ToString(), this.SerializationToString(), MemberTypes.Constructor, null);
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000830E5 File Offset: 0x000812E5
		internal string SerializationToString()
		{
			return this.FormatNameAndSig(true);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000830EE File Offset: 0x000812EE
		internal void SerializationInvoke(object target, SerializationInfo info, StreamingContext context)
		{
			base.Invoke(target, new object[] { info, context });
		}
	}
}
