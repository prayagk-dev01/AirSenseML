using Microsoft.ML.Data;

public class AQIData
{
    [LoadColumn(0)]
    public float PM25 { get; set; }

    [LoadColumn(1)]
    public float PM10 { get; set; }

    [LoadColumn(2)]
    public float CO { get; set; }     // ✅ FIXED

    [LoadColumn(3)]
    public float NO2 { get; set; }    // ✅ FIXED

    [LoadColumn(4), ColumnName("Label")]
    public float AQI { get; set; }
}
