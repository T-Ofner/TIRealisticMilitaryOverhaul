using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x020001A9 RID: 425
	[ComVisible(true)]
	[Serializable]
	public class ObjectDisposedException : InvalidOperationException
	{
		// Token: 0x060011E1 RID: 4577 RVA: 0x000496AE File Offset: 0x000478AE
		private ObjectDisposedException()
			: this(null, Environment.GetResourceString("Cannot access a disposed object."))
		{
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x000496C1 File Offset: 0x000478C1
		public ObjectDisposedException(string objectName)
			: this(objectName, Environment.GetResourceString("Cannot access a disposed object."))
		{
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x000496D4 File Offset: 0x000478D4
		public ObjectDisposedException(string objectName, string message)
			: base(message)
		{
			base.SetErrorCode(-2146232798);
			this.objectName = objectName;
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x000496EF File Offset: 0x000478EF
		public ObjectDisposedException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146232798);
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x00049704 File Offset: 0x00047904
		public override string Message
		{
			get
			{
				string text = this.ObjectName;
				if (text == null || text.Length == 0)
				{
					return base.Message;
				}
				string resourceString = Environment.GetResourceString("Object name: '{0}'.", new object[] { text });
				return base.Message + Environment.NewLine + resourceString;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060011E6 RID: 4582 RVA: 0x00049750 File Offset: 0x00047950
		public string ObjectName
		{
			get
			{
				if (this.objectName == null && !CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
				{
					return string.Empty;
				}
				return this.objectName;
			}
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x0004976D File Offset: 0x0004796D
		protected ObjectDisposedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.objectName = info.GetString("ObjectName");
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00049788 File Offset: 0x00047988
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("ObjectName", this.ObjectName, typeof(string));
		}

		// Token: 0x04000A49 RID: 2633
		private string objectName;
	}
}
