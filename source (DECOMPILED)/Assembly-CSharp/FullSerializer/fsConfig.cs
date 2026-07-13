using System;
using System.Reflection;
using UnityEngine;

namespace FullSerializer
{
	// Token: 0x02000459 RID: 1113
	public class fsConfig
	{
		// Token: 0x04001566 RID: 5478
		public Type[] SerializeAttributes = new Type[]
		{
			typeof(SerializeField),
			typeof(fsPropertyAttribute)
		};

		// Token: 0x04001567 RID: 5479
		public Type[] IgnoreSerializeAttributes = new Type[]
		{
			typeof(NonSerializedAttribute),
			typeof(fsIgnoreAttribute)
		};

		// Token: 0x04001568 RID: 5480
		public fsMemberSerialization DefaultMemberSerialization = fsMemberSerialization.Default;

		// Token: 0x04001569 RID: 5481
		public Func<string, MemberInfo, string> GetJsonNameFromMemberName = (string name, MemberInfo info) => name;

		// Token: 0x0400156A RID: 5482
		public bool EnablePropertySerialization = true;

		// Token: 0x0400156B RID: 5483
		public bool SerializeNonAutoProperties;

		// Token: 0x0400156C RID: 5484
		public bool SerializeNonPublicSetProperties = true;

		// Token: 0x0400156D RID: 5485
		public string CustomDateTimeFormatString;

		// Token: 0x0400156E RID: 5486
		public bool Serialize64BitIntegerAsString;

		// Token: 0x0400156F RID: 5487
		public bool SerializeEnumsAsInteger;
	}
}
