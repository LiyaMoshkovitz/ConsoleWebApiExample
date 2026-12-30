using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using WebServiceExample.Models;
using WebServiceExample.Services;

namespace WebServiceExample.ViewModels
{
    public class PostDetailsPageViewModel : BaseViewModel
    {
        private readonly Service _service;

        private string _postIdText = string.Empty;
        public string PostIdText
        {
            get => _postIdText;
            set
            {
                if (_postIdText == value) return;
                _postIdText = value;
                OnPropertyChanged(nameof(PostIdText));
            }
        }

        private Post _currentPost;
        public Post CurrentPost
        {
            get => _currentPost;
            set
            {
                if (_currentPost == value) return;
                _currentPost = value;
                OnPropertyChanged(nameof(CurrentPost));
            }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage == value) return;
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        private bool _hasResult;
        public bool HasResult
        {
            get => _hasResult;
            set
            {
                if (_hasResult == value) return;
                _hasResult = value;
                OnPropertyChanged(nameof(HasResult));
            }
        }

        public ICommand GetPostCommand { get; }

        public PostDetailsPageViewModel(Service service)
        {
            _service = service;
            GetPostCommand = new Command(async () => await LoadPostAsync());
        }

        private async Task LoadPostAsync()
        {
            ErrorMessage = string.Empty;
            HasResult = false;
            CurrentPost = null;

            if (!int.TryParse(PostIdText, out int id) || id <= 0)
            {
                ErrorMessage = "נא להזין מספר מזהה (ID) תקין הגדול מ-0.";
                return;
            }

            ServiceResponse<Post> response = await _service.GetPostsByIdAsync(id);

            if (response.IsSuccess && response.Data != null)
            {
                CurrentPost = response.Data;
                HasResult = true;
            }
            else
            {
                ErrorMessage = string.IsNullOrWhiteSpace(response.ErrorMessage)
                    ? "לא נמצאה רשומה עם המזהה שהוזן."
                    : $"שגיאה בשליפת הנתונים: {response.ErrorMessage}";
            }
        }
    }
}