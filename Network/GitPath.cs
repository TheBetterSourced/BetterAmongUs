using System;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Network
{
	// Token: 0x0200003F RID: 63
	
	
	internal struct GitPath
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00009E37 File Offset: 0x00008037
		public GitPath(string folder)
		{
			this._folder = folder;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00009E44 File Offset: 0x00008044
		internal readonly string Combine(params string[] paths)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted("https://raw.githubusercontent.com/D1GQ/BetterAmongUs-Public");
			defaultInterpolatedStringHandler.AppendLiteral("/");
			defaultInterpolatedStringHandler.AppendFormatted(this._folder);
			defaultInterpolatedStringHandler.AppendLiteral("/");
			defaultInterpolatedStringHandler.AppendFormatted(string.Join("/", paths));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00009EB0 File Offset: 0x000080B0
		public override readonly string ToString()
		{
			return "https://raw.githubusercontent.com/D1GQ/BetterAmongUs-Public/" + this._folder;
		}

		// Token: 0x04000078 RID: 120
		internal static readonly GitPath Repository = new GitPath("main");

		// Token: 0x04000079 RID: 121
		internal static readonly GitPath News = new GitPath("main/News");

		// Token: 0x0400007A RID: 122
		private const string BaseUrl = "https://raw.githubusercontent.com/D1GQ/BetterAmongUs-Public";

		// Token: 0x0400007B RID: 123
		private readonly string _folder;
	}
}
