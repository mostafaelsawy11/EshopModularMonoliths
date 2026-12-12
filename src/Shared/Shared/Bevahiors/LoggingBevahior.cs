
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Shared.Bevahiors
{
    public class LoggingBevahior<TRequest, TResponse>(ILogger<LoggingBevahior<TRequest, TResponse>> logger)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull, IRequest<TResponse>
        where TResponse : notnull
    {
        
       
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
              logger.LogInformation("[START] Handle request = {Request} - Response = {Response} - RequestData = {RequestData}",
                  typeof(TRequest).Name, typeof(TResponse).Name, request);
            var timer = new Stopwatch();
            timer.Start();
            var response = await next();
            timer.Stop();
            var timeTaken = timer.Elapsed;
            if(timeTaken.Seconds>3)
            {
                logger.LogWarning("[PERFORMANCE] the request {Request} took {TimeTaken} seconds to process", 
                    typeof(TRequest).Name, timeTaken.Seconds);
            }
            logger.LogInformation("[END] Handle request = {Request} - Response = {Response}  ",
                  typeof(TRequest).Name, typeof(TResponse).Name);
            return response;
        }
    
    }
}
