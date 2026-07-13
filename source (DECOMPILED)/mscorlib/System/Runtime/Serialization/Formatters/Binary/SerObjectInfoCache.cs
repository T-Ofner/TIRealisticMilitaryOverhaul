using System;
using System.Reflection;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000736 RID: 1846
	internal sealed class SerObjectInfoCache
	{
		// Token: 0x06004C7B RID: 19579 RVA: 0x00111914 File Offset: 0x0010FB14
		internal SerObjectInfoCache(string typeName, string assemblyName, bool hasTypeForwardedFrom)
		{
			this.fullTypeName = typeName;
			this.assemblyString = assemblyName;
			this.hasTypeForwardedFrom = hasTypeForwardedFrom;
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x00111934 File Offset: 0x0010FB34
		internal SerObjectInfoCache(Type type)
		{
			TypeInformation typeInformation = BinaryFormatter.GetTypeInformation(type);
			this.fullTypeName = typeInformation.FullTypeName;
			this.assemblyString = typeInformation.AssemblyString;
			this.hasTypeForwardedFrom = typeInformation.HasTypeForwardedFrom;
		}

		// Token: 0x040028D7 RID: 10455
		internal string fullTypeName;

		// Token: 0x040028D8 RID: 10456
		internal string assemblyString;

		// Token: 0x040028D9 RID: 10457
		internal bool hasTypeForwardedFrom;

		// Token: 0x040028DA RID: 10458
		internal MemberInfo[] memberInfos;

		// Token: 0x040028DB RID: 10459
		internal string[] memberNames;

		// Token: 0x040028DC RID: 10460
		internal Type[] memberTypes;
	}
}
