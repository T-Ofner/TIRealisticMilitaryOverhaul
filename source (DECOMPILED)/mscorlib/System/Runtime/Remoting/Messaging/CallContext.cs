using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007EF RID: 2031
	[ComVisible(true)]
	[SecurityCritical]
	[Serializable]
	public sealed class CallContext
	{
		// Token: 0x0600518D RID: 20877 RVA: 0x00002111 File Offset: 0x00000311
		private CallContext()
		{
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x0000A42E File Offset: 0x0000862E
		internal static object SetCurrentCallContext(LogicalCallContext ctx)
		{
			return null;
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x00120FE4 File Offset: 0x0011F1E4
		internal static LogicalCallContext SetLogicalCallContext(LogicalCallContext callCtx)
		{
			ExecutionContext mutableExecutionContext = Thread.CurrentThread.GetMutableExecutionContext();
			LogicalCallContext logicalCallContext = mutableExecutionContext.LogicalCallContext;
			mutableExecutionContext.LogicalCallContext = callCtx;
			return logicalCallContext;
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x00121009 File Offset: 0x0011F209
		[SecurityCritical]
		public static void FreeNamedDataSlot(string name)
		{
			ExecutionContext mutableExecutionContext = Thread.CurrentThread.GetMutableExecutionContext();
			mutableExecutionContext.LogicalCallContext.FreeNamedDataSlot(name);
			mutableExecutionContext.IllogicalCallContext.FreeNamedDataSlot(name);
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x0012102C File Offset: 0x0011F22C
		[SecurityCritical]
		public static object LogicalGetData(string name)
		{
			return Thread.CurrentThread.GetExecutionContextReader().LogicalCallContext.GetData(name);
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x00121054 File Offset: 0x0011F254
		private static object IllogicalGetData(string name)
		{
			return Thread.CurrentThread.GetExecutionContextReader().IllogicalCallContext.GetData(name);
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06005193 RID: 20883 RVA: 0x0012107C File Offset: 0x0011F27C
		// (set) Token: 0x06005194 RID: 20884 RVA: 0x001210A3 File Offset: 0x0011F2A3
		internal static IPrincipal Principal
		{
			[SecurityCritical]
			get
			{
				return Thread.CurrentThread.GetExecutionContextReader().LogicalCallContext.Principal;
			}
			[SecurityCritical]
			set
			{
				Thread.CurrentThread.GetMutableExecutionContext().LogicalCallContext.Principal = value;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06005195 RID: 20885 RVA: 0x001210BC File Offset: 0x0011F2BC
		// (set) Token: 0x06005196 RID: 20886 RVA: 0x001210F8 File Offset: 0x0011F2F8
		public static object HostContext
		{
			[SecurityCritical]
			get
			{
				ExecutionContext.Reader executionContextReader = Thread.CurrentThread.GetExecutionContextReader();
				object obj = executionContextReader.IllogicalCallContext.HostContext;
				if (obj == null)
				{
					obj = executionContextReader.LogicalCallContext.HostContext;
				}
				return obj;
			}
			[SecurityCritical]
			set
			{
				ExecutionContext mutableExecutionContext = Thread.CurrentThread.GetMutableExecutionContext();
				if (value is ILogicalThreadAffinative)
				{
					mutableExecutionContext.IllogicalCallContext.HostContext = null;
					mutableExecutionContext.LogicalCallContext.HostContext = value;
					return;
				}
				mutableExecutionContext.IllogicalCallContext.HostContext = value;
				mutableExecutionContext.LogicalCallContext.HostContext = null;
			}
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x0012114C File Offset: 0x0011F34C
		[SecurityCritical]
		public static object GetData(string name)
		{
			object obj = CallContext.LogicalGetData(name);
			if (obj == null)
			{
				return CallContext.IllogicalGetData(name);
			}
			return obj;
		}

		// Token: 0x06005198 RID: 20888 RVA: 0x0012116B File Offset: 0x0011F36B
		[SecurityCritical]
		public static void SetData(string name, object data)
		{
			if (data is ILogicalThreadAffinative)
			{
				CallContext.LogicalSetData(name, data);
				return;
			}
			ExecutionContext mutableExecutionContext = Thread.CurrentThread.GetMutableExecutionContext();
			mutableExecutionContext.LogicalCallContext.FreeNamedDataSlot(name);
			mutableExecutionContext.IllogicalCallContext.SetData(name, data);
		}

		// Token: 0x06005199 RID: 20889 RVA: 0x0012119F File Offset: 0x0011F39F
		[SecurityCritical]
		public static void LogicalSetData(string name, object data)
		{
			ExecutionContext mutableExecutionContext = Thread.CurrentThread.GetMutableExecutionContext();
			mutableExecutionContext.IllogicalCallContext.FreeNamedDataSlot(name);
			mutableExecutionContext.LogicalCallContext.SetData(name, data);
		}

		// Token: 0x0600519A RID: 20890 RVA: 0x001211C3 File Offset: 0x0011F3C3
		[SecurityCritical]
		public static Header[] GetHeaders()
		{
			return Thread.CurrentThread.GetMutableExecutionContext().LogicalCallContext.InternalGetHeaders();
		}

		// Token: 0x0600519B RID: 20891 RVA: 0x001211D9 File Offset: 0x0011F3D9
		[SecurityCritical]
		public static void SetHeaders(Header[] headers)
		{
			Thread.CurrentThread.GetMutableExecutionContext().LogicalCallContext.InternalSetHeaders(headers);
		}
	}
}
