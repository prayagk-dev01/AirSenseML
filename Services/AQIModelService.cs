using Microsoft.ML;
using Microsoft.ML.Data;

public class AQIModelService
{
    private readonly MLContext _mlContext;
    private ITransformer? _model;
    private PredictionEngine<AQIData, AQIPrediction>? _predictionEngine;
    private readonly string _dataPath;

    public AQIModelService(IWebHostEnvironment env)
    {
        _mlContext = new MLContext(seed: 1);
        _dataPath = Path.Combine(env.ContentRootPath, "Data", "aqi_data.csv");
    }

    // 🔥 EXPLICIT TRAINING
   public void Train()
{
    var dataView = _mlContext.Data.LoadFromTextFile<AQIData>(
        _dataPath,
        hasHeader: true,
        separatorChar: ',');

    var pipeline =
        _mlContext.Transforms.Concatenate(
            "Features",
            nameof(AQIData.PM25),
            nameof(AQIData.PM10),
            nameof(AQIData.CO),
            nameof(AQIData.NO2))              // ✅ FIXED
        .Append(_mlContext.Transforms.NormalizeMinMax("Features")) // ✅ IMPORTANT
        .Append(_mlContext.Regression.Trainers.FastTree(
            numberOfTrees: 100,
            numberOfLeaves: 20,
            minimumExampleCountPerLeaf: 1));

    _model = pipeline.Fit(dataView);
    _predictionEngine =
        _mlContext.Model.CreatePredictionEngine<AQIData, AQIPrediction>(_model);
}


    public float Predict(AQIData input)
    {
        if (_predictionEngine == null)
            throw new InvalidOperationException("Model not trained");

        return _predictionEngine.Predict(input).AQI;
    }
}
