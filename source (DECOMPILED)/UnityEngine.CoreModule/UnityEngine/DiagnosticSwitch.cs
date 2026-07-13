using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000F6 RID: 246
	[UsedByNativeCode]
	internal struct DiagnosticSwitch
	{
		// Token: 0x060005F8 RID: 1528 RVA: 0x00008564 File Offset: 0x00006764
		[UsedByNativeCode]
		private static void AppendDiagnosticSwitchToList(List<DiagnosticSwitch> list, string name, string description, DiagnosticSwitchFlags flags, object value, object minValue, object maxValue, object persistentValue, EnumInfo enumInfo)
		{
			list.Add(new DiagnosticSwitch
			{
				name = name,
				description = description,
				flags = flags,
				value = value,
				minValue = minValue,
				maxValue = maxValue,
				persistentValue = persistentValue,
				enumInfo = enumInfo
			});
		}

		// Token: 0x04000323 RID: 803
		public string name;

		// Token: 0x04000324 RID: 804
		public string description;

		// Token: 0x04000325 RID: 805
		public DiagnosticSwitchFlags flags;

		// Token: 0x04000326 RID: 806
		public object value;

		// Token: 0x04000327 RID: 807
		public object minValue;

		// Token: 0x04000328 RID: 808
		public object maxValue;

		// Token: 0x04000329 RID: 809
		public object persistentValue;

		// Token: 0x0400032A RID: 810
		public EnumInfo enumInfo;
	}
}
