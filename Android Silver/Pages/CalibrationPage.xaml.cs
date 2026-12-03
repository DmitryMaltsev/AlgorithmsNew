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

    private void IPButton_Pressed(object sender, EventArgs e)
    {
        _cPage.CPictureSet.IPBut.Current = _cPage.CPictureSet.IPBut.Selected;
    }

    private void IPButton_Released(object sender, EventArgs e)
    {
        _cPage.CPictureSet.IPBut.Current = _cPage.CPictureSet.IPBut.Default;
    }

    private void BackButton_Pressed(object sender, EventArgs e)
    {
        _cPage.CPictureSet.BackButton.Current = _cPage.CPictureSet.BackButton.Selected;
    }

    private void BackButton_Released(object sender, EventArgs e)
    {
        _cPage.CPictureSet.BackButton.Current = _cPage.CPictureSet.BackButton.Default;
    }
}