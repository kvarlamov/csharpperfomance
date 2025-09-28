namespace ChannelsSandbox1.Interfaces;

internal interface IMainService
{
    Task Analytic(CancellationToken cancellationToken); //todo - some analytic job maybe need - start by hosted service
}