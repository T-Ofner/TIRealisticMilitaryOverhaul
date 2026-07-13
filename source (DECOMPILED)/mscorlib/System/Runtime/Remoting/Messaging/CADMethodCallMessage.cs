using System;
using System.Collections;
using System.IO;
using System.Runtime.Remoting.Channels;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007FE RID: 2046
	internal class CADMethodCallMessage : CADMessageBase
	{
		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06005203 RID: 20995 RVA: 0x0012266B File Offset: 0x0012086B
		internal string Uri
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x06005204 RID: 20996 RVA: 0x00122674 File Offset: 0x00120874
		internal static CADMethodCallMessage Create(IMessage callMsg)
		{
			IMethodCallMessage methodCallMessage = callMsg as IMethodCallMessage;
			if (methodCallMessage == null)
			{
				return null;
			}
			return new CADMethodCallMessage(methodCallMessage);
		}

		// Token: 0x06005205 RID: 20997 RVA: 0x00122694 File Offset: 0x00120894
		internal CADMethodCallMessage(IMethodCallMessage callMsg)
			: base(callMsg)
		{
			this._uri = callMsg.Uri;
			ArrayList arrayList = null;
			this._propertyCount = CADMessageBase.MarshalProperties(callMsg.Properties, ref arrayList);
			this._args = base.MarshalArguments(callMsg.Args, ref arrayList);
			base.SaveLogicalCallContext(callMsg, ref arrayList);
			if (arrayList != null)
			{
				MemoryStream memoryStream = CADSerializer.SerializeObject(arrayList.ToArray());
				this._serializedArgs = memoryStream.GetBuffer();
			}
		}

		// Token: 0x06005206 RID: 20998 RVA: 0x00122704 File Offset: 0x00120904
		internal ArrayList GetArguments()
		{
			ArrayList arrayList = null;
			if (this._serializedArgs != null)
			{
				arrayList = new ArrayList((object[])CADSerializer.DeserializeObject(new MemoryStream(this._serializedArgs)));
				this._serializedArgs = null;
			}
			return arrayList;
		}

		// Token: 0x06005207 RID: 20999 RVA: 0x0012273E File Offset: 0x0012093E
		internal object[] GetArgs(ArrayList args)
		{
			return base.UnmarshalArguments(this._args, args);
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06005208 RID: 21000 RVA: 0x0012274D File Offset: 0x0012094D
		internal int PropertiesCount
		{
			get
			{
				return this._propertyCount;
			}
		}

		// Token: 0x04002AF7 RID: 10999
		private string _uri;
	}
}
