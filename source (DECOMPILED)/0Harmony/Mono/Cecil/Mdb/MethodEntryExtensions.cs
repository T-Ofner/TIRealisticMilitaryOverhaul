using System;
using Mono.CompilerServices.SymbolWriter;

namespace Mono.Cecil.Mdb
{
	// Token: 0x02000333 RID: 819
	internal static class MethodEntryExtensions
	{
		// Token: 0x060014B5 RID: 5301 RVA: 0x00042867 File Offset: 0x00040A67
		public static bool HasColumnInfo(this MethodEntry entry)
		{
			return (entry.MethodFlags & MethodEntry.Flags.ColumnsInfoIncluded) > (MethodEntry.Flags)0;
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x00042874 File Offset: 0x00040A74
		public static bool HasEndInfo(this MethodEntry entry)
		{
			return (entry.MethodFlags & MethodEntry.Flags.EndInfoIncluded) > (MethodEntry.Flags)0;
		}
	}
}
