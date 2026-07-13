using System;
using System.Diagnostics;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x02000292 RID: 658
	internal class InvokableCall : BaseInvokableCall
	{
		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06001B53 RID: 6995 RVA: 0x0002B9C4 File Offset: 0x00029BC4
		// (remove) Token: 0x06001B54 RID: 6996 RVA: 0x0002B9FC File Offset: 0x00029BFC
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private event UnityAction Delegate;

		// Token: 0x06001B55 RID: 6997 RVA: 0x0002BA31 File Offset: 0x00029C31
		public InvokableCall(object target, MethodInfo theFunction)
			: base(target, theFunction)
		{
			this.Delegate += (UnityAction)global::System.Delegate.CreateDelegate(typeof(UnityAction), target, theFunction);
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x0002BA5A File Offset: 0x00029C5A
		public InvokableCall(UnityAction action)
		{
			this.Delegate += action;
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x0002BA6C File Offset: 0x00029C6C
		public override void Invoke(object[] args)
		{
			bool flag = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag)
			{
				this.Delegate();
			}
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x0002BA98 File Offset: 0x00029C98
		public void Invoke()
		{
			bool flag = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag)
			{
				this.Delegate();
			}
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x0002BAC4 File Offset: 0x00029CC4
		public override bool Find(object targetObj, MethodInfo method)
		{
			return this.Delegate.Target == targetObj && this.Delegate.Method.Equals(method);
		}
	}
}
