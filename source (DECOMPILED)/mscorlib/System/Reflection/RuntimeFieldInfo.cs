using System;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000326 RID: 806
	internal abstract class RuntimeFieldInfo : FieldInfo, ISerializable
	{
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06002366 RID: 9062 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x000827D4 File Offset: 0x000809D4
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x000825DA File Offset: 0x000807DA
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return (RuntimeType)this.DeclaringType;
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06002369 RID: 9065 RVA: 0x000825E7 File Offset: 0x000807E7
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x000827DC File Offset: 0x000809DC
		internal RuntimeModule GetRuntimeModule()
		{
			return this.GetDeclaringTypeInternal().GetRuntimeModule();
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000827E9 File Offset: 0x000809E9
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, this.ToString(), MemberTypes.Field);
		}
	}
}
