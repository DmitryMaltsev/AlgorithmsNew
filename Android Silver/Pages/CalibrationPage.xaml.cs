using Android_Silver.ViewModels;
namespace Android_Silver.Pages;

public partial class CalibrationPage : ContentPage
{
	CalibrationPageViewModel _cPage; 
	public CalibrationPage()
	{
		InitializeComponent();
		_cPage = new CalibrationPageViewModel();
		this.BindingContext = _cPage;
	}
}