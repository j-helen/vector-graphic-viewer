using System.ComponentModel;

namespace VectorGraphicViewer.ViewModel
{
    class MainViewModel : INotifyPropertyChanged
    {

        private string statusText = "Ready. Use File > Open to load a JSON file.";
        public string StatusText
        {
            get { return statusText; }
            set
            {
                statusText = value;
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


    }
}
