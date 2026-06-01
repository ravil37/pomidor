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
using System.Windows.Threading;

namespace pomidor
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private TimeSpan workTime = TimeSpan.FromSeconds(25); // 25 секунд для демонстрации
        private TimeSpan breakTime = TimeSpan.FromMinutes(5);
        private TimeSpan currentTime;
        private bool isWorking = true;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            ResetTimer();
        }

        private void InitializeTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (currentTime > TimeSpan.Zero)
            {
                currentTime = currentTime.Subtract(TimeSpan.FromSeconds(1));
                UpdateTimerDisplay();
            }
            else
            {
                timer.Stop();
                if (isWorking)
                {
                    // Завершение рабочего периода
                    StatusMessage.Text = "Время отдыха!";
                    currentTime = breakTime;
                    isWorking = false;
                }
                else
                {
                    // Завершение перерыва
                    StatusMessage.Text = "Время работать!";
                    currentTime = workTime;
                    isWorking = true;
                }
                UpdateTimerDisplay();
                // Автозапуск следующего периода
                timer.Start();
            }
        }

        private void UpdateTimerDisplay()
        {
            TimerDisplay.Text = $"{currentTime.Minutes:D2}:{currentTime.Seconds:D2}";
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!timer.IsEnabled)
            {
                timer.Start();
                StatusMessage.Text = isWorking ? "Работа..." : "Отдых...";
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            ResetTimer();
        }

        private void ResetTimer()
        {
            isWorking = true;
            currentTime = workTime;
            UpdateTimerDisplay();
            StatusMessage.Text = "Готов к работе";
        }
    }
}
