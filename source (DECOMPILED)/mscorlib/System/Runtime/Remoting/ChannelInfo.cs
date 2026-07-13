using System;
using System.Runtime.Remoting.Channels;

namespace System.Runtime.Remoting
{
	// Token: 0x02000746 RID: 1862
	[Serializable]
	internal class ChannelInfo : IChannelInfo
	{
		// Token: 0x06004D27 RID: 19751 RVA: 0x00116DE8 File Offset: 0x00114FE8
		public ChannelInfo()
		{
			this.channelData = ChannelServices.GetCurrentChannelInfo();
		}

		// Token: 0x06004D28 RID: 19752 RVA: 0x00116DFB File Offset: 0x00114FFB
		public ChannelInfo(object remoteChannelData)
		{
			this.channelData = new object[] { remoteChannelData };
		}

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06004D29 RID: 19753 RVA: 0x00116E13 File Offset: 0x00115013
		// (set) Token: 0x06004D2A RID: 19754 RVA: 0x00116E1B File Offset: 0x0011501B
		public object[] ChannelData
		{
			get
			{
				return this.channelData;
			}
			set
			{
				this.channelData = value;
			}
		}

		// Token: 0x0400298B RID: 10635
		private object[] channelData;
	}
}
