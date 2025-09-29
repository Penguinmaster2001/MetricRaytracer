
using System.Numerics;



namespace MetricRaytracer;



public struct Spectrum : IColor
{
    public float[] Samples;



    public Spectrum(float[] samples)
    {
        Samples = samples;
    }



    public readonly Vector3 Rgb() => Vector3.Normalize(RgbCalculator.Calc(Samples));



    public static Spectrum BlackBody(float temperature, int numSamples = 30)
    {
        var samples = new float[numSamples];

        double temp = temperature;
        // Magic numbers from messing around in Desmos
        const double a = 43_100.0;
        const double b = -47_258.7719298;
        const double c = 0.00314;

        double wavelength = RgbCalculator.LenMin;
        double step = (RgbCalculator.LenMax - RgbCalculator.LenMin) / samples.Length;
        for (int s = 0; s < numSamples; s++)
        {
            // Approximates the blackbody curve for short wavelengths, from Wikipedia
            samples[s] = (float)(a * Math.Pow(c * wavelength, -5.0) * Math.Exp(b / (temp * c * wavelength)));
            wavelength += step;
        }

        return new Spectrum(samples);
    }



    public static Spectrum White(float power, int numSamples = 30)
    {
        var samples = new float[numSamples];

        for (int s = 0; s < numSamples; s++)
        {
            samples[s] = power;
        }

        return new(samples);
    }
}
