using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x020002A0 RID: 672
	[Serializable]
	public class UnityEvent<T0> : UnityEventBase
	{
		// Token: 0x06001BC9 RID: 7113 RVA: 0x0002CF30 File Offset: 0x0002B130
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x0002CF41 File Offset: 0x0002B141
		public void AddListener(UnityAction<T0> call)
		{
			base.AddCall(UnityEvent<T0>.GetDelegate(call));
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x0002CE1B File Offset: 0x0002B01B
		public void RemoveListener(UnityAction<T0> call)
		{
			base.RemoveListener(call.Target, call.Method);
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x0002CF54 File Offset: 0x0002B154
		protected override MethodInfo FindMethod_Impl(string name, Type targetObjType)
		{
			return UnityEventBase.GetValidMethodInfo(targetObjType, name, new Type[] { typeof(T0) });
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x0002CF80 File Offset: 0x0002B180
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return new InvokableCall<T0>(target, theFunction);
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x0002CF9C File Offset: 0x0002B19C
		private static BaseInvokableCall GetDelegate(UnityAction<T0> action)
		{
			return new InvokableCall<T0>(action);
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x0002CFB4 File Offset: 0x0002B1B4
		public void Invoke(T0 arg0)
		{
			List<BaseInvokableCall> list = base.PrepareInvoke();
			for (int i = 0; i < list.Count; i++)
			{
				InvokableCall<T0> invokableCall = list[i] as InvokableCall<T0>;
				bool flag = invokableCall != null;
				if (flag)
				{
					invokableCall.Invoke(arg0);
				}
				else
				{
					InvokableCall invokableCall2 = list[i] as InvokableCall;
					bool flag2 = invokableCall2 != null;
					if (flag2)
					{
						invokableCall2.Invoke();
					}
					else
					{
						BaseInvokableCall baseInvokableCall = list[i];
						bool flag3 = this.m_InvokeArray == null;
						if (flag3)
						{
							this.m_InvokeArray = new object[1];
						}
						this.m_InvokeArray[0] = arg0;
						baseInvokableCall.Invoke(this.m_InvokeArray);
					}
				}
			}
		}

		// Token: 0x04000904 RID: 2308
		private object[] m_InvokeArray = null;
	}
}
