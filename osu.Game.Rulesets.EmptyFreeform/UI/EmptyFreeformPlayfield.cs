using osu.Framework.Allocation;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.EmptyFreeform.UI;

[Cached]
public partial class EmptyFreeformPlayfield : Playfield
{
	[BackgroundDependencyLoader]
	private void load() => AddRangeInternal([HitObjectContainer]);
}
