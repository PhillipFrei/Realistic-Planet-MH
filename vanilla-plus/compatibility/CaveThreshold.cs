// Adapt the GL 1.8.1 slider for the short terrain initialization interval only.
public sealed class CaveThreshold : IDisposable
{
    private readonly System.Reflection.FieldInfo field;
    private readonly float previous,applied;
    private bool disposed;
    public static bool Valid(float value)=>float.IsFinite(value)&&value>=0f&&value<=2f;
    public static float ConvertValue(float value)
    {
        if(!Valid(value)) throw new InvalidDataException("Invalid cave density");
        return value==0f ? 1f : .4f-value*.7f;
    }
    private CaveThreshold(System.Reflection.FieldInfo field,float value)
    {
        this.field=field;
        applied=ConvertValue(value);
        previous=(float)field.GetValue(null)!;
        field.SetValue(null,applied);
    }
    public static CaveThreshold? Begin(System.Reflection.FieldInfo? field,float value)
    {
        if(value==1f || field==null) return null;
        if(!field.IsStatic || field.FieldType!=typeof(float) || field.IsInitOnly || field.IsLiteral)
            throw new InvalidOperationException("Incompatible cave threshold");
        return new CaveThreshold(field,value);
    }
    public void Dispose()
    {
        if(disposed) return;
        if((float)field.GetValue(null)! == applied) field.SetValue(null,previous);
        disposed=true;
    }
}
