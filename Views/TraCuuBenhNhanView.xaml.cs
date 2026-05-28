using System.Windows;
using TraCuuBenhNhan.ViewModels;

namespace TraCuuBenhNhan.Views
{
    public partial class TraCuuBenhNhanView : Window
    {
        public TraCuuBenhNhanView()
        {
            InitializeComponent();
            DataContext = new TraCuuBenhNhanViewModel();
        }
    }
}