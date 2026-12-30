using WebServiceExample.ViewModels;

namespace WebServiceExample.Views;

public partial class PostDetailsPage : ContentPage
{
    public PostDetailsPage(PostDetailsPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}