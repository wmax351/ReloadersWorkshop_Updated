using System;
using CommonLib.Conversions;

namespace ReloadersWorkShop.Ballistics;

[Serializable]
public class cAtmospherics
{
	public enum eTemperature
	{
		Fahrenheit,
		Celcius
	}

	private int m_nAltitude;

	private double m_dPressure = 29.92;

	private int m_nTemperature = 59;

	private double m_dHumidity = 0.78;

	private int m_nWindSpeed;

	private int m_nWindDirection;

	public virtual int Altitude
	{
		get
		{
			return m_nAltitude;
		}
		set
		{
			m_nAltitude = value;
		}
	}

	public double CrossWind => 0.0 - Math.Sin(cConversions.DegreesToRadians(m_nWindDirection)) * (double)m_nWindSpeed;

	public int DensityAltitude => (int)(145442.16 * (1.0 - Math.Pow(m_dPressure * 17.326 / (459.67 + (double)m_nTemperature), 0.235))) + m_nAltitude;

	public double HeadWind => Math.Cos(cConversions.DegreesToRadians(m_nWindDirection)) * (double)m_nWindSpeed;

	public virtual double Humidity
	{
		get
		{
			return m_dHumidity;
		}
		set
		{
			m_dHumidity = value;
		}
	}

	public virtual double Pressure
	{
		get
		{
			return m_dPressure;
		}
		set
		{
			m_dPressure = value;
		}
	}

	public double StationPressure
	{
		get
		{
			double num = cConversions.InHgToMillibars(m_dPressure);
			double num2 = (double)cConversions.FahrenheitToCelsius(m_nTemperature) + 273.15;
			double num3 = cConversions.FeetToMeters(m_nAltitude);
			return cConversions.MillibarsToInHg(num * Math.Exp((0.0 - num3) / (num2 * 29.263)));
		}
	}

	public virtual int Temperature
	{
		get
		{
			return m_nTemperature;
		}
		set
		{
			m_nTemperature = value;
		}
	}

	public virtual int WindDirection
	{
		get
		{
			return m_nWindDirection;
		}
		set
		{
			m_nWindDirection = value;
		}
	}

	public virtual int WindSpeed
	{
		get
		{
			return m_nWindSpeed;
		}
		set
		{
			m_nWindSpeed = value;
		}
	}

	public cAtmospherics()
	{
	}

	public cAtmospherics(cAtmospherics Atmospherics)
	{
		m_nAltitude = Atmospherics.m_nAltitude;
		m_dPressure = Atmospherics.m_dPressure;
		m_nTemperature = Atmospherics.m_nTemperature;
		m_dHumidity = Atmospherics.m_dHumidity;
		m_nWindDirection = Atmospherics.m_nWindDirection;
		m_nWindSpeed = Atmospherics.m_nWindSpeed;
	}
}
