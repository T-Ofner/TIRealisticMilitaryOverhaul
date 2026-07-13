using System;
using System.Runtime.CompilerServices;

namespace System.Reflection
{
	// Token: 0x02000323 RID: 803
	internal struct MonoEventInfo
	{
		// Token: 0x0600234F RID: 9039
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_event_info(MonoEvent ev, out MonoEventInfo info);

		// Token: 0x06002350 RID: 9040 RVA: 0x000825BC File Offset: 0x000807BC
		internal static MonoEventInfo GetEventInfo(MonoEvent ev)
		{
			MonoEventInfo monoEventInfo;
			MonoEventInfo.get_event_info(ev, out monoEventInfo);
			return monoEventInfo;
		}

		// Token: 0x0400133B RID: 4923
		public Type declaring_type;

		// Token: 0x0400133C RID: 4924
		public Type reflected_type;

		// Token: 0x0400133D RID: 4925
		public string name;

		// Token: 0x0400133E RID: 4926
		public MethodInfo add_method;

		// Token: 0x0400133F RID: 4927
		public MethodInfo remove_method;

		// Token: 0x04001340 RID: 4928
		public MethodInfo raise_method;

		// Token: 0x04001341 RID: 4929
		public EventAttributes attrs;

		// Token: 0x04001342 RID: 4930
		public MethodInfo[] other_methods;
	}
}
