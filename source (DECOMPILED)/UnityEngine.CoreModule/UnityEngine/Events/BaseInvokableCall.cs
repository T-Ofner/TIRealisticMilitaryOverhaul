using System;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x02000291 RID: 657
	internal abstract class BaseInvokableCall
	{
		// Token: 0x06001B4D RID: 6989 RVA: 0x00018CE2 File Offset: 0x00016EE2
		protected BaseInvokableCall()
		{
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x0002B8D0 File Offset: 0x00029AD0
		protected BaseInvokableCall(object target, MethodInfo function)
		{
			bool isStatic = function.IsStatic;
			if (isStatic)
			{
				bool flag = target != null;
				if (flag)
				{
					throw new ArgumentException("target must be null");
				}
			}
			else
			{
				bool flag2 = target == null;
				if (flag2)
				{
					throw new ArgumentNullException("target");
				}
			}
			bool flag3 = function == null;
			if (flag3)
			{
				throw new ArgumentNullException("function");
			}
		}

		// Token: 0x06001B4F RID: 6991
		public abstract void Invoke(object[] args);

		// Token: 0x06001B50 RID: 6992 RVA: 0x0002B930 File Offset: 0x00029B30
		protected static void ThrowOnInvalidArg<T>(object arg)
		{
			bool flag = arg != null && !(arg is T);
			if (flag)
			{
				throw new ArgumentException(UnityString.Format("Passed argument 'args[0]' is of the wrong type. Type:{0} Expected:{1}", new object[]
				{
					arg.GetType(),
					typeof(T)
				}));
			}
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x0002B980 File Offset: 0x00029B80
		protected static bool AllowInvoke(Delegate @delegate)
		{
			object target = @delegate.Target;
			bool flag = target == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Object @object = target as Object;
				bool flag3 = @object != null;
				flag2 = !flag3 || @object != null;
			}
			return flag2;
		}

		// Token: 0x06001B52 RID: 6994
		public abstract bool Find(object targetObj, MethodInfo method);
	}
}
