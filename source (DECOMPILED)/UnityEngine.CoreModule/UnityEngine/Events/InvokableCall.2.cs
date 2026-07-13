using System;
using System.Diagnostics;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x02000293 RID: 659
	internal class InvokableCall<T1> : BaseInvokableCall
	{
		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06001B5A RID: 7002 RVA: 0x0002BAF8 File Offset: 0x00029CF8
		// (remove) Token: 0x06001B5B RID: 7003 RVA: 0x0002BB30 File Offset: 0x00029D30
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		protected event UnityAction<T1> Delegate;

		// Token: 0x06001B5C RID: 7004 RVA: 0x0002BB65 File Offset: 0x00029D65
		public InvokableCall(object target, MethodInfo theFunction)
			: base(target, theFunction)
		{
			this.Delegate += (UnityAction<T1>)global::System.Delegate.CreateDelegate(typeof(UnityAction<T1>), target, theFunction);
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x0002BB8E File Offset: 0x00029D8E
		public InvokableCall(UnityAction<T1> action)
		{
			this.Delegate += action;
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x0002BBA0 File Offset: 0x00029DA0
		public override void Invoke(object[] args)
		{
			bool flag = args.Length != 1;
			if (flag)
			{
				throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 1");
			}
			BaseInvokableCall.ThrowOnInvalidArg<T1>(args[0]);
			bool flag2 = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag2)
			{
				this.Delegate((T1)((object)args[0]));
			}
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x0002BBF4 File Offset: 0x00029DF4
		public virtual void Invoke(T1 args0)
		{
			bool flag = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag)
			{
				this.Delegate(args0);
			}
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x0002BC20 File Offset: 0x00029E20
		public override bool Find(object targetObj, MethodInfo method)
		{
			return this.Delegate.Target == targetObj && this.Delegate.Method.Equals(method);
		}
	}
}
