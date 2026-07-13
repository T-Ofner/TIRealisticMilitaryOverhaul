using System;
using System.Diagnostics;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x02000294 RID: 660
	internal class InvokableCall<T1, T2> : BaseInvokableCall
	{
		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06001B61 RID: 7009 RVA: 0x0002BC54 File Offset: 0x00029E54
		// (remove) Token: 0x06001B62 RID: 7010 RVA: 0x0002BC8C File Offset: 0x00029E8C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		protected event UnityAction<T1, T2> Delegate;

		// Token: 0x06001B63 RID: 7011 RVA: 0x0002BCC1 File Offset: 0x00029EC1
		public InvokableCall(object target, MethodInfo theFunction)
			: base(target, theFunction)
		{
			this.Delegate = (UnityAction<T1, T2>)global::System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2>), target, theFunction);
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0002BCE9 File Offset: 0x00029EE9
		public InvokableCall(UnityAction<T1, T2> action)
		{
			this.Delegate += action;
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0002BCFC File Offset: 0x00029EFC
		public override void Invoke(object[] args)
		{
			bool flag = args.Length != 2;
			if (flag)
			{
				throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 1");
			}
			BaseInvokableCall.ThrowOnInvalidArg<T1>(args[0]);
			BaseInvokableCall.ThrowOnInvalidArg<T2>(args[1]);
			bool flag2 = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag2)
			{
				this.Delegate((T1)((object)args[0]), (T2)((object)args[1]));
			}
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x0002BD60 File Offset: 0x00029F60
		public void Invoke(T1 args0, T2 args1)
		{
			bool flag = BaseInvokableCall.AllowInvoke(this.Delegate);
			if (flag)
			{
				this.Delegate(args0, args1);
			}
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x0002BD8C File Offset: 0x00029F8C
		public override bool Find(object targetObj, MethodInfo method)
		{
			return this.Delegate.Target == targetObj && this.Delegate.Method.Equals(method);
		}
	}
}
