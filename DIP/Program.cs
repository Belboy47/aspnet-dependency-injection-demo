using Autofac;
using Autofac.Extensions.DependencyInjection;
using ServiceContract;
using Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(ContainerBuilder =>
{
    ContainerBuilder.RegisterType<CitiesService>().As<ICitiesService>().InstancePerLifetimeScope();
});

var app = builder.Build();
app.UseRouting();
app.MapControllers();

app.Run();
