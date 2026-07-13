using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000804 RID: 2052
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Serializable]
	public class ConstructionResponse : MethodResponse, IConstructionReturnMessage, IMethodReturnMessage, IMethodMessage, IMessage
	{
		// Token: 0x0600522F RID: 21039 RVA: 0x00122DB3 File Offset: 0x00120FB3
		public ConstructionResponse(Header[] h, IMethodCallMessage mcm)
			: base(h, mcm)
		{
		}

		// Token: 0x06005230 RID: 21040 RVA: 0x00122DBD File Offset: 0x00120FBD
		internal ConstructionResponse(object resultObject, LogicalCallContext callCtx, IMethodCallMessage msg)
			: base(resultObject, null, callCtx, msg)
		{
		}

		// Token: 0x06005231 RID: 21041 RVA: 0x00122DC9 File Offset: 0x00120FC9
		internal ConstructionResponse(Exception e, IMethodCallMessage msg)
			: base(e, msg)
		{
		}

		// Token: 0x06005232 RID: 21042 RVA: 0x00122DD3 File Offset: 0x00120FD3
		internal ConstructionResponse(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06005233 RID: 21043 RVA: 0x00122DDD File Offset: 0x00120FDD
		public override IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				return base.Properties;
			}
		}
	}
}
