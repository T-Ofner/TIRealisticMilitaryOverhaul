using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Internal;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000190 RID: 400
	public struct RenderTextureDescriptor
	{
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x000170A2 File Offset: 0x000152A2
		// (set) Token: 0x06001131 RID: 4401 RVA: 0x000170AA File Offset: 0x000152AA
		public int width { readonly get; set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x000170B3 File Offset: 0x000152B3
		// (set) Token: 0x06001133 RID: 4403 RVA: 0x000170BB File Offset: 0x000152BB
		public int height { readonly get; set; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x000170C4 File Offset: 0x000152C4
		// (set) Token: 0x06001135 RID: 4405 RVA: 0x000170CC File Offset: 0x000152CC
		public int msaaSamples { readonly get; set; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x000170D5 File Offset: 0x000152D5
		// (set) Token: 0x06001137 RID: 4407 RVA: 0x000170DD File Offset: 0x000152DD
		public int volumeDepth { readonly get; set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x000170E6 File Offset: 0x000152E6
		// (set) Token: 0x06001139 RID: 4409 RVA: 0x000170EE File Offset: 0x000152EE
		public int mipCount { readonly get; set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x000170F8 File Offset: 0x000152F8
		// (set) Token: 0x0600113B RID: 4411 RVA: 0x00017110 File Offset: 0x00015310
		public GraphicsFormat graphicsFormat
		{
			get
			{
				return this._graphicsFormat;
			}
			set
			{
				this._graphicsFormat = value;
				this.SetOrClearRenderTextureCreationFlag(GraphicsFormatUtility.IsSRGBFormat(value), RenderTextureCreationFlags.SRGB);
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x00017128 File Offset: 0x00015328
		// (set) Token: 0x0600113D RID: 4413 RVA: 0x00017130 File Offset: 0x00015330
		public GraphicsFormat stencilFormat { readonly get; set; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x0001713C File Offset: 0x0001533C
		// (set) Token: 0x0600113F RID: 4415 RVA: 0x00017159 File Offset: 0x00015359
		public RenderTextureFormat colorFormat
		{
			get
			{
				return GraphicsFormatUtility.GetRenderTextureFormat(this.graphicsFormat);
			}
			set
			{
				this.graphicsFormat = SystemInfo.GetCompatibleFormat(GraphicsFormatUtility.GetGraphicsFormat(value, this.sRGB), FormatUsage.Render);
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x00017178 File Offset: 0x00015378
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x00017195 File Offset: 0x00015395
		public bool sRGB
		{
			get
			{
				return GraphicsFormatUtility.IsSRGBFormat(this.graphicsFormat);
			}
			set
			{
				this.graphicsFormat = GraphicsFormatUtility.GetGraphicsFormat(this.colorFormat, value);
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x000171AC File Offset: 0x000153AC
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x000171CC File Offset: 0x000153CC
		public int depthBufferBits
		{
			get
			{
				return RenderTextureDescriptor.depthFormatBits[this._depthBufferBits];
			}
			set
			{
				bool flag = value <= 0;
				if (flag)
				{
					this._depthBufferBits = 0;
				}
				else
				{
					bool flag2 = value <= 16;
					if (flag2)
					{
						this._depthBufferBits = 1;
					}
					else
					{
						this._depthBufferBits = 2;
					}
				}
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0001720A File Offset: 0x0001540A
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x00017212 File Offset: 0x00015412
		public TextureDimension dimension { readonly get; set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0001721B File Offset: 0x0001541B
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x00017223 File Offset: 0x00015423
		public ShadowSamplingMode shadowSamplingMode { readonly get; set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0001722C File Offset: 0x0001542C
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x00017234 File Offset: 0x00015434
		public VRTextureUsage vrUsage { readonly get; set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x00017240 File Offset: 0x00015440
		public RenderTextureCreationFlags flags
		{
			get
			{
				return this._flags;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x00017258 File Offset: 0x00015458
		// (set) Token: 0x0600114C RID: 4428 RVA: 0x00017260 File Offset: 0x00015460
		public RenderTextureMemoryless memoryless { readonly get; set; }

		// Token: 0x0600114D RID: 4429 RVA: 0x00017269 File Offset: 0x00015469
		public RenderTextureDescriptor(int width, int height)
		{
			this = new RenderTextureDescriptor(width, height, SystemInfo.GetGraphicsFormat(DefaultFormat.LDR), 0, Texture.GenerateAllMips);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00017281 File Offset: 0x00015481
		public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat)
		{
			this = new RenderTextureDescriptor(width, height, colorFormat, 0);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0001728F File Offset: 0x0001548F
		public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits)
		{
			this = new RenderTextureDescriptor(width, height, SystemInfo.GetCompatibleFormat(GraphicsFormatUtility.GetGraphicsFormat(colorFormat, false), FormatUsage.Render), depthBufferBits);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x000172AA File Offset: 0x000154AA
		[ExcludeFromDocs]
		public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits)
		{
			this = new RenderTextureDescriptor(width, height, colorFormat, depthBufferBits, Texture.GenerateAllMips);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x000172BE File Offset: 0x000154BE
		public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount)
		{
			this = new RenderTextureDescriptor(width, height, SystemInfo.GetCompatibleFormat(GraphicsFormatUtility.GetGraphicsFormat(colorFormat, false), FormatUsage.Render), depthBufferBits, mipCount);
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x000172DC File Offset: 0x000154DC
		[ExcludeFromDocs]
		public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits, int mipCount)
		{
			this = default(RenderTextureDescriptor);
			this._flags = RenderTextureCreationFlags.AutoGenerateMips | RenderTextureCreationFlags.AllowVerticalFlip;
			this.width = width;
			this.height = height;
			this.volumeDepth = 1;
			this.msaaSamples = 1;
			this.graphicsFormat = colorFormat;
			this.depthBufferBits = depthBufferBits;
			this.mipCount = mipCount;
			this.dimension = TextureDimension.Tex2D;
			this.shadowSamplingMode = ShadowSamplingMode.None;
			this.vrUsage = VRTextureUsage.None;
			this.memoryless = RenderTextureMemoryless.None;
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00017358 File Offset: 0x00015558
		private void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag)
		{
			if (value)
			{
				this._flags |= flag;
			}
			else
			{
				this._flags &= ~flag;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00017390 File Offset: 0x00015590
		// (set) Token: 0x06001155 RID: 4437 RVA: 0x000173AD File Offset: 0x000155AD
		public bool useMipMap
		{
			get
			{
				return (this._flags & RenderTextureCreationFlags.MipMap) > (RenderTextureCreationFlags)0;
			}
			set
			{
				this.SetOrClearRenderTextureCreationFlag(value, RenderTextureCreationFlags.MipMap);
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x000173BC File Offset: 0x000155BC
		// (set) Token: 0x06001157 RID: 4439 RVA: 0x000173D9 File Offset: 0x000155D9
		public bool autoGenerateMips
		{
			get
			{
				return (this._flags & RenderTextureCreationFlags.AutoGenerateMips) > (RenderTextureCreationFlags)0;
			}
			set
			{
				this.SetOrClearRenderTextureCreationFlag(value, RenderTextureCreationFlags.AutoGenerateMips);
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x000173E8 File Offset: 0x000155E8
		// (set) Token: 0x06001159 RID: 4441 RVA: 0x00017406 File Offset: 0x00015606
		public bool enableRandomWrite
		{
			get
			{
				return (this._flags & RenderTextureCreationFlags.EnableRandomWrite) > (RenderTextureCreationFlags)0;
			}
			set
			{
				this.SetOrClearRenderTextureCreationFlag(value, RenderTextureCreationFlags.EnableRandomWrite);
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x00017414 File Offset: 0x00015614
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x00017435 File Offset: 0x00015635
		public bool bindMS
		{
			get
			{
				return (this._flags & RenderTextureCreationFlags.BindMS) > (RenderTextureCreationFlags)0;
			}
			set
			{
				this.SetOrClearRenderTextureCreationFlag(value, RenderTextureCreationFlags.BindMS);
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x00017448 File Offset: 0x00015648
		// (set) Token: 0x0600115D RID: 4445 RVA: 0x00017466 File Offset: 0x00015666
		internal bool createdFromScript
		{
			get
			{
				return (this._flags & RenderTextureCreationFlags.CreatedFromScript) > (RenderTextureCreationFlags)0;
			}
			set
			{
				this.SetOrClearRenderTextureCreationFlag(value, RenderTextureCreationFlags.CreatedFromScript);
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x00017474 File Offset: 0x00015674
		// (set) Token: 0x0600115F RID: 4447 RVA: 0x00017495 File Offset: 0x00015695
		public bool useDynamicScale
		{
			get
			{
				return (this._flags & RenderTextureCreationFlags.DynamicallyScalable) > (RenderTextureCreationFlags)0;
			}
			set
			{
				this.SetOrClearRenderTextureCreationFlag(value, RenderTextureCreationFlags.DynamicallyScalable);
			}
		}

		// Token: 0x04000544 RID: 1348
		private GraphicsFormat _graphicsFormat;

		// Token: 0x04000546 RID: 1350
		private int _depthBufferBits;

		// Token: 0x04000547 RID: 1351
		private static int[] depthFormatBits = new int[] { 0, 16, 24 };

		// Token: 0x0400054B RID: 1355
		private RenderTextureCreationFlags _flags;
	}
}
