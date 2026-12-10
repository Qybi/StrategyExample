internal interface IStageRenderer
{
    void RenderStage(TableDescriptor tableDescriptor, ProductSheetHelper productSheetHelper, RotoverStageReportDto plannedStageRecipe, RotoverStageReportDto? actualStage);
}
