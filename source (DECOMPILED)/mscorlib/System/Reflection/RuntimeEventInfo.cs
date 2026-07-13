using System;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000324 RID: 804
	internal abstract class RuntimeEventInfo : EventInfo, ISerializable
	{
		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06002351 RID: 9041 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x000825D2 File Offset: 0x000807D2
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x000825DA File Offset: 0x000807DA
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return (RuntimeType)this.DeclaringType;
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x000825E7 File Offset: 0x000807E7
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000825F4 File Offset: 0x000807F4
		internal RuntimeModule GetRuntimeModule()
		{
			return this.GetDeclaringTypeInternal().GetRuntimeModule();
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x00082601 File Offset: 0x00080801
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, null, MemberTypes.Event);
		}
	}
}
