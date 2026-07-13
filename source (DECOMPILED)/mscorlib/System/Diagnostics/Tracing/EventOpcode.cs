using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B1B RID: 2843
	[FriendAccessAllowed]
	public enum EventOpcode
	{
		// Token: 0x040032E5 RID: 13029
		Info,
		// Token: 0x040032E6 RID: 13030
		Start,
		// Token: 0x040032E7 RID: 13031
		Stop,
		// Token: 0x040032E8 RID: 13032
		DataCollectionStart,
		// Token: 0x040032E9 RID: 13033
		DataCollectionStop,
		// Token: 0x040032EA RID: 13034
		Extension,
		// Token: 0x040032EB RID: 13035
		Reply,
		// Token: 0x040032EC RID: 13036
		Resume,
		// Token: 0x040032ED RID: 13037
		Suspend,
		// Token: 0x040032EE RID: 13038
		Send,
		// Token: 0x040032EF RID: 13039
		Receive = 240
	}
}
