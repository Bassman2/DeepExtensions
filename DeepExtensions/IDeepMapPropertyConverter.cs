namespace DeepExtensions
{
    public interface IDeepMapPropertyConverter
    {
        // From Model to ViewModel
        object Convert(object value);

        // From ViewModel to Model
        object ConvertBack(object value);
    }
}
