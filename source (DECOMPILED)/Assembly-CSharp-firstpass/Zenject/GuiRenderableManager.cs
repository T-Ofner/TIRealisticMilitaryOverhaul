using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000125 RID: 293
	public class GuiRenderableManager
	{
		// Token: 0x06000663 RID: 1635 RVA: 0x00011284 File Offset: 0x0000F484
		public GuiRenderableManager([Inject(Optional = true, Source = InjectSources.Local)] List<IGuiRenderable> renderables, [Inject(Optional = true, Source = InjectSources.Local)] List<ValuePair<Type, int>> priorities)
		{
			this._renderables = new List<GuiRenderableManager.RenderableInfo>();
			using (List<IGuiRenderable>.Enumerator enumerator = renderables.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IGuiRenderable renderable = enumerator.Current;
					List<int> list = (from x in priorities
						where renderable.GetType().DerivesFromOrEqual(x.First)
						select x.Second).ToList<int>();
					int num = (list.IsEmpty<int>() ? 0 : list.Distinct<int>().Single<int>());
					this._renderables.Add(new GuiRenderableManager.RenderableInfo(renderable, num));
				}
			}
			this._renderables = this._renderables.OrderBy<GuiRenderableManager.RenderableInfo, int>((GuiRenderableManager.RenderableInfo x) => x.Priority).ToList<GuiRenderableManager.RenderableInfo>();
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001138C File Offset: 0x0000F58C
		public void OnGui()
		{
			foreach (GuiRenderableManager.RenderableInfo renderableInfo in this._renderables)
			{
				try
				{
					renderableInfo.Renderable.GuiRender();
				}
				catch (Exception ex)
				{
					throw Assert.CreateException(ex, "Error occurred while initializing IGuiRenderable with type '{0}'", new object[] { renderableInfo.Renderable.GetType() });
				}
			}
		}

		// Token: 0x0400018D RID: 397
		private List<GuiRenderableManager.RenderableInfo> _renderables;

		// Token: 0x0200027D RID: 637
		private class RenderableInfo
		{
			// Token: 0x06000BA9 RID: 2985 RVA: 0x0001DD36 File Offset: 0x0001BF36
			public RenderableInfo(IGuiRenderable renderable, int priority)
			{
				this.Renderable = renderable;
				this.Priority = priority;
			}

			// Token: 0x0400051B RID: 1307
			public IGuiRenderable Renderable;

			// Token: 0x0400051C RID: 1308
			public int Priority;
		}
	}
}
