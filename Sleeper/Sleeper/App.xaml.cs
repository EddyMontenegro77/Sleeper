using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Sleeper.Application.Interfaces.Connection;
using Sleeper.Application.Interfaces.Network;
using Sleeper.Application.Interfaces.System;
using Sleeper.Application.Models.Connection;
using Sleeper.Application.Services.Connection;
using Sleeper.Application.Services.System;
using Sleeper.Infrastructure.Network;
using Sleeper.Infrastructure.System.Execution;
using Sleeper.Infrastructure.Web;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace Sleeper;

public partial class App : System.Windows.Application
{
    private const int Port = 8000;
    private WebApplication? _web;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ContentRootPath = AppContext.BaseDirectory,
                WebRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot")
            });
            builder.WebHost.UseUrls($"http://0.0.0.0:{Port}");

            builder.Services.AddSingleton<ISystemActionExecutor, WindowsSystemActionExecutor>();
            builder.Services.AddSingleton<ITaskSchedulerService, TaskSchedulerService>();
            builder.Services.AddSingleton<INetworkInfo, LocalNetworkInfo>();
            builder.Services.AddSingleton(new ConnectionOptions(Port));
            builder.Services.AddSingleton<IConnectionService, ConnectionService>();
            builder.Services.AddSleeperWeb();
            builder.Services.AddSingleton<MainWindow>();

            _web = builder.Build();
            _web.UseStaticFiles();
            _web.MapSleeperWeb();
            await _web.StartAsync();

            Debug.WriteLine(_web.Services.GetRequiredService<IConnectionService>().GetConnectionUrl());
            _web.Services.GetRequiredService<MainWindow>().Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Sleeper");
            Shutdown();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _web?.StopAsync(new CancellationTokenSource(TimeSpan.FromSeconds(2)).Token)
             .GetAwaiter().GetResult();
        base.OnExit(e);
    }
}