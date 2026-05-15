using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HomeWork2._1.Model;
using System.Threading;
using HomeWork2._1.ViewModel.Commands;
using System.Windows.Threading;
using System.Windows;

namespace HomeWork2._1.ViewModel;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly Calculate _calculate = new Calculate();
    private bool _isCalculating1;
    private bool _isCalculating2;
    private long _result1;
    private long _result2;
    private long _number1 = 100;
    private long _number2 = 100;

    public MainViewModel()
    {
        CalculateSum1 = new RelayCommand(ExecuteCalculateSum1, CanExecuteCalculateSum1);
        CancelSum1 = new RelayCommand(ExecuteCancelSum1, CanExecuteCancelSum1);
        CalculateSum2 = new RelayCommand(ExecuteCalculateSum2, CanExecuteCalculateSum2);
        CancelSum2 = new RelayCommand(ExecuteCancelSum2, CanExecuteCancelSum2);
    }

    // Свойства
    public long Result1 { get => _result1; set { _result1 = value; OnPropertyChanged(); } }
    public long Number1 { get => _number1; set { _number1 = value < 0 ? 0 : value; OnPropertyChanged(); } }
    public bool IsCalculating1 { get => _isCalculating1; set { _isCalculating1 = value; OnPropertyChanged(); RaiseCommandCanExecuteChanged(); } }

    public long Result2 { get => _result2; set { _result2 = value; OnPropertyChanged(); } }
    public long Number2 { get => _number2; set { _number2 = value < 0 ? 0 : value; OnPropertyChanged(); } }
    public bool IsCalculating2 { get => _isCalculating2; set { _isCalculating2 = value; OnPropertyChanged(); RaiseCommandCanExecuteChanged(); } }

    public ICommand CalculateSum1 { get; }
    public ICommand CancelSum1 { get; }
    public ICommand CalculateSum2 { get; }
    public ICommand CancelSum2 { get; }

    private async void ExecuteCalculateSum1(object parameter)
    {
        if (IsCalculating1 || Number1 <= 0) return;

        IsCalculating1 = true;
        Result1 = 0;

        try
        {
            Result1 = await _calculate.CalculateEvenSumWithThreadPoolAsync(Number1)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            // Сюда попадём только при реальных ошибках (не при отмене)
            MessageBox.Show($"Ошибка вычисления: {ex.Message}");
        }
        finally
        {
            IsCalculating1 = false;
        }
    }

    private void ExecuteCancelSum1(object parameter)
    {
        _calculate.CancelCalculation();
    }

    private async void ExecuteCalculateSum2(object parameter)
    {
        if (IsCalculating2 || Number2 <= 0) return;

        IsCalculating2 = true;
        Result2 = 0;

        try
        {
            Result2 = await _calculate.CalculateEvenSumWithThreadPoolAsync(Number2)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            // Сюда попадём только при реальных ошибках (не при отмене)
            MessageBox.Show($"Ошибка вычисления: {ex.Message}");
        }
        finally
        {
            IsCalculating2 = false;
        }
    }

    private void ExecuteCancelSum2(object parameter)
    {
        _calculate.CancelCalculation();
    }

    private bool CanExecuteCalculateSum1() => !IsCalculating1 && Number1 > 0;
    private bool CanExecuteCancelSum1() => IsCalculating1;
    private bool CanExecuteCalculateSum2() => !IsCalculating2 && Number2 > 0;
    private bool CanExecuteCancelSum2() => IsCalculating2;

    private void RaiseCommandCanExecuteChanged()
    {
        ((RelayCommand)CalculateSum1).RaiseCanExecuteChanged();
        ((RelayCommand)CancelSum1).RaiseCanExecuteChanged();
        ((RelayCommand)CalculateSum2).RaiseCanExecuteChanged();
        ((RelayCommand)CancelSum2).RaiseCanExecuteChanged();
    }

    private void ChangeState(Action action)
    {
        if (Application.Current?.Dispatcher != null)
        {
            Application.Current.Dispatcher.BeginInvoke(action, DispatcherPriority.Background);
        }
        else
        {
            action.Invoke();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

