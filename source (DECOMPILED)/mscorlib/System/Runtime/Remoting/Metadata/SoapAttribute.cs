using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007C7 RID: 1991
	[ComVisible(true)]
	public class SoapAttribute : Attribute
	{
		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06005050 RID: 20560 RVA: 0x0011FA76 File Offset: 0x0011DC76
		// (set) Token: 0x06005051 RID: 20561 RVA: 0x0011FA7E File Offset: 0x0011DC7E
		public virtual bool Embedded
		{
			get
			{
				return this._nested;
			}
			set
			{
				this._nested = value;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06005052 RID: 20562 RVA: 0x0011FA87 File Offset: 0x0011DC87
		// (set) Token: 0x06005053 RID: 20563 RVA: 0x0011FA8F File Offset: 0x0011DC8F
		public virtual bool UseAttribute
		{
			get
			{
				return this._useAttribute;
			}
			set
			{
				this._useAttribute = value;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06005054 RID: 20564 RVA: 0x0011FA98 File Offset: 0x0011DC98
		// (set) Token: 0x06005055 RID: 20565 RVA: 0x0011FAA0 File Offset: 0x0011DCA0
		public virtual string XmlNamespace
		{
			get
			{
				return this.ProtXmlNamespace;
			}
			set
			{
				this.ProtXmlNamespace = value;
			}
		}

		// Token: 0x06005056 RID: 20566 RVA: 0x0011FAA9 File Offset: 0x0011DCA9
		internal virtual void SetReflectionObject(object reflectionObject)
		{
			this.ReflectInfo = reflectionObject;
		}

		// Token: 0x04002A77 RID: 10871
		private bool _nested;

		// Token: 0x04002A78 RID: 10872
		private bool _useAttribute;

		// Token: 0x04002A79 RID: 10873
		protected string ProtXmlNamespace;

		// Token: 0x04002A7A RID: 10874
		protected object ReflectInfo;
	}
}
