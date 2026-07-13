using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x020001A3 RID: 419
	[ComVisible(true)]
	[Serializable]
	public class NotFiniteNumberException : ArithmeticException
	{
		// Token: 0x060011A0 RID: 4512 RVA: 0x0004847B File Offset: 0x0004667B
		public NotFiniteNumberException()
			: base(Environment.GetResourceString("Number encountered was not a finite quantity."))
		{
			this._offendingNumber = 0.0;
			base.SetErrorCode(-2146233048);
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x000484A7 File Offset: 0x000466A7
		public NotFiniteNumberException(double offendingNumber)
		{
			this._offendingNumber = offendingNumber;
			base.SetErrorCode(-2146233048);
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x000484C1 File Offset: 0x000466C1
		public NotFiniteNumberException(string message)
			: base(message)
		{
			this._offendingNumber = 0.0;
			base.SetErrorCode(-2146233048);
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x000484E4 File Offset: 0x000466E4
		public NotFiniteNumberException(string message, double offendingNumber)
			: base(message)
		{
			this._offendingNumber = offendingNumber;
			base.SetErrorCode(-2146233048);
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x000484FF File Offset: 0x000466FF
		public NotFiniteNumberException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233048);
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00048514 File Offset: 0x00046714
		public NotFiniteNumberException(string message, double offendingNumber, Exception innerException)
			: base(message, innerException)
		{
			this._offendingNumber = offendingNumber;
			base.SetErrorCode(-2146233048);
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x00048530 File Offset: 0x00046730
		protected NotFiniteNumberException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._offendingNumber = (double)info.GetInt32("OffendingNumber");
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0004854C File Offset: 0x0004674C
		public double OffendingNumber
		{
			get
			{
				return this._offendingNumber;
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00048554 File Offset: 0x00046754
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("OffendingNumber", this._offendingNumber, typeof(int));
		}

		// Token: 0x04000A3D RID: 2621
		private double _offendingNumber;
	}
}
