using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x020001E0 RID: 480
	[ComVisible(true)]
	[Serializable]
	public sealed class TypeInitializationException : SystemException
	{
		// Token: 0x060015FA RID: 5626 RVA: 0x00058A23 File Offset: 0x00056C23
		private TypeInitializationException()
			: base(Environment.GetResourceString("Type constructor threw an exception."))
		{
			base.SetErrorCode(-2146233036);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x00058A40 File Offset: 0x00056C40
		private TypeInitializationException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233036);
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00058A54 File Offset: 0x00056C54
		public TypeInitializationException(string fullTypeName, Exception innerException)
			: base(Environment.GetResourceString("The type initializer for '{0}' threw an exception.", new object[] { fullTypeName }), innerException)
		{
			this._typeName = fullTypeName;
			base.SetErrorCode(-2146233036);
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x00058A83 File Offset: 0x00056C83
		internal TypeInitializationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._typeName = info.GetString("TypeName");
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x00058A9E File Offset: 0x00056C9E
		public string TypeName
		{
			get
			{
				if (this._typeName == null)
				{
					return string.Empty;
				}
				return this._typeName;
			}
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x00058AB4 File Offset: 0x00056CB4
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("TypeName", this.TypeName, typeof(string));
		}

		// Token: 0x04000BB5 RID: 2997
		private string _typeName;
	}
}
