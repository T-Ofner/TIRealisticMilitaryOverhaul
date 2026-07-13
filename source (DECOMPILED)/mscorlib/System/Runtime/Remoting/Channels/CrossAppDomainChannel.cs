using System;
using System.Runtime.Remoting.Messaging;
using System.Threading;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x0200079C RID: 1948
	[Serializable]
	internal class CrossAppDomainChannel : IChannel, IChannelSender, IChannelReceiver
	{
		// Token: 0x06004FAE RID: 20398 RVA: 0x0011EDD0 File Offset: 0x0011CFD0
		internal static void RegisterCrossAppDomainChannel()
		{
			object obj = CrossAppDomainChannel.s_lock;
			lock (obj)
			{
				ChannelServices.RegisterChannel(new CrossAppDomainChannel());
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06004FAF RID: 20399 RVA: 0x0011EE14 File Offset: 0x0011D014
		public virtual string ChannelName
		{
			get
			{
				return "MONOCAD";
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06004FB0 RID: 20400 RVA: 0x0011EE1B File Offset: 0x0011D01B
		public virtual int ChannelPriority
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x06004FB1 RID: 20401 RVA: 0x0011EE1F File Offset: 0x0011D01F
		public string Parse(string url, out string objectURI)
		{
			objectURI = url;
			return null;
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06004FB2 RID: 20402 RVA: 0x0011EE25 File Offset: 0x0011D025
		public virtual object ChannelData
		{
			get
			{
				return new CrossAppDomainData(Thread.GetDomainID());
			}
		}

		// Token: 0x06004FB3 RID: 20403 RVA: 0x0011EE31 File Offset: 0x0011D031
		public virtual string[] GetUrlsForUri(string objectURI)
		{
			throw new NotSupportedException("CrossAppdomain channel dont support UrlsForUri");
		}

		// Token: 0x06004FB4 RID: 20404 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void StartListening(object data)
		{
		}

		// Token: 0x06004FB5 RID: 20405 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void StopListening(object data)
		{
		}

		// Token: 0x06004FB6 RID: 20406 RVA: 0x0011EE40 File Offset: 0x0011D040
		public virtual IMessageSink CreateMessageSink(string url, object data, out string uri)
		{
			uri = null;
			if (data != null)
			{
				CrossAppDomainData crossAppDomainData = data as CrossAppDomainData;
				if (crossAppDomainData != null && crossAppDomainData.ProcessID == RemotingConfiguration.ProcessId)
				{
					return CrossAppDomainSink.GetSink(crossAppDomainData.DomainID);
				}
			}
			if (url != null && url.StartsWith("MONOCAD"))
			{
				throw new NotSupportedException("Can't create a named channel via crossappdomain");
			}
			return null;
		}

		// Token: 0x04002A59 RID: 10841
		private const string _strName = "MONOCAD";

		// Token: 0x04002A5A RID: 10842
		private static object s_lock = new object();
	}
}
