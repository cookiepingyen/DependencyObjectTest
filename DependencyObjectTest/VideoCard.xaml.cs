using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DependencyObjectTest
{
    /// <summary>
    /// UserControl1.xaml 的互動邏輯
    /// </summary>
    public partial class VideoCard : UserControl
    {
        public static readonly DependencyProperty DatasourceProperty = DependencyProperty.Register(
            nameof(Datasource),
            typeof(Video),
            typeof(VideoCard),
            new PropertyMetadata());


        public Video Datasource
        {
            get => (Video)GetValue(DatasourceProperty);
            set => SetValue(DatasourceProperty, value);
        }


        public VideoCard()
        {
            InitializeComponent();
            DataContext = this;
        }
    }
}
