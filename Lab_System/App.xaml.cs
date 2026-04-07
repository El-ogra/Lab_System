using Lab_System.Data;
using Lab_System.ViewModels;
using Lab_System.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Windows;

namespace Lab_System
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // قراءة ملف appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // إعداد الخدمات
            var services = new ServiceCollection();

            // تسجيل DbContext مع سلسلة الاتصال من appsettings.json
            services.AddDbContext<LabSystemDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection")
                )
            );

            // تسجيل الخدمات (Services)
            services.AddScoped<ITestTypesService, TestTypesService>();
            services.AddScoped<IPatientsService, PatientsService>();
            services.AddScoped<ITestResultsService, TestResultsService>();

            // تسجيل الـ ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddTransient<TestTypesViewModel>();
            services.AddTransient<HomeViewModel>();
            services.AddTransient<PatientsViewModel>();
            services.AddTransient<PatientEntryViewModel>();
            services.AddTransient<TestResultsViewModel>();
            services.AddTransient<TestsViewModel>();
            services.AddTransient<SettingsViewModel>();

            // تسجيل الواجهات (Views)
            services.AddTransient<MainWindow>();

            ServiceProvider = services.BuildServiceProvider();

            // بدء تشغيل النافذة الرئيسية
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}