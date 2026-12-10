internal interface IStageRendererFactory
{
    IStageRenderer GetRenderer(RotoverStageType stageType);
}
