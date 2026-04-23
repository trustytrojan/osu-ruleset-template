using System.Collections.Generic;
using osu.Framework.Input.StateChanges;
using osu.Framework.Utils;
using osu.Game.Replays;
using osu.Game.Rulesets.Replays;

namespace osu.Game.Rulesets.EmptyFreeform.Replays;

public class EmptyFreeformFramedReplayInputHandler(Replay replay) : FramedReplayInputHandler<EmptyFreeformReplayFrame>(replay)
{
	protected override bool IsImportant(EmptyFreeformReplayFrame frame) => frame.Actions.Count != 0;

	protected override void CollectReplayInputs(List<IInput> inputs)
	{
		var position = Interpolation.ValueAt(CurrentTime, StartFrame.Position, EndFrame.Position, StartFrame.Time, EndFrame.Time);

		inputs.AddRange(
		[
			new MousePositionAbsoluteInput
			{
				Position = GamefieldToScreenSpace(position),
			},
			new ReplayState<EmptyFreeformAction>
			{
				PressedActions = CurrentFrame?.Actions ?? [],
			}
		]);
	}
}
