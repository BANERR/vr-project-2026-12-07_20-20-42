using System;

[Serializable]
public class WeatherResponse
{
    public double latitude;
    public double longitude;
    public CurrentWeather current;
    public CurrentUnits current_units;
}

[Serializable]
public class CurrentWeather
{
    public string time;
    public float temperature_2m;
    public float relative_humidity_2m;
    public float wind_speed_10m;
}

[Serializable]
public class CurrentUnits
{
    public string temperature_2m;
    public string relative_humidity_2m;
    public string wind_speed_10m;
}