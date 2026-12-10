internal class PaintingStageRenderer : IStageRenderer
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

        // guns flow rate [cc/min]
        productSheetHelper.AddStageRow(
            table,
            Localization.GunsFlowRate,
            stage.RangeGuns.ToString(CultureInfo.CurrentCulture),
            loadState?.RangeGuns.ToString(CultureInfo.CurrentCulture),
            nameof(RotoverStage.RangeGuns),
            productSheetHelper.FloatComparer(stage.RangeGuns, loadState?.RangeGuns, nameof(RotoverStage.RangeGuns))
        );

        // guns fan pressure [bar]
        productSheetHelper.AddStageRow(
            table,
            Localization.GunsPressure,
            stage.FanGuns.ToString(CultureInfo.CurrentCulture),
            loadState?.FanGuns.ToString(CultureInfo.CurrentCulture),
            nameof(RotoverStage.FanGuns),
            productSheetHelper.FloatComparer(stage.FanGuns, loadState?.FanGuns, nameof(RotoverStage.FanGuns))
        );

        // atomizer guns [bar]
        productSheetHelper.AddStageRow(
            table,
            Localization.AtomizerGuns,
            stage.AtomizerGuns.ToString(CultureInfo.CurrentCulture),
            loadState?.AtomizerGuns.ToString(CultureInfo.CurrentCulture),
            nameof(RotoverStage.AtomizerGuns),
            productSheetHelper.FloatComparer(stage.AtomizerGuns, loadState?.AtomizerGuns, nameof(RotoverStage.AtomizerGuns))
        );

        // painting tilt - yes - no
        productSheetHelper.AddStageRow(
            table,
            Localization.PaintingTilting,
            stage.PaintingTilting ? Localization.Yes : Localization.No,
            loadState is null ? null : loadState.PaintingTilting ? Localization.Yes : Localization.No,
            nameof(RotoverStage.PaintingTilting),
            ProductSheetHelper.BoolComparer(stage.PaintingTilting, loadState?.PaintingTilting)
        );

        // painting spray time - yes - no
        productSheetHelper.AddStageRow(
            table,
            Localization.PaintingSprayTime,
            stage.PaintingSprayTime ? Localization.Yes : Localization.No,
            loadState is null ? null : loadState.PaintingSprayTime ? Localization.Yes : Localization.No,
            nameof(RotoverStage.PaintingSprayTime),
            ProductSheetHelper.BoolComparer(stage.PaintingSprayTime, loadState?.PaintingSprayTime)
        );

        // painting purge - yes - no
        productSheetHelper.AddStageRow(
            table,
            Localization.PaintingPurging,
            stage.PaintingPurging ? Localization.Yes : Localization.No,
            loadState is null ? null : loadState.PaintingPurging ? Localization.Yes : Localization.No,
            nameof(RotoverStage.PaintingPurging),
            ProductSheetHelper.BoolComparer(stage.PaintingPurging, loadState?.PaintingPurging)
        );
    }
}
