using Microsoft.Extensions.DependencyInjection;
using ChannelsSandbox1.Interfaces;
using ChannelsSandbox1.Domain;
using ChannelsSandbox1.Implementations;

// See https://aka.ms/new-console-template for more information 

Console.WriteLine("Hello, World!");
/*
 * Зачем нужны channer - если можно использовать await foreach
 * Channel используется когда у нас разная скорость между производителем и потребителем
 * То есть например есть производитель работает быстрее, в случае с форычём он будет блочиться, пока потребитель не прочитает данные
 * Если же у нас сложное приложение, которое и читает, и обогащает данные, а потом ещё и пишет их, то channel выглядет удачнее,
 * Мы можем спокойно писать в разные каналы с разной скоростью, и далее по готовности потребители их будут разгребать
 * Т.е. таким образом избавимся от узких мест
 */


// IDataSource - interface to get data 
// IAnalyticService - make some work on data from datasource
// IMainService - Handle - get data using IDataSource - analytic it and after saving
// IDatabaseService - save handled data

//todo - dependency injection in console application

var serviceProvider = new ServiceCollection()
    .AddScoped<IDataSource, DataSource>()
    .AddScoped<IAnalyticService<Data, ProcessedData>, AnalyticService>()
    .AddScoped<IMainService, MainService>()
    .AddScoped<IDatabaseService<ProcessedData>, DatabaseService>()
    .BuildServiceProvider();

var mainService = serviceProvider.GetRequiredService<IMainService>();
await mainService.Analytic(CancellationToken.None);

Console.WriteLine("Done");
Console.ReadKey();
