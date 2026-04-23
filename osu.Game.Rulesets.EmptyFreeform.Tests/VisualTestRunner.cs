using System;
using osu.Framework;
using osu.Game.Tests;

namespace osu.Game.Rulesets.EmptyFreeform.Tests;

public static class VisualTestRunner
{
	[STAThread]
	public static int Main(string[] args)
	{
		using var host = Host.GetSuitableDesktopHost(@"osu");
		host.Run(new OsuTestBrowser());
		return 0;
	}
}
