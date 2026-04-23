using osu.Game.Beatmaps;
using osu.Game.Rulesets.EmptyFreeform.Objects;
using osu.Game.Rulesets.Replays;

namespace osu.Game.Rulesets.EmptyFreeform.Replays;

public class EmptyFreeformAutoGenerator(IBeatmap beatmap) : AutoGenerator<EmptyFreeformReplayFrame>(beatmap)
{
	public new Beatmap<EmptyFreeformHitObject> Beatmap => (Beatmap<EmptyFreeformHitObject>)base.Beatmap;

	protected override void GenerateFrames()
	{
		Frames.Add(new EmptyFreeformReplayFrame());

		foreach (var hitObject in Beatmap.HitObjects)
		{
			Frames.Add(new EmptyFreeformReplayFrame
			{
				Time = hitObject.StartTime,
				Position = hitObject.Position,
				// todo: add required inputs and extra frames.
			});
		}
	}
}
