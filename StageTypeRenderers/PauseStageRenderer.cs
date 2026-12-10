internal class PauseStageRenderer : IStageRenderer
{
    public void RenderStage(TableDescriptor table, ProductSheetHelper productSheetHelper, RotoverStageReportDto stage, RotoverStageReportDto? loadState)
    {
        // stage type
        productSheetHelper.AddStageRow(
            table,
            Localization.StageType,
            stage.Type.ToLocalizedString(),
            loadState?.Type.ToLocalizedString(),
            nameof(RotoverStage.Type),
            ProductSheetHelper.StringComparer(stage.Type.ToString(), loadState?.Type.ToString())
        );

        // stage time
        productSheetHelper.AddStageRow(
            table,
            Localization.Time,
            stage.Time.ToString(CultureInfo.InvariantCulture),
            loadState?.Time.ToString(CultureInfo.InvariantCulture),
            nameof(RotoverStage.Time),
            productSheetHelper.IntComparer(stage.Time, loadState?.Time, nameof(RotoverStage.Time))
        );

        // temperature
        productSheetHelper.AddStageRow(
            table,
            Localization.Temperature,
            stage.Temperature.ToString(CultureInfo.InvariantCulture),
            loadState?.Temperature.ToString(CultureInfo.InvariantCulture),
            nameof(RotoverStage.Temperature),
            productSheetHelper.FloatComparer(stage.Temperature, loadState?.Temperature, nameof(RotoverStage.Temperature))
        );

        // rpm
        productSheetHelper.AddStageRow(
            table,
            Localization.BasketTurns,
            stage.BasketTurns.ToString(),
            loadState?.BasketTurns.ToString(),
            nameof(RotoverStage.BasketTurns),
            productSheetHelper.IntComparer(stage.BasketTurns, loadState?.BasketTurns, nameof(RotoverStage.BasketTurns))
        );

        // basket tilt degrees
        productSheetHelper.AddStageRow(
            table,
            Localization.BasketTilt,
            stage.BasketTilt.ToString(CultureInfo.CurrentCulture),
            loadState?.BasketTilt.ToString(CultureInfo.CurrentCulture),
            nameof(RotoverStage.BasketTilt),
            productSheetHelper.FloatComparer(stage.BasketTilt, loadState?.BasketTilt, nameof(RotoverStage.BasketTilt))
        );

        // basket rotation type
        productSheetHelper.AddStageRow(
            table,
            Localization.BasketRotationType,
            stage.BasketRotate.ToLocalizedString(),
            loadState?.BasketRotate.ToLocalizedString(),
            nameof(RotoverStage.BasketRotate),
            ProductSheetHelper.StringComparer(stage.BasketRotate.ToString(), loadState?.BasketRotate.ToString())
        );

        // if basket rotation type is alternate, add pause time and rotation time
        if (stage.BasketRotate == BasketRotationType.Alternate)
        {
            productSheetHelper.AddStageRow(
                table,
                Localization.BasketPauseTime,
                stage.BasketPauseTime.ToString(CultureInfo.CurrentCulture),
                loadState?.BasketPauseTime.ToString(CultureInfo.CurrentCulture),
                nameof(RotoverStage.BasketPauseTime),
                productSheetHelper.IntComparer(stage.BasketPauseTime, loadState?.BasketPauseTime, nameof(RotoverStage.BasketPauseTime))
            );
            productSheetHelper.AddStageRow(
                table,
                Localization.BasketRotationTime,
                stage.BasketRotationTime.ToString(CultureInfo.CurrentCulture),
                loadState?.BasketRotationTime.ToString(CultureInfo.CurrentCulture),
                nameof(RotoverStage.BasketRotationTime),
                productSheetHelper.IntComparer(stage.BasketRotationTime, loadState?.BasketRotationTime, nameof(RotoverStage.BasketRotationTime))
            );
        }

        // internal ventilation yes - no
        productSheetHelper.AddStageRow(
            table,
            Localization.InternalVentilation,
            stage.FanBlows ? Localization.Yes : Localization.No,
            loadState is null ? null : loadState.FanBlows ? Localization.Yes : Localization.No,
            nameof(RotoverStage.FanBlows),
            ProductSheetHelper.BoolComparer(stage.FanBlows, loadState?.FanBlows)
        );

        // ventilation type hot - cold
        productSheetHelper.AddStageRow(
            table,
            Localization.VentilationType,
            stage.FanBlowsColdOrHot ? Localization.Hot : Localization.Cold,
            loadState is null ? null : loadState.FanBlowsColdOrHot ? Localization.Hot : Localization.Cold,
            nameof(RotoverStage.FanBlowsColdOrHot),
            ProductSheetHelper.BoolComparer(stage.FanBlowsColdOrHot, loadState?.FanBlowsColdOrHot)
        );
    }
}
