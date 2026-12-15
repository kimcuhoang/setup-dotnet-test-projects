namespace DNP.ThisIsAMainService.Infrastructures.GlobalExceptions;

public static class GlobalExceptionsSetup
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplicationBuilder AddGlobalExceptions()
        {
            builder.Services.AddExceptionHandler<DefaultExceptionHandler>();
            return builder;
        }
    }
}