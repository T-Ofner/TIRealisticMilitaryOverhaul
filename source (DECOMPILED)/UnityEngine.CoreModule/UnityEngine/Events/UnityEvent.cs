using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x0200029E RID: 670
	[Serializable]
	public class UnityEvent : UnityEventBase
	{
		// Token: 0x06001BBE RID: 7102 RVA: 0x0002CDFA File Offset: 0x0002AFFA
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x0002CE0B File Offset: 0x0002B00B
		public void AddListener(UnityAction call)
		{
			base.AddCall(UnityEvent.GetDelegate(call));
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x0002CE1B File Offset: 0x0002B01B
		public void RemoveListener(UnityAction call)
		{
			base.RemoveListener(call.Target, call.Method);
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x0002CE34 File Offset: 0x0002B034
		protected override MethodInfo FindMethod_Impl(string name, Type targetObjType)
		{
			return UnityEventBase.GetValidMethodInfo(targetObjType, name, new Type[0]);
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x0002CE54 File Offset: 0x0002B054
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return new InvokableCall(target, theFunction);
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x0002CE70 File Offset: 0x0002B070
		private static BaseInvokableCall GetDelegate(UnityAction action)
		{
			return new InvokableCall(action);
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x0002CE88 File Offset: 0x0002B088
		public void Invoke()
		{
			List<BaseInvokableCall> list = base.PrepareInvoke();
			for (int i = 0; i < list.Count; i++)
			{
				InvokableCall invokableCall = list[i] as InvokableCall;
				bool flag = invokableCall != null;
				if (flag)
				{
					invokableCall.Invoke();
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
							this.m_InvokeArray = new object[0];
						}
						baseInvokableCall.Invoke(this.m_InvokeArray);
					}
				}
			}
		}

		// Token: 0x04000903 RID: 2307
		private object[] m_InvokeArray = null;
	}
}
