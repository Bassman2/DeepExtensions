namespace DeepExtensions
{
    public interface IDeepEqual<T>
    {
        bool IsDeepEqual(T other);
    }
}
