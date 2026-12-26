namespace MomentTrace.Presentation;

public sealed record DayReplayPresentationModel(
    DateTime Date,
    IReadOnlyList<DayReplayFrame> Frames);
