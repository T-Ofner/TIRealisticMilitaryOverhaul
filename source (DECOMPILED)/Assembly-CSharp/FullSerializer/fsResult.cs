using System;
using System.Collections.Generic;
using System.Linq;

namespace FullSerializer
{
	// Token: 0x0200046A RID: 1130
	public struct fsResult
	{
		// Token: 0x060017DC RID: 6108 RVA: 0x0007BDD8 File Offset: 0x00079FD8
		public void AddMessage(string message)
		{
			if (this._messages == null)
			{
				this._messages = new List<string>();
			}
			this._messages.Add(message);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x0007BDF9 File Offset: 0x00079FF9
		public void AddMessages(fsResult result)
		{
			if (result._messages == null)
			{
				return;
			}
			if (this._messages == null)
			{
				this._messages = new List<string>();
			}
			this._messages.AddRange(result._messages);
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0007BE28 File Offset: 0x0007A028
		public fsResult Merge(fsResult other)
		{
			this._success = this._success && other._success;
			if (other._messages != null)
			{
				if (this._messages == null)
				{
					this._messages = new List<string>(other._messages);
				}
				else
				{
					this._messages.AddRange(other._messages);
				}
			}
			return this;
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0007BE88 File Offset: 0x0007A088
		public static fsResult Warn(string warning)
		{
			return new fsResult
			{
				_success = true,
				_messages = new List<string> { warning }
			};
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0007BEBC File Offset: 0x0007A0BC
		public static fsResult Fail(string warning)
		{
			return new fsResult
			{
				_success = false,
				_messages = new List<string> { warning }
			};
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x0007BEED File Offset: 0x0007A0ED
		public static fsResult operator +(fsResult a, fsResult b)
		{
			return a.Merge(b);
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x0007BEF7 File Offset: 0x0007A0F7
		public bool Failed
		{
			get
			{
				return !this._success;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060017E3 RID: 6115 RVA: 0x0007BF02 File Offset: 0x0007A102
		public bool Succeeded
		{
			get
			{
				return this._success;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0007BF0A File Offset: 0x0007A10A
		public bool HasWarnings
		{
			get
			{
				return this._messages != null && this._messages.Any<string>();
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0007BF21 File Offset: 0x0007A121
		public fsResult AssertSuccess()
		{
			if (this.Failed)
			{
				throw this.AsException;
			}
			return this;
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0007BF38 File Offset: 0x0007A138
		public fsResult AssertSuccessWithoutWarnings()
		{
			if (this.Failed || this.RawMessages.Any<string>())
			{
				throw this.AsException;
			}
			return this;
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060017E7 RID: 6119 RVA: 0x0007BF5C File Offset: 0x0007A15C
		public Exception AsException
		{
			get
			{
				if (!this.Failed && !this.RawMessages.Any<string>())
				{
					throw new Exception("Only a failed result can be converted to an exception");
				}
				return new Exception(this.FormattedMessages);
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x0007BF89 File Offset: 0x0007A189
		public IEnumerable<string> RawMessages
		{
			get
			{
				if (this._messages != null)
				{
					return this._messages;
				}
				return fsResult.EmptyStringArray;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060017E9 RID: 6121 RVA: 0x0007BF9F File Offset: 0x0007A19F
		public string FormattedMessages
		{
			get
			{
				return string.Join(",\n", this.RawMessages.ToArray<string>());
			}
		}

		// Token: 0x0400158B RID: 5515
		private static readonly string[] EmptyStringArray = new string[0];

		// Token: 0x0400158C RID: 5516
		private bool _success;

		// Token: 0x0400158D RID: 5517
		private List<string> _messages;

		// Token: 0x0400158E RID: 5518
		public static fsResult Success = new fsResult
		{
			_success = true
		};
	}
}
