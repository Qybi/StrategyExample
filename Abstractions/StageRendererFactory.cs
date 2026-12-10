internal class StageRendererFactory : IStageRendererFactory
{
    private readonly Dictionary<RotoverStageType, IStageRenderer> _renderers;

    public StageRendererFactory()
    {
        _renderers = new Dictionary<RotoverStageType, IStageRenderer>
        {
            { RotoverStageType.Drying, new DryingStageRenderer() },
            { RotoverStageType.Cooling, new CoolingStageRenderer() },
            { RotoverStageType.Painting, new PaintingStageRenderer() },
            { RotoverStageType.Preheating, new PreheatingStageRenderer() },
            { RotoverStageType.Pause, new PauseStageRenderer() },
            { RotoverStageType.Unknown, new UnknownStageRenderer() }
        };
    }

    public IStageRenderer GetRenderer(RotoverStageType stageType)
        => _renderers.TryGetValue(stageType, out var renderer)
            ? renderer
            : throw new NotSupportedException($"No renderer registered for stage type {stageType}");
}
