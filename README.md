# AirSenseML

An ASP.NET Core API that estimates the air quality index (AQI) with ML.NET FastTree regression. The training data lives in [Data/aqi_data.csv](Data/aqi_data.csv).

## Try a prediction

From the repository root with the .NET 8 SDK installed, run

```sh
dotnet run --no-launch-profile --urls http://localhost:5090
```

In another terminal, send four pollutant readings.

```sh
curl http://localhost:5090/api/aqi/predict \
  -H 'Content-Type: application/json' \
  -d '{"pm25":35,"pm10":62,"no2":18,"co":0.7}'
```

The response includes an estimated AQI, category, advice and alert level. The controller assigns categories using thresholds of 50, 100 and 200. This is a learning project. Use official air quality guidance for health decisions.

## Model evaluation

The current service fits the model on the full CSV. Accuracy on unseen data is unknown. To evaluate it, reserve independent observations before training, fit on the remaining rows and report mean absolute error in AQI points alongside a baseline that always predicts the training mean.
