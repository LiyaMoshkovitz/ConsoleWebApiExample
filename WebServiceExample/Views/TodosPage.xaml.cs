using System;
using System.Collections.Generic;
using WebServiceExample.Models;
using WebServiceExample.ViewModels;

namespace WebServiceExample.Views;

public partial class TodosPage : ContentPage
{
    /// <summary>
	/// הקונסטרקטור של הדף TodosPage. הוא מקבל מופע של ViewModel ומאתחל את רכיבי הדף.
    /// Initializes a new instance of the <see cref="TodosPage"/> class.
    public TodosPage(TodosPageViewModel vm)
	{
		InitializeComponent();
        /// BindingContext של הדף מוגדר למופע של ViewModel שמתקבל בקונסטרקטור.
        BindingContext = vm;
	}
}