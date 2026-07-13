using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x02000A33 RID: 2611
	internal class DictionaryHashHelpers
	{
		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x0600606E RID: 24686 RVA: 0x0013DFB3 File Offset: 0x0013C1B3
		internal static ConditionalWeakTable<object, SerializationInfo> SerializationInfoTable { get; } = new ConditionalWeakTable<object, SerializationInfo>();
	}
}
