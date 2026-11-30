using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Data.SqlClient;
using StudentManager.Data;
using StudentManager.Models;

namespace StudentManager.ViewModels;

public class StudentViewModel : INotifyPropertyChanged
{
    private readonly StudentRepository _repository = new();
    private List<Student> _allStudents = new();
    private string _activeSearch = "";
    private string _databaseError = "";

    public string DatabaseError
    {
        get => _databaseError;
        private set { _databaseError = value; OnPropertyChanged(); }
    }

    public ObservableCollection<Student> Students { get; } = new();

    // Pilihan ComboBox
    public List<string> JurusanList { get; } = new() { "Informatika", "Sistem Informasi" };
    public List<string> GenderList  { get; } = new() { "Laki-laki", "Perempuan" };

    private int _editId = 0;

    private string _nim = "";
    public string NIM
    {
        get => _nim;
        set { _nim = value; OnPropertyChanged(); }
    }

    private string _nama = "";
    public string Nama
    {
        get => _nama;
        set { _nama = value; OnPropertyChanged(); }
    }

    private string _jurusan = "Informatika";
    public string Jurusan
    {
        get => _jurusan;
        set { _jurusan = value ?? "Informatika"; OnPropertyChanged(); }
    }

    private string _gender = "Laki-laki";
    public string Gender
    {
        get => _gender;
        set { _gender = value ?? "Laki-laki"; OnPropertyChanged(); }
    }

    private string _email = "";
    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    private Student? _selectedRow;
    public Student? SelectedRow
    {
        get => _selectedRow;
        set
        {
            _selectedRow = value;
            OnPropertyChanged();
            if (value != null)
            {
                _editId  = value.Id;
                NIM      = value.NIM;
                Nama     = value.Nama;
                Jurusan  = value.Jurusan;
                Gender   = value.Gender;
                Email    = value.Email;
            }
            OnPropertyChanged(nameof(SaveLabel));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private string _searchText = "";
    public string SearchText
    {
        get => _searchText;
        set { _searchText = value; OnPropertyChanged(); }
    }

    // Statistik
    public int TotalStudents        => _allStudents.Count;
    public int TotalInformatika     => _allStudents.Count(s => s.Jurusan == "Informatika");
    public int TotalSistemInformasi => _allStudents.Count(s => s.Jurusan == "Sistem Informasi");
    public int TotalLakiLaki        => _allStudents.Count(s => s.Gender  == "Laki-laki");
    public int TotalPerempuan       => _allStudents.Count(s => s.Gender  == "Perempuan");
    public string SaveLabel => _editId == 0 ? "Simpan" : "Update";

    // Commands
    public ICommand SaveCommand   { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ResetCommand  { get; }
    public ICommand SearchCommand { get; }

    public StudentViewModel()
    {
        SaveCommand   = new RelayCommand(Save);
        DeleteCommand = new RelayCommand(Delete, () => _editId != 0);
        ResetCommand  = new RelayCommand(Reset);
        SearchCommand = new RelayCommand(Search);
        RunDatabaseAction(() => LoadData(""));
    }

    private void LoadData(string keyword)
    {
        var allStudents = _repository.GetAll();
        var visibleStudents = keyword.Length == 0 ? allStudents : _repository.Search(keyword);
        _allStudents = allStudents;
        _activeSearch = keyword;
        Students.Clear();
        foreach (var student in visibleStudents)
            Students.Add(student);
        RefreshStatistics();
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(NIM) || string.IsNullOrWhiteSpace(Nama))
        {
            System.Windows.MessageBox.Show("NIM dan Nama tidak boleh kosong.");
            return;
        }

        RunDatabaseAction(() =>
        {
            var student = new Student
            {
                Id      = _editId,
                NIM     = _nim.Trim(),
                Nama    = _nama.Trim(),
                Jurusan = _jurusan,
                Gender  = _gender,
                Email   = _email.Trim()
            };

            if (_editId == 0)
                _repository.Insert(student);
            else
                _repository.Update(student);

            Reset();
            LoadData(_activeSearch);
        });
    }

    private void Delete()
    {
        if (_editId == 0) return;
        RunDatabaseAction(() =>
        {
            _repository.Delete(_editId);
            Reset();
            LoadData(_activeSearch);
        });
    }

    private void Search()
    {
        RunDatabaseAction(() =>
        {
            LoadData(SearchText.Trim());
            if (_editId != 0)
                Reset();
        });
    }

    private void RunDatabaseAction(Action action)
    {
        try
        {
            action();
            DatabaseError = "";
        }
        catch (SqlException ex)
        {
            DatabaseError = "Operasi database gagal. Periksa MSSQLLocalDB dan StudentDB, lalu klik Cari untuk memuat ulang. "
                + ex.Message;
        }
    }

    private void Reset()
    {
        _editId      = 0;
        NIM          = "";
        Nama         = "";
        Jurusan      = "Informatika";
        Gender       = "Laki-laki";
        Email        = "";
        SelectedRow = null;
    }

    private void RefreshStatistics()
    {
        OnPropertyChanged(nameof(TotalStudents));
        OnPropertyChanged(nameof(TotalInformatika));
        OnPropertyChanged(nameof(TotalSistemInformasi));
        OnPropertyChanged(nameof(TotalLakiLaki));
        OnPropertyChanged(nameof(TotalPerempuan));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
