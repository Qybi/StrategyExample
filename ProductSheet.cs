internal class ProductSheet
{
    private readonly ProductSheetHelper _productSheetHelper;
    private readonly IStageRendererFactory _stageRendererFactory;

    public ProductSheet(ThresholdsConfiguration thresholdsConfiguration)
    {
        _productSheetHelper = new ProductSheetHelper(thresholdsConfiguration);
        _stageRendererFactory = new StageRendererFactory();
    }


    // lotto -> composto da 1..n cicli di produzione -> ogni ciclo di produzione è definito da una ricetta composta da 1..n fasi

    public MemoryStream GetReport(BatchAggregateReportDto batch)
    {
        if (batch is null)
        {
            throw new ArgumentNullException(nameof(batch));
        }

        var now = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        var stream = new MemoryStream();

        Document.Create(
            container =>
            {
                container.Page(
                    page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(30);

                        page.Header().Column(column => BuildHeader(column, now));
                        page.Content().Column(
                            column =>
                            {
                                AddBatchSummary(column, batch);
                                AddBatchProcessData(column, batch);
                            });
                        page.Footer().Text(string.Format(Localization.PrintOf, now)).AlignCenter().FontSize(10)
                            .FontColor(Colors.Grey.Darken2);
                    });
            }).GeneratePdf(stream);

        return stream;
    }

    private static void BuildHeader(ColumnDescriptor column, string printDate)
    {
        // ... render dell'header di pagina
    }

    private static void AddBatchSummary(ColumnDescriptor column, BatchAggregateReportDto batch)
    {
        // {...} first page render with summary data
    }

    private void AddBatchProcessData(ColumnDescriptor column, BatchAggregateReportDto batch)
    {
        // basket = ciclo di produzione all'interno di un lotto (un lotto è composto da più "ceste")
        foreach (var basket in batch.BasketsData.OrderBy(o => o.BasketNumber))
        {
            // {...} logica di render comune tra tutte le fasi con i timestamp inizio e fine 

            // {...} logica di render comune tra tuttle le fasi con i consumi elettrici e di vernice per singolo ciclo di produzione

            #region RecipeStages
            foreach (var recipeStage in batch.BatchRecipe.Stages)
            {
                // plannedRecipeStage raffigura l'insieme dei setpoint di riferimento delle grandezze di ogni fase
                var plannedRecipeStage = recipeStage.Value;

                // { ... }

                // basket.ProductionData rappresenta l'effettivo insieme di valori misurati di tutte le fasi. Ne recupero il subset specifico della fase
                var batchState = basket.ProductionData.GetValueOrDefault(recipeStage.Key);

                // { ... }

                column.Item().Table(
                    table =>
                    {
                        // {...} setup quest pdf per impaginazione delle misure

                        // Strategy pattern con factory Renderer
                        var renderer = _stageRendererFactory.GetRenderer(plannedRecipeStage.Type);
                        renderer.RenderStage(
                            table,
                            _productSheetHelper,
                            plannedRecipeStage,
                            batchState
                        );
                    }
                );
            }
            #endregion
        }
    }
}
