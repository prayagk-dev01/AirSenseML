using Microsoft.ML.Data;

public class AQIPrediction
{
    [ColumnName("Score")]
    public float AQI { get; set; }
}
