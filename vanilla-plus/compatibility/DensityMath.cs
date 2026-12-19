public static class DensityMath
{
    public static bool Valid(float x)=>float.IsFinite(x)&&x>=0f&&x<=2f;
    public static float Runoff(float rain,float factor)=>factor==1f?rain:rain*factor;
    public static int Minimum(int original,float factor)=>factor==0f?int.MaxValue:Math.Max(2,(int)Math.Round(original/(double)factor,MidpointRounding.AwayFromZero));
    public static float Extra(float chance,float factor)=>factor<=1f?chance*factor:Math.Min(1f,chance+(factor-1f)*.135f);
    public static float Hide(float chance,float factor)=>factor==1f?chance:factor<1f?1f-(1f-chance)*factor:chance*(2f-factor);
}
