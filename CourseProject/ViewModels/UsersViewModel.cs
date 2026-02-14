using CourseProject.Data;
using CourseProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace CourseProject.ViewModels
{
    public class UsersViewModel : ViewModelBase
    {
        private ApplicationContext _db;
        public ObservableCollection<User> Users { get; set; } = new();

        private User? _selectedUser;
        public User? SelectedUser
        {
            get => _selectedUser;
            set { _selectedUser = value; OnPropertyChanged(); }
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public UsersViewModel()
        {
            _db = new ApplicationContext();
            _db.Users.Load();
            Users = _db.Users.Local.ToObservableCollection();

            AddCommand = new RelayCommand(_ => SelectedUser = new User());

            SaveCommand = new RelayCommand(_ =>
            {
                if (SelectedUser == null) return;
                if (SelectedUser.Id == 0) _db.Users.Add(SelectedUser);
                _db.SaveChanges();
                Users = _db.Users.Local.ToObservableCollection();
                MessageBox.Show("Пользователь сохранен");
            });

            DeleteCommand = new RelayCommand(_ =>
            {
                if (SelectedUser != null && SelectedUser.Id != 0)
                {
                    _db.Users.Remove(SelectedUser);
                    _db.SaveChanges();
                    Users = _db.Users.Local.ToObservableCollection();
                }
            });
        }
    }
}