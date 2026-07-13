using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting
{
	// Token: 0x02000753 RID: 1875
	[ClassInterface(ClassInterfaceType.AutoDual)]
	[ComVisible(true)]
	public class ObjectHandle : MarshalByRefObject, IObjectHandle
	{
		// Token: 0x06004D7A RID: 19834 RVA: 0x001176B9 File Offset: 0x001158B9
		public ObjectHandle(object o)
		{
			this._wrapped = o;
		}

		// Token: 0x06004D7B RID: 19835 RVA: 0x001176C8 File Offset: 0x001158C8
		public override object InitializeLifetimeService()
		{
			return base.InitializeLifetimeService();
		}

		// Token: 0x06004D7C RID: 19836 RVA: 0x001176D0 File Offset: 0x001158D0
		public object Unwrap()
		{
			return this._wrapped;
		}

		// Token: 0x040029A5 RID: 10661
		private object _wrapped;
	}
}
