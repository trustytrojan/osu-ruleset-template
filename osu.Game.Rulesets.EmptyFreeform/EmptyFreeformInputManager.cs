using System.ComponentModel;
using osu.Framework.Input.Bindings;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.EmptyFreeform;

public partial class EmptyFreeformInputManager(RulesetInfo ruleset) :
	RulesetInputManager<EmptyFreeformAction>(ruleset, 0, SimultaneousBindingMode.Unique)
{
}

public enum EmptyFreeformAction
{
	[Description("Button 1")]
	Button1,

	[Description("Button 2")]
	Button2,
}
