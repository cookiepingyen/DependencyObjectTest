using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Navigation;

namespace DependencyObjectTest
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        private Video _video;

        public string TitleData { get; set; } = "嘉義國中";
        public string AuthorData { get; set; } = "Jbao";
        public int ViewtimesData { get; set; } = 10000;


        public Video Video
        {
            get
            {
                return _video;
            }
            set
            {
                _video = value;
                OnPropertyChanged();
            }
        }

        public ICommand SearchCommand { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public MainViewModel()
        {
            this.SearchCommand = new RelayCommand(() =>
            {
                Video = new Video(TitleData, AuthorData, ViewtimesData);
            });
        }




    }
}
